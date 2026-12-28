using System;
using System.Runtime.InteropServices;
using System.Text;

namespace QuickVolume.Audio
{
    /// <summary>
    /// Reads the name of the current default playback device and, when Windows
    /// exposes it, that device's battery percentage (Bluetooth/LE headsets).
    /// Uses the same Windows PnP battery property that Windows Settings shows
    /// (DEVPKEY_Bluetooth_Battery on the headset's BTHENUM/HFP node), plus the
    /// standard System.Devices.BatteryLife property. No third-party code.
    /// </summary>
    internal static class AudioDeviceInfo
    {
        private static readonly object Sync = new object();

        private static readonly PROPERTYKEY PKEY_Device_FriendlyName =
            new PROPERTYKEY(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 14);
        private static readonly PROPERTYKEY DEVPKEY_Device_DeviceDesc =
            new PROPERTYKEY(new Guid("A45C254E-DF1C-4EFD-8020-67D146A850E0"), 2);
        private static readonly PROPERTYKEY PKEY_Device_ContainerId =
            new PROPERTYKEY(new Guid("8C7ED206-3F8A-4827-B3AB-AE9E1FAEFC6C"), 2); // System.Devices.ContainerId

        // Windows' own Bluetooth battery keys.
        private static readonly PROPERTYKEY DEVPKEY_Bluetooth_Battery =
            new PROPERTYKEY(new Guid("104EA319-6EE2-4701-BD47-8DDBF425BBE5"), 2);
        private static readonly PROPERTYKEY PKEY_Devices_BatteryLife =
            new PROPERTYKEY(new Guid("49CD1F76-5626-4B17-A4E8-18B4AA1A2213"), 10); // System.Devices.BatteryLife
        private static readonly PROPERTYKEY[] BatteryKeys =
        {
            DEVPKEY_Bluetooth_Battery,
            PKEY_Devices_BatteryLife
        };

        // PROPVARIANT types (IPropertyStore).
        private const int VT_UI1 = 13;
        private const int VT_LPWSTR = 31;
        private const int VT_CLSID = 72;
        private const int PROPVARIANT_SIZE = 32;

        // DEVPROP_TYPE_* types (SetupAPI) - different numbering from PROPVARIANT!
        private const uint DEVPROP_TYPE_BYTE = 0x00000003;
        private const uint DEVPROP_TYPE_GUID = 0x0000000D;
        private const uint DEVPROP_TYPE_STRING = 0x00000012;

        private const uint DIGCF_ALLCLASSES = 0x00000004;
        private const int ERROR_INSUFFICIENT_BUFFER = 122;
        private static readonly Guid LocalComputerContainer =
            new Guid("00000000-0000-0000-FFFF-FFFFFFFFFFFF");

        private static DeviceState _cached = new DeviceState();
        private static DateTime _cachedAt = DateTime.MinValue;
        private static readonly TimeSpan CacheLifetime = TimeSpan.FromSeconds(3);

        public sealed class DeviceState
        {
            public string Name;
            public int? BatteryPercent;
        }

        /// <summary>
        /// Returns the friendly name of the active output device and its battery
        /// level in percent, or null when the device has no battery report.
        /// Results are cached briefly so the tray timer does not walk PnP every second.
        /// </summary>
        public static DeviceState GetCurrent(bool forceRefresh = false)
        {
            lock (Sync)
            {
                if (!forceRefresh && _cachedAt != DateTime.MinValue &&
                    DateTime.UtcNow - _cachedAt < CacheLifetime)
                    return _cached;

                DeviceState result = new DeviceState();
                IMMDeviceEnumerator enumerator = null;
                IMMDevice endpoint = null;
                IPropertyStore store = null;
                IntPtr propVar = Marshal.AllocHGlobal(PROPVARIANT_SIZE);
                IntPtr deviceSet = IntPtr.Zero;
                try
                {
                    ZeroMemory(propVar, PROPVARIANT_SIZE); // AllocHGlobal returns uninitialized memory

                    enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
                    int hr = enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out endpoint);
                    if (hr < 0 || endpoint == null) return result;

                    hr = endpoint.OpenPropertyStore(STGM_READ, out store);
                    if (hr < 0 || store == null) return result;

                    result.Name = ReadString(store, PKEY_Device_FriendlyName, propVar);
                    Guid? container = ReadGuid(store, PKEY_Device_ContainerId, propVar);
                    if (container.HasValue && !IsValidContainer(container.Value)) container = null;

                    // Some Bluetooth audio endpoints expose the battery directly.
                    foreach (PROPERTYKEY key in BatteryKeys)
                    {
                        byte direct;
                        if (ReadStoreByte(store, key, propVar, out direct))
                        {
                            result.BatteryPercent = Clamp(direct);
                            return result;
                        }
                    }

                    // Walk PnP nodes, including Bluetooth HFP/LE nodes that Windows can keep
                    // separate from the audio endpoint but under the same device container.
                    deviceSet = SetupDiGetClassDevs(IntPtr.Zero, null, IntPtr.Zero, DIGCF_ALLCLASSES);
                    if (deviceSet == IntPtr.Zero || deviceSet == new IntPtr(-1)) return result;

                    SP_DEVINFO_DATA info = new SP_DEVINFO_DATA();
                    info.cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO_DATA));
                    for (uint index = 0; SetupDiEnumDeviceInfo(deviceSet, index, ref info); index++)
                    {
                        Guid? nodeContainer = ReadDeviceGuid(deviceSet, ref info, PKEY_Device_ContainerId);
                        bool sameContainer = container.HasValue && nodeContainer.HasValue &&
                                             nodeContainer.Value == container.Value;

                        if (!sameContainer)
                        {
                            // Fallback only for nodes that actually report a battery.
                            byte probe;
                            if (!ReadFirstDeviceByte(deviceSet, ref info, out probe)) continue;
                            if (!MatchesName(deviceSet, ref info, result.Name)) continue;
                            result.BatteryPercent = Clamp(probe);
                            break;
                        }

                        byte level;
                        if (ReadFirstDeviceByte(deviceSet, ref info, out level))
                        {
                            result.BatteryPercent = Clamp(level);
                            break;
                        }
                    }
                    return result;
                }
                catch
                {
                    // No default endpoint, battery property unavailable, or device changed mid-read.
                    return result;
                }
                finally
                {
                    if (deviceSet != IntPtr.Zero && deviceSet != new IntPtr(-1))
                        SetupDiDestroyDeviceInfoList(deviceSet);
                    if (store != null) Marshal.ReleaseComObject(store);
                    if (endpoint != null) Marshal.ReleaseComObject(endpoint);
                    if (enumerator != null) Marshal.ReleaseComObject(enumerator);
                    Marshal.FreeHGlobal(propVar);
                    _cached = result;
                    _cachedAt = DateTime.UtcNow;
                }
            }
        }

        /// <summary>
        /// Diagnostic listing of every PnP node that currently reports a battery
        /// property, useful when troubleshooting an unsupported headset.
        /// </summary>
        public static string DescribeBatteryNodes()
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                IntPtr deviceSet = SetupDiGetClassDevs(IntPtr.Zero, null, IntPtr.Zero, DIGCF_ALLCLASSES);
                if (deviceSet == IntPtr.Zero || deviceSet == new IntPtr(-1)) return "No device set";
                try
                {
                    SP_DEVINFO_DATA info = new SP_DEVINFO_DATA();
                    info.cbSize = (uint)Marshal.SizeOf(typeof(SP_DEVINFO_DATA));
                    for (uint index = 0; SetupDiEnumDeviceInfo(deviceSet, index, ref info); index++)
                    {
                        byte level;
                        if (!ReadFirstDeviceByte(deviceSet, ref info, out level)) continue;
                        string desc = ReadDeviceString(deviceSet, ref info, DEVPKEY_Device_DeviceDesc) ?? "";
                        Guid? container = ReadDeviceGuid(deviceSet, ref info, PKEY_Device_ContainerId);
                        sb.AppendLine(desc + " | " + level + "% | Container=" +
                                      (container.HasValue ? container.Value.ToString() : "none"));
                    }
                }
                finally { SetupDiDestroyDeviceInfoList(deviceSet); }
            }
            catch (Exception ex) { sb.AppendLine("Error: " + ex.Message); }
            return sb.ToString();
        }

        private static bool IsValidContainer(Guid id)
        {
            return id != Guid.Empty && id != LocalComputerContainer;
        }

        private static int? Clamp(byte value)
        {
            if (value == 255) return null; // 0xFF means "no valid reading" on Bluetooth devices.
            return Math.Max(0, Math.Min(100, (int)value));
        }

        private static bool ReadFirstDeviceByte(IntPtr set, ref SP_DEVINFO_DATA info, out byte value)
        {
            foreach (PROPERTYKEY key in BatteryKeys)
            {
                if (ReadDeviceByte(set, ref info, key, out value) && value != 255)
                    return true;
            }
            value = 0;
            return false;
        }

        private static bool MatchesName(IntPtr set, ref SP_DEVINFO_DATA info, string endpointName)
        {
            if (string.IsNullOrEmpty(endpointName)) return false;

            string desc = ReadDeviceString(set, ref info, DEVPKEY_Device_DeviceDesc);
            if (ContainsMatch(endpointName, desc)) return true;

            string friendly = ReadDeviceString(set, ref info, PKEY_Device_FriendlyName);
            if (ContainsMatch(endpointName, friendly)) return true;

            return HasSharedWord(endpointName, (desc ?? "") + " " + (friendly ?? ""));
        }

        private static bool ContainsMatch(string endpointName, string nodeName)
        {
            if (string.IsNullOrEmpty(nodeName)) return false;
            if (string.Equals(nodeName, endpointName, StringComparison.OrdinalIgnoreCase)) return true;
            if (nodeName.Length >= 4 && endpointName.IndexOf(nodeName, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (endpointName.Length >= 4 && nodeName.IndexOf(endpointName, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        private static bool HasSharedWord(string a, string b)
        {
            char[] separators = new char[] { ' ', '(', ')', '-', '_', ',', '.', '[', ']' };
            foreach (string word in a.Split(separators, StringSplitOptions.RemoveEmptyEntries))
            {
                if (word.Length < 4) continue;
                foreach (string other in b.Split(separators, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (string.Equals(word, other, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        private static string ReadString(IPropertyStore store, PROPERTYKEY key, IntPtr propVar)
        {
            ClearPropVariant(propVar);
            if (store.GetValue(ref key, propVar) < 0) return null;
            int vt = Marshal.ReadInt16(propVar, 0);
            if (vt != VT_LPWSTR) { ClearPropVariant(propVar); return null; }
            IntPtr ptr = Marshal.ReadIntPtr(propVar, 8);
            string value = ptr == IntPtr.Zero ? null : Marshal.PtrToStringUni(ptr);
            ClearPropVariant(propVar); // Frees the string allocated by COM.
            return value;
        }

        private static Guid? ReadGuid(IPropertyStore store, PROPERTYKEY key, IntPtr propVar)
        {
            ClearPropVariant(propVar);
            if (store.GetValue(ref key, propVar) < 0) return null;
            int vt = Marshal.ReadInt16(propVar, 0);
            if (vt != VT_CLSID) { ClearPropVariant(propVar); return null; }
            IntPtr ptr = Marshal.ReadIntPtr(propVar, 8);
            Guid? value = ptr == IntPtr.Zero ? (Guid?)null : (Guid)Marshal.PtrToStructure(ptr, typeof(Guid));
            ClearPropVariant(propVar);
            return value;
        }

        private static bool ReadStoreByte(IPropertyStore store, PROPERTYKEY key, IntPtr propVar, out byte value)
        {
            value = 0;
            ClearPropVariant(propVar);
            if (store.GetValue(ref key, propVar) < 0) return false;
            int vt = Marshal.ReadInt16(propVar, 0);
            bool ok = vt == VT_UI1;
            if (ok) value = Marshal.ReadByte(propVar, 8);
            ClearPropVariant(propVar);
            return ok && value != 255;
        }

        private static void ClearPropVariant(IntPtr propVar)
        {
            try { PropVariantClear(propVar); }
            catch { /* buffer is always zeroed below regardless */ }
            ZeroMemory(propVar, PROPVARIANT_SIZE);
        }

        /// <summary>
        /// SetupDiGetDeviceProperty reports the required size via
        /// ERROR_INSUFFICIENT_BUFFER (122) when the buffer is too small, so a
        /// size probe must accept that error code - otherwise every property
        /// would look "missing". Also allocate the exact size Windows asks for.
        /// </summary>
        private static bool TryGetDeviceProperty(IntPtr set, ref SP_DEVINFO_DATA info,
            ref PROPERTYKEY key, out uint type, out byte[] data)
        {
            type = 0;
            data = null;
            byte[] buffer = new byte[256];
            uint required = 0;
            bool ok;
            int err;
            GCHandle pin = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            try
            {
                ok = SetupDiGetDeviceProperty(set, ref info, ref key, out type,
                    pin.AddrOfPinnedObject(), (uint)buffer.Length, out required, 0);
                err = Marshal.GetLastWin32Error();
            }
            finally { pin.Free(); }
            if (!ok && err != ERROR_INSUFFICIENT_BUFFER) return false;
            if (required == 0) return false;

            if (!ok)
            {
                buffer = new byte[required];
                pin = GCHandle.Alloc(buffer, GCHandleType.Pinned);
                try
                {
                    ok = SetupDiGetDeviceProperty(set, ref info, ref key, out type,
                        pin.AddrOfPinnedObject(), (uint)buffer.Length, out required, 0);
                }
                finally { pin.Free(); }
                if (!ok) return false;
            }

            int length = required > 0 && required <= buffer.Length ? (int)required : buffer.Length;
            data = new byte[length];
            Array.Copy(buffer, data, length);
            return true;
        }

        private static Guid? ReadDeviceGuid(IntPtr set, ref SP_DEVINFO_DATA info, PROPERTYKEY key)
        {
            uint type;
            byte[] data;
            if (!TryGetDeviceProperty(set, ref info, ref key, out type, out data)) return null;
            if (type != DEVPROP_TYPE_GUID || data.Length != 16) return null;
            return new Guid(data);
        }

        private static string ReadDeviceString(IntPtr set, ref SP_DEVINFO_DATA info, PROPERTYKEY key)
        {
            uint type;
            byte[] data;
            if (!TryGetDeviceProperty(set, ref info, ref key, out type, out data)) return null;
            if (type != DEVPROP_TYPE_STRING || data.Length < 2 || data.Length > 8192) return null;
            int chars = data.Length / 2;
            for (int i = 0; i < chars; i++)
            {
                if (data[i * 2] == 0 && data[i * 2 + 1] == 0) { chars = i; break; }
            }
            return Encoding.Unicode.GetString(data, 0, chars * 2);
        }

        private static bool ReadDeviceByte(IntPtr set, ref SP_DEVINFO_DATA info, PROPERTYKEY key, out byte value)
        {
            value = 0;
            uint type;
            byte[] data;
            if (!TryGetDeviceProperty(set, ref info, ref key, out type, out data)) return false;
            if (type != DEVPROP_TYPE_BYTE || data.Length < 1) return false;
            value = data[0];
            return true;
        }

        private const uint STGM_READ = 0;

        private enum EDataFlow { eRender = 0 }
        private enum ERole { eMultimedia = 1 }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROPERTYKEY
        {
            public Guid fmtid;
            public uint pid;
            public PROPERTYKEY(Guid guid, uint id) { fmtid = guid; pid = id; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_DEVINFO_DATA
        {
            public uint cbSize;
            public Guid ClassGuid;
            public uint DevInst;
            public IntPtr Reserved;
        }

        [ComImport]
        [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [ComImport]
        [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            int NotImpl1();
            [PreserveSig]
            int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppDevice);
        }

        [ComImport]
        [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig]
            int Activate(ref Guid iid, uint dwClsCtx, IntPtr pActivationParams,
                [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
            [PreserveSig]
            int OpenPropertyStore(uint stgmAccess, out IPropertyStore ppProperties);
        }

        [ComImport]
        [Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyStore
        {
            int GetCount(out uint cProps);
            int GetAt(uint iProp, out PROPERTYKEY pkey);
            [PreserveSig]
            int GetValue(ref PROPERTYKEY key, IntPtr pv);
            int SetValue(ref PROPERTYKEY key, IntPtr pv);
            int Commit();
        }

        [DllImport("kernel32.dll")]
        private static extern void ZeroMemory(IntPtr dest, int size);

        [DllImport("ole32.dll")]
        private static extern int PropVariantClear(IntPtr pvar);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevs(
            IntPtr ClassGuid, string Enumerator, IntPtr hwndParent, uint Flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr DeviceInfoSet);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInfo(IntPtr DeviceInfoSet, uint MemberIndex, ref SP_DEVINFO_DATA DeviceInfoData);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetupDiGetDeviceProperty(
            IntPtr DeviceInfoSet, ref SP_DEVINFO_DATA DeviceInfoData, ref PROPERTYKEY PropertyKey,
            out uint PropertyType, IntPtr PropertyBuffer, uint PropertyBufferSize,
            out uint RequiredSize, uint Flags);
    }
}

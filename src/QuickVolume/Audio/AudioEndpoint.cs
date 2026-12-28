using System;

namespace QuickVolume.Audio
{
    internal static class AudioEndpoint
    {
        private static readonly object Sync = new object();

        public static float GetMasterVolume()
        {
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    float level;
                    int hr = vol.GetMasterVolumeLevelScalar(out level);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    return Clamp01(level);
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        public static void SetMasterVolume(float value)
        {
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    Guid guid = Guid.Empty;
                    int hr = vol.SetMasterVolumeLevelScalar(Clamp01(value), ref guid);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        public static bool GetMute()
        {
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    bool mute;
                    int hr = vol.GetMute(out mute);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    return mute;
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        public static void SetMute(bool mute)
        {
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    Guid guid = Guid.Empty;
                    int hr = vol.SetMute(mute, ref guid);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        public static void ToggleMute()
        {
            SetMute(!GetMute());
        }

        /// <summary>
        /// Returns balance in range [-1..1]. -1 = full left, 0 = center, 1 = full right.
        /// </summary>
        public static float GetBalance()
        {
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    uint channels;
                    int hr = vol.GetChannelCount(out channels);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    if (channels < 2) return 0f;

                    float left;
                    float right;
                    hr = vol.GetChannelVolumeLevelScalar(0, out left);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    hr = vol.GetChannelVolumeLevelScalar(1, out right);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    left = Clamp01(left);
                    right = Clamp01(right);

                    if (left <= 0f && right <= 0f) return 0f;
                    if (Math.Abs(left - right) < 0.001f) return 0f;
                    if (left > right)
                    {
                        return -(1f - (right / left));
                    }
                    else
                    {
                        return 1f - (left / right);
                    }
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        /// <summary>
        /// Sets balance in range [-1..1]. -1 = full left, 0 = center, 1 = full right.
        /// Preserves the master volume as the max channel level.
        /// </summary>
        public static void SetBalance(float balance)
        {
            balance = Clamp(balance, -1f, 1f);
            lock (Sync)
            {
                IAudioEndpointVolume vol = GetEndpoint();
                try
                {
                    uint channels;
                    int hr = vol.GetChannelCount(out channels);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    if (channels < 2) return;

                    float master;
                    hr = vol.GetMasterVolumeLevelScalar(out master);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    master = Clamp01(master);

                    float left;
                    float right;
                    if (balance < 0)
                    {
                        left = master;
                        right = master * (1f + balance);
                    }
                    else if (balance > 0)
                    {
                        right = master;
                        left = master * (1f - balance);
                    }
                    else
                    {
                        left = master;
                        right = master;
                    }

                    Guid guid = Guid.Empty;
                    hr = vol.SetChannelVolumeLevelScalar(0, Clamp01(left), ref guid);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    hr = vol.SetChannelVolumeLevelScalar(1, Clamp01(right), ref guid);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                }
                finally
                {
                    ReleaseCom(vol);
                }
            }
        }

        public static void StepVolume(float delta)
        {
            SetMasterVolume(GetMasterVolume() + delta);
        }

        private static float Clamp01(float v) { return Clamp(v, 0f, 1f); }

        private static float Clamp(float v, float min, float max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        private static void ReleaseCom(object obj)
        {
            if (obj != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
        }

        private static IAudioEndpointVolume GetEndpoint()
        {
            IMMDeviceEnumerator enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            try
            {
                IMMDevice device;
                int hr = enumerator.GetDefaultAudioEndpoint(EDataFlow.eRender, ERole.eMultimedia, out device);
                if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                if (device == null) throw new InvalidOperationException("No default audio endpoint device was returned.");

                try
                {
                    Guid iid = typeof(IAudioEndpointVolume).GUID;
                    object obj;
                    hr = device.Activate(ref iid, CLSCTX.ALL, IntPtr.Zero, out obj);
                    if (hr < 0) System.Runtime.InteropServices.Marshal.ThrowExceptionForHR(hr);
                    if (obj == null) throw new InvalidOperationException("Audio endpoint activation returned no interface.");

                    IAudioEndpointVolume endpoint = obj as IAudioEndpointVolume;
                    if (endpoint == null)
                    {
                        ReleaseCom(obj);
                        throw new InvalidOperationException("Audio endpoint did not expose IAudioEndpointVolume.");
                    }
                    return endpoint;
                }
                finally
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(device);
                }
            }
            finally
            {
                if (enumerator != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(enumerator);
            }
        }

        private enum EDataFlow
        {
            eRender = 0,
            eCapture = 1,
            eAll = 2
        }

        private enum ERole
        {
            eConsole = 0,
            eMultimedia = 1,
            eCommunications = 2
        }

        [Flags]
        private enum CLSCTX : uint
        {
            INPROC_SERVER = 0x1,
            INPROC_HANDLER = 0x2,
            LOCAL_SERVER = 0x4,
            REMOTE_SERVER = 0x10,
            ALL = INPROC_SERVER | INPROC_HANDLER | LOCAL_SERVER | REMOTE_SERVER
        }

        [System.Runtime.InteropServices.ComImport]
        [System.Runtime.InteropServices.Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumeratorComObject { }

        [System.Runtime.InteropServices.ComImport]
        [System.Runtime.InteropServices.Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
        [System.Runtime.InteropServices.InterfaceType(System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            int NotImpl1();
            [System.Runtime.InteropServices.PreserveSig]
            int GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppDevice);
        }

        [System.Runtime.InteropServices.ComImport]
        [System.Runtime.InteropServices.Guid("D666063F-1587-4E43-81F1-B948E807363F")]
        [System.Runtime.InteropServices.InterfaceType(System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [System.Runtime.InteropServices.PreserveSig]
            int Activate(ref Guid iid, CLSCTX dwClsCtx, IntPtr pActivationParams, [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.IUnknown)] out object ppInterface);
        }

        [System.Runtime.InteropServices.ComImport]
        [System.Runtime.InteropServices.Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
        [System.Runtime.InteropServices.InterfaceType(System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioEndpointVolume
        {
            int RegisterControlChangeNotify(IntPtr pNotify);
            int UnregisterControlChangeNotify(IntPtr pNotify);
            [System.Runtime.InteropServices.PreserveSig]
            int GetChannelCount(out uint pnChannelCount);
            [System.Runtime.InteropServices.PreserveSig]
            int SetMasterVolumeLevel(float fLevelDB, ref Guid pguidEventContext);
            [System.Runtime.InteropServices.PreserveSig]
            int SetMasterVolumeLevelScalar(float fLevel, ref Guid pguidEventContext);
            [System.Runtime.InteropServices.PreserveSig]
            int GetMasterVolumeLevel(out float pfLevelDB);
            [System.Runtime.InteropServices.PreserveSig]
            int GetMasterVolumeLevelScalar(out float pfLevel);
            [System.Runtime.InteropServices.PreserveSig]
            int SetChannelVolumeLevel(uint nChannel, float fLevelDB, ref Guid pguidEventContext);
            [System.Runtime.InteropServices.PreserveSig]
            int SetChannelVolumeLevelScalar(uint nChannel, float fLevel, ref Guid pguidEventContext);
            [System.Runtime.InteropServices.PreserveSig]
            int GetChannelVolumeLevel(uint nChannel, out float pfLevelDB);
            [System.Runtime.InteropServices.PreserveSig]
            int GetChannelVolumeLevelScalar(uint nChannel, out float pfLevel);
            [System.Runtime.InteropServices.PreserveSig]
            int SetMute([System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)] bool bMute, ref Guid pguidEventContext);
            [System.Runtime.InteropServices.PreserveSig]
            int GetMute([System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)] out bool pbMute);
            int GetVolumeStepInfo(out uint pnStep, out uint pnStepCount);
            int VolumeStepUp(ref Guid pguidEventContext);
            int VolumeStepDown(ref Guid pguidEventContext);
            int QueryHardwareSupport(out uint pdwHardwareSupportMask);
            int GetVolumeRange(out float pflVolumeMindB, out float pflVolumeMaxdB, out float pflVolumeIncrementdB);
        }
    }
}

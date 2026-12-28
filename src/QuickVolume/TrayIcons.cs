using System;

namespace QuickVolume
{
    internal enum TrayIconStyle
    {
        WhiteSpeaker,
        BlackSpeaker,
        BlueSpeaker,
        CyanSpeaker,

        CyanFillSpeaker,
        CyanWaveSpeaker,

        WhiteNumber,
        BlackNumber,
        BlueNumber,
        CyanNumber,

        WhiteCornerDial,
        BlackCornerDial,
        BlueCornerDial,
        RedCornerDial,
        GreenCornerDial,

        WhiteBoldWedge,
        BlackBoldWedge,
        BlueBoldWedge,
        CyanBoldWedge,

        WhitePixelWedge,
        BlackPixelWedge,
        BluePixelWedge,
        CyanPixelWedge,

        HBarPercentWhite,
        HBarPercentBlack,
        HBarPercentBlue,
        HBarPercentCyan,

        WhiteArcGauge,
        BlueArcGauge,

        WhiteRing,
        BlackRing,
        BlueRing,
        CyanRing,

        WhiteRingNumber,
        BlackRingNumber,
        BlueRingNumber,
        CyanRingNumber,

        AmberStripeTriangle,
        RedStripeTriangle,
        CyanStripeTriangle,
        AmberGridTriangle,
        RedGridTriangle,
        CyanGridTriangle,

        BoldDigitWedge,
        CyanGrilleMeter,
        CyanBevelMeter,
        LedGridMeter,
        LedStairMeter
    }

    internal sealed class TrayIconInfo
    {
        public string Name;
        public TrayIconStyle Style;

        public TrayIconInfo(string name, TrayIconStyle style)
        {
            Name = name;
            Style = style;
        }
    }

    internal static class TrayIconCatalog
    {
        public const string DefaultName = "White Speaker";

        // Add another entry here and it appears automatically in Settings -> Tray icon.
        public static readonly TrayIconInfo[] All =
        {
            new TrayIconInfo("White Speaker", TrayIconStyle.WhiteSpeaker),
            new TrayIconInfo("Black Speaker", TrayIconStyle.BlackSpeaker),
            new TrayIconInfo("Blue Speaker", TrayIconStyle.BlueSpeaker),
            new TrayIconInfo("Cyan Speaker", TrayIconStyle.CyanSpeaker),

            new TrayIconInfo("Cyan Fill Speaker", TrayIconStyle.CyanFillSpeaker),
            new TrayIconInfo("Cyan Wave Speaker", TrayIconStyle.CyanWaveSpeaker),

            new TrayIconInfo("White Number", TrayIconStyle.WhiteNumber),
            new TrayIconInfo("Black Number", TrayIconStyle.BlackNumber),
            new TrayIconInfo("Blue Number", TrayIconStyle.BlueNumber),
            new TrayIconInfo("Cyan Number", TrayIconStyle.CyanNumber),

            new TrayIconInfo("White Corner Dial", TrayIconStyle.WhiteCornerDial),
            new TrayIconInfo("Black Corner Dial", TrayIconStyle.BlackCornerDial),
            new TrayIconInfo("Blue Corner Dial", TrayIconStyle.BlueCornerDial),
            new TrayIconInfo("Red Corner Dial", TrayIconStyle.RedCornerDial),
            new TrayIconInfo("Green Corner Dial", TrayIconStyle.GreenCornerDial),

            new TrayIconInfo("White Bold Number + Wedge", TrayIconStyle.WhiteBoldWedge),
            new TrayIconInfo("Black Bold Number + Wedge", TrayIconStyle.BlackBoldWedge),
            new TrayIconInfo("Blue Bold Number + Wedge", TrayIconStyle.BlueBoldWedge),
            new TrayIconInfo("Cyan Bold Number + Wedge", TrayIconStyle.CyanBoldWedge),

            new TrayIconInfo("White Number + Wedge", TrayIconStyle.WhitePixelWedge),
            new TrayIconInfo("Black Number + Wedge", TrayIconStyle.BlackPixelWedge),
            new TrayIconInfo("Blue Number + Wedge", TrayIconStyle.BluePixelWedge),
            new TrayIconInfo("Cyan Number + Wedge", TrayIconStyle.CyanPixelWedge),

            new TrayIconInfo("Horizontal Bar + % (White)", TrayIconStyle.HBarPercentWhite),
            new TrayIconInfo("Horizontal Bar + % (Black)", TrayIconStyle.HBarPercentBlack),
            new TrayIconInfo("Horizontal Bar + % (Blue)", TrayIconStyle.HBarPercentBlue),
            new TrayIconInfo("Horizontal Bar + % (Cyan)", TrayIconStyle.HBarPercentCyan),

            new TrayIconInfo("White Arc Gauge", TrayIconStyle.WhiteArcGauge),
            new TrayIconInfo("Blue Arc Gauge", TrayIconStyle.BlueArcGauge),

            new TrayIconInfo("White Ring", TrayIconStyle.WhiteRing),
            new TrayIconInfo("Black Ring", TrayIconStyle.BlackRing),
            new TrayIconInfo("Blue Ring", TrayIconStyle.BlueRing),
            new TrayIconInfo("Cyan Ring", TrayIconStyle.CyanRing),

            new TrayIconInfo("White Ring Number", TrayIconStyle.WhiteRingNumber),
            new TrayIconInfo("Black Ring Number", TrayIconStyle.BlackRingNumber),
            new TrayIconInfo("Blue Ring Number", TrayIconStyle.BlueRingNumber),
            new TrayIconInfo("Cyan Ring Number", TrayIconStyle.CyanRingNumber),

            new TrayIconInfo("Amber Stripe Triangle", TrayIconStyle.AmberStripeTriangle),
            new TrayIconInfo("Red Stripe Triangle", TrayIconStyle.RedStripeTriangle),
            new TrayIconInfo("Cyan Stripe Triangle", TrayIconStyle.CyanStripeTriangle),
            new TrayIconInfo("Amber Grid Triangle", TrayIconStyle.AmberGridTriangle),
            new TrayIconInfo("Red Grid Triangle", TrayIconStyle.RedGridTriangle),
            new TrayIconInfo("Cyan Grid Triangle", TrayIconStyle.CyanGridTriangle),

            new TrayIconInfo("Bold Digit Wedge", TrayIconStyle.BoldDigitWedge),
            new TrayIconInfo("Cyan Grille Meter", TrayIconStyle.CyanGrilleMeter),
            new TrayIconInfo("Cyan Bevel Meter", TrayIconStyle.CyanBevelMeter),
            new TrayIconInfo("LED Grid Meter", TrayIconStyle.LedGridMeter),
            new TrayIconInfo("LED Stair Meter", TrayIconStyle.LedStairMeter)
        };

        public static TrayIconInfo Get(string name)
        {
            foreach (TrayIconInfo info in All)
            {
                if (string.Equals(info.Name, name, StringComparison.OrdinalIgnoreCase))
                    return info;
            }
            return All[0];
        }
    }
}

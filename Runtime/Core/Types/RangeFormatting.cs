using System;

namespace MiradorWorks.Settings
{
    /// <summary>
    /// Pure formatting logic of RangeSetting, testable without asset.
    /// </summary>
    internal sealed class RangeFormatting
    {
        public const int MaxDecimals = 6;

        public static string Format(float value, RangeValueFormat format, int decimals, IFormatProvider provider)
        {
            decimals = Math.Clamp(decimals, 0, MaxDecimals);

            switch (format)
            {
                case RangeValueFormat.Percent:
                    // "P" multiplies by 100 and places the % sign the way the culture writes it
                    return value.ToString("P" + decimals, provider);

                case RangeValueFormat.Multiplier:
                    // "0.##": up to N decimals, without trailing zeros (x1.5, not x1.50)
                    string pattern = decimals > 0 ? "0." + new string('#', decimals) : "0";
                    return "x" + value.ToString(pattern, provider);

                default:
                    return value.ToString("F" + decimals, provider);
            }
        }
    }
}
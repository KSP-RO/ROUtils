//Taken from ProceduralParts
using System;
using UnityEngine;
using System.Collections.Generic;

// ReSharper disable once CheckNamespace
namespace ROUtils
{
    public static class MathUtils
    {
        /// <summary>
        /// Clamp a value between the max and min values. If &lt; min it will be changed to min, if &gt; max it will be changed to max.
        /// </summary>
        /// <param name="value">Value to clamp</param>
        /// <param name="min">Minimum</param>
        /// <param name="max">Maximum</param>
        /// <returns>true if the value has been clamped.</returns>
        public static bool TestClamp(ref float value, float min, float max)
        {
            if (value < min) {
                value = min;
                return true;
            }
            if (value > max) {
                value = max;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Round value to the nearest. 
        /// </summary>
        /// <param name="value">Value to round</param>
        /// <param name="precision">Precision, eg 0.1, 0.02, 0.005</param>
        /// <returns>The rounded value</returns>
        public static float RoundTo(float value, float precision)
        {
            return Mathf.Round(value / precision) * precision;
        }

        /// <summary>
        /// Takes a normalized value and converts it to an array index
        /// </summary>
        /// <param name="norm"></param>
        /// <param name="levels"></param>
        /// <returns></returns>
        public static int GetIndexFromNorm(float norm, int levels)
        {
            norm *= (levels - 1);
            norm += 0.01f;
            return (int)norm;
        }

        public static double SumThrough(this List<double> list, int idx)
        {
            double sum = 0d;
            for (int i = idx + 1; i-- > 0;)
            {
                sum += list[i];
            }

            return sum;
        }

        public static float SumThrough(this List<float> list, int idx)
        {
            float sum = 0f;
            for (int i = idx + 1; i-- > 0;)
            {
                sum += list[i];
            }

            return sum;
        }

        public static int SumThrough(this List<int> list, int idx)
        {
            int sum = 0;
            for (int i = idx + 1; i-- > 0;)
            {
                sum += list[i];
            }

            return sum;
        }

        public static int SumThrough(this List<bool> list, int idx)
        {
            int sum = 0;
            for (int i = idx + 1; i-- > 0;)
            {
                if (list[i])
                    ++sum;
            }

            return sum;
        }

        /// <summary>
        /// Format a numeric value using SI prefexes. 
        /// 
        /// eg: 13401 -> 13.4 k
        /// 
        /// </summary>
        /// <param name="value">value to format</param>
        /// <param name="unit">unit string</param>
        /// <param name="exponent">Exponennt to the existing value. eg: if value was km rather than m this would be 3.</param>
        /// <param name="sigFigs">number of signifigant figures to display</param>
        /// <returns></returns>
        public static string ToStringSI(this double value, int sigFigs = 3, int exponent = 0, string unit = null)
        {
            SIPrefix prefix = value.GetSIPrefix(exponent);
            return prefix.FormatSI(value, sigFigs, exponent, unit);
        }

        /// <summary>
        /// Format a numeric value using SI prefexes. 
        /// 
        /// eg: 13401 -> 13.4 k
        /// 
        /// </summary>
        /// <param name="value">value to format</param>
        /// <param name="unit">unit string</param>
        /// <param name="exponent">Exponennt to the existing value. eg: if value was km rather than m this would be 3.</param>
        /// <param name="sigFigs">number of signifigant figures to display</param>
        /// <returns></returns>
        public static string ToStringSI(this float value, int sigFigs = 3, int exponent = 0, string unit = null)
        {
            SIPrefix prefix = value.GetSIPrefix(exponent);
            return prefix.FormatSI(value, sigFigs, exponent, unit);
        }

        public static string FormatSI(this SIPrefix pfx, double value, int sigFigs = 3, int exponent = 0, string unit = null)
        {
            return string.Format("{0}{1}{2}", pfx.GetFormatter(value, sigFigs, exponent)(value), pfx.PrefixString(), unit);
        }

        /// <summary>
        /// This extension of the standard string format method has available an extra standard format.
        ///
        /// Examples:
        /// <list type="bullet">
        /// <item>12.ToStringExt("S") -> "12"  (up to 3 significant figures, trailing zeros dropped)</item>
        /// <item>12.ToStringExt("S3") -> "12.0"</item>
        /// <item>120.ToStringExt("S3") -> "120"</item>
        /// <item>1254.ToStringExt("S3") -> "1250"  (4 digit numbers do not use k as a special case)</item>
        /// <item>12540.ToStringExt("S3") -> "12.5k"  (using SI prefixes)</item>
        /// <item>12540.ToStringExt("S4") -> "12.54k"  (more significant figures)</item>
        /// <item>(12.54).ToStringExt("S4+3") -> "12.54k"  (+3 means the 'natural prefix' is k)</item>
        /// <item>(1.254).ToStringExt("S4-3") -> "1.254m"  (-3 means the 'natural prefix' is m)</item>
        /// </list>
        /// </summary>
        public static string ToStringExt(this double value, string format)
        {
            if (format[0] == 'S' || format[0] == 's') {
                if (format.Length == 1) {
                    SIPrefix prefix = value.GetSIPrefix();
                    double scaled = value.RoundSigFigs() / Math.Pow(10, (int)prefix);
                    return scaled.ToString("0.###") + prefix.PrefixString();
                }
                int pmi = format.IndexOf('+');
                int sigFigs;
                if (pmi < 0) {
                    pmi = format.IndexOf('-');
                    if (pmi < 0) {
                        sigFigs = int.Parse(format.Substring(1));
                        return ToStringSI(value, sigFigs);
                    }
                }
                sigFigs = int.Parse(format.Substring(1, pmi - 1));
                int exponent = int.Parse(format.Substring(pmi));
                return ToStringSI(value, sigFigs, exponent);
            }
            return value.ToString(format);
        }

        /// <summary>
        /// ToStringExt for floats. See doc for doubles.
        /// </summary>
        public static string ToStringExt(this float value, string format)
        {
            return ToStringExt((double)value, format);
        }

        /// <summary>
        /// Parse a string in SI format - with SI unit prefix to a double.
        /// Note - units must not be present.
        /// </summary>
        public static bool TryParseExt(string str, out double value)
        {
            str = str.Trim();
            if (str.Length == 0) {
                value = 0;
                return false;
            }

            char last = str[str.Length - 1];

            if (char.IsDigit(last))
                return double.TryParse(str, out value);

            double exponent;
            int newLen = str.Length - 1;
            switch (last) {
                case 'k': exponent = 1e3; break;
                case 'M': exponent = 1e6; break;
                case 'G': exponent = 1e9; break;
                case 'T': exponent = 1e12; break;
                case 'P': exponent = 1e15; break;
                case 'E': exponent = 1e18; break;
                case 'Z': exponent = 1e21; break;
                case 'Y': exponent = 1e24; break;
                case 'm':
                    exponent = 1e-3; break;
                case '\x3bc':
                case '\xb5':
                case 'u':
                    exponent = 1e-6; break;
                case 'c':
                    if (!str.EndsWith("mic")) {
                        value = 0;
                        return false;
                    }
                    newLen = str.Length - 3;
                    exponent = 1e-6;
                    break;
                case 'n': exponent = 1e-9; break;
                case 'p': exponent = 1e-12; break;
                case 'f': exponent = 1e-15; break;
                case 'a': exponent = 1e-18; break;
                case 'z': exponent = 1e-21; break;
                case 'y': exponent = 1e-24; break;
                default:
                    value = 0;
                    return false;
            }

            double parsed;
            if (!double.TryParse(str.Substring(0, newLen), out parsed)) {
                value = 0;
                return false;
            }

            value = parsed * exponent;
            return true;
        }

        /// <summary>
        /// Parse a string in SI format - with SI unit prefix to a float.
        /// Note - units must not be present.
        /// </summary>
        public static bool TryParseExt(string str, out float value)
        {
            double dVal;
            if (TryParseExt(str, out dVal)) {
                value = (float)dVal;
                return true;
            }
            value = 0;
            return false;
        }

        /// <summary>
        /// Round a number to a set number of significant figures.
        /// </summary>
        /// <param name="d">number to round</param>
        /// <param name="sigFigs">number of significant figures, defaults to 3</param>
        /// <returns></returns>
        public static float RoundSigFigs(this float d, int sigFigs = 3)
        {
            return (float)RoundSigFigs((double)d, sigFigs);
        }

        /// <summary>
        /// Round a number to a set number of significant figures.
        /// </summary>
        /// <param name="value">number to round</param>
        /// <param name="sigFigs">number of significant figures, defaults to 3</param>
        /// <returns></returns>
        public static double RoundSigFigs(this double value, int sigFigs = 3)
        {
            // Log10 has no usable result for these
            if (value == 0 || double.IsNaN(value) || double.IsInfinity(value))
                return value;

            int exponent = (int)Math.Floor(Math.Log10(Math.Abs(value))) - sigFigs + 1;
            return RoundToPowerOf10(value, exponent);
        }

        /// <summary>
        /// Round a number to the nearest multiple of 10^exponent.
        /// </summary>
        private static double RoundToPowerOf10(double value, int exponent)
        {
            if (exponent < 0)
            {
                // Negative powers of 10 are not exact in binary, so scale by the positive power instead
                double mult = Math.Pow(10, -exponent);
                return Math.Round(value * mult) / mult;
            }

            double div = Math.Pow(10, exponent);
            return Math.Round(value / div) * div;
        }

        /// <summary>
        /// Find the SI prefix for a number
        /// </summary>
        /// <param name="value">The value to find the prefix for</param>
        /// <param name="exponent">The natural exponent, if your value was km rather than m, use 3</param>
        public static SIPrefix GetSIPrefix(this double value, int exponent = 0)
        {
            // ReSharper disable once CompareOfFloatsByEqualityOperator
            if (value == 0 || double.IsNaN(value) || double.IsInfinity(value))
                return SIPrefix.None;

            int exp = (int)Math.Floor(Math.Log10(Math.Abs(value))) + exponent;

            if (exp <= 3 && exp >= -1)
                return SIPrefix.None;
            if (exp < 0)
                return (SIPrefix)((exp - 2) / 3 * 3);
            return (SIPrefix)(exp / 3 * 3);
        }

        /// <summary>
        /// Find the SI prefix for a number
        /// </summary>
        public static SIPrefix GetSIPrefix(this float value, int exponent = 0)
        {
            return GetSIPrefix((double)value, exponent);
        }

        /// <summary>
        /// The prefix string for a particular exponent. Note Micro will use the string "mic" rather than "µ", so is longer.
        /// </summary>
        public static string PrefixString(this SIPrefix pfx)
        {
            switch (pfx) {
                case SIPrefix.None: return "";
                case SIPrefix.Kilo: return "k";
                case SIPrefix.Mega: return "M";
                case SIPrefix.Giga: return "G";
                case SIPrefix.Tera: return "T";
                case SIPrefix.Peta: return "P";
                case SIPrefix.Exa: return "E";
                case SIPrefix.Zotta: return "Z";
                case SIPrefix.Yotta: return "Y";
                case SIPrefix.Milli: return "m";
                case SIPrefix.Micro: return "u";
                case SIPrefix.Nano: return "n";
                case SIPrefix.Pico: return "p";
                case SIPrefix.Femto: return "f";
                case SIPrefix.Atto: return "a";
                case SIPrefix.Zepto: return "z";
                case SIPrefix.Yocto: return "y";
                default: throw new ArgumentException("Illegal prefix", "pfx");
            }
        }

        /// <summary>
        /// Round a value with respect the the given SI prefix.
        /// 
        /// eg:
        /// SIPrefix.Mega.Round(34.456e6f, digits:1) -> 34.5e6f
        /// 
        /// </summary>
        /// <param name="pfx">The SI prefix</param>
        /// <param name="value">Value to round</param>
        /// <param name="digits">Number of decimal places. Negatives will work (eg: -1 rounds to nearest 10)</param>
        /// <param name="exponent">Natural exponent of value, eg: use 3 if value is km rather than m</param>
        /// <returns></returns>
        public static float Round(this SIPrefix pfx, float value, int digits = 3, int exponent = 0)
        {
            return (float)pfx.Round((double)value, digits, exponent);
        }

        /// <summary>
        /// Round a value with respect the the given SI prefix.
        /// 
        /// eg:
        /// SIPrefix.Mega.Round(34.456e6, digits:1) -> 34.5e6
        /// 
        /// </summary>
        /// <param name="pfx">The SI prefix</param>
        /// <param name="value">Value to round</param>
        /// <param name="digits">Number of decimal places. Negatives will work (eg: -1 rounds to nearest 10)</param>
        /// <param name="exponent">Natural exponent of value, eg: use 3 if value is km rather than m</param>
        /// <returns></returns>
        public static double Round(this SIPrefix pfx, double value, int digits = 3, int exponent = 0)
        {
            return RoundToPowerOf10(value, (int)pfx - digits - exponent);
        }

        /// <summary>
        /// Get a formatter function. This is useful when you have a range of values you'd like formatted the same way.
        /// </summary>
        /// <param name="pfx">The SI prefix</param>
        /// <param name="value">Value that decides the number of decimal places</param>
        /// <param name="sigFigs">Number of significant figures. Anything below 1 is treated as 1.</param>
        /// <param name="exponent">Natural exponent of value, eg: use 3 if value is km rather than m</param>
        public static Func<double, string> GetFormatter(this SIPrefix pfx, double value, int sigFigs = 3, int exponent = 0)
        {
            sigFigs = Math.Max(sigFigs, 1);

            // Log10 has no usable result for zero, NaN and infinity
            int exp = 0;
            if (value != 0 && !double.IsNaN(value) && !double.IsInfinity(value))
            {
                // Round first, so that 9.999 is treated as 10.0 and doesn't get an extra digit
                double rounded = value.RoundSigFigs(sigFigs);
                exp = (int)Math.Floor(Math.Log10(Math.Abs(rounded))) - (int)pfx + exponent;
            }
            double div = Math.Pow(10, (int)pfx - exponent);

            if (exp >= sigFigs) {
                double mult = Math.Pow(10, exp - sigFigs + 1);
                return v => (Math.Round(v / div / mult) * mult).ToString("F0");
            }
            return v => (v / div).ToString("F" + (sigFigs - exp - 1));
        }


        /// <summary>
        /// Formats a mass in tons as either tons if >= 1.0, or as grams if &lt; 1.0
        /// </summary>
        public static string FormatMass(float mass, int sigFigs = 4, int exponent = 0)
        {
            return mass < 1.0f ?
                mass.ToStringSI(sigFigs, exponent + 6, "g") :
                mass.ToStringSI(sigFigs, exponent, "t");
        }

        /// <summary>
        /// Formats a mass in tons as either tons if >= 1.0, or as grams if &lt; 1.0
        /// </summary>
        public static string FormatMass(double mass, int sigFigs = 4, int exponent = 0)
        {
            return mass < 1.0d ?
                mass.ToStringSI(sigFigs, exponent + 6, "g") :
                mass.ToStringSI(sigFigs, exponent, "t");
        }

        public static string PrintMass(double mass, int sigFigs = 3, bool longPrefix = false)
        {
            return mass < 1d ? KSPUtil.PrintSI(mass * 1000d * 1000d, longPrefix ? "grams" : "g", sigFigs, longPrefix) : KSPUtil.PrintSI(mass, longPrefix ? "tons" : "t", sigFigs, longPrefix);
        }
    }

    /// <summary>
    /// SI Prefix. If cast as an int, the base 10 log for the prefix will be produced.
    /// </summary>
    public enum SIPrefix
    {
        None = 0,
        Kilo = 3,
        Mega = 6,
        Giga = 9,
        Tera = 12,
        Peta = 15,
        Exa = 18,
        Zotta = 21,
        Yotta = 24,
        Milli = -3,
        Micro = -6,
        Nano = -9,
        Pico = -12,
        Femto = -15,
        Atto = -18,
        Zepto = -21,
        Yocto = -24
    }
}

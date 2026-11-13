using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Navtrack.Listener.Models;

namespace Navtrack.Listener.Helpers;

public static class GpsUtil
{
    public static bool IsValidLatitude(double? latitude) => latitude is >= -90 and <= 90;

    public static bool IsValidLongitude(double? longitude) => longitude is >= -180 and <= 180;

    public static double ConvertDmmLatToDecimal(string point, string cardinalDirection) =>
        ConvertDmmToDecimal(@"(\d+)(\d\d.\d+)", point, cardinalDirection);
        
    public static double ConvertDmmLongToDecimal(string point, string cardinalDirection) =>
        ConvertDmmToDecimal(@"(\d+)(\d\d.\d+)", point, cardinalDirection);

    public static decimal ConvertDmsToDecimal(string regExPattern, string point, string cardinalDirection)
    {
        MatchCollection matchCollection = new Regex(regExPattern).Matches(point);

        int multiplier = cardinalDirection == "S" || cardinalDirection == "W" ? -1 : 1;
        decimal degrees = decimal.Parse(matchCollection[0].Groups[1].Value);
        decimal minutes = decimal.Parse(matchCollection[0].Groups[2].Value) / 60;
        decimal seconds = decimal.Parse(matchCollection[0].Groups[3].Value) / 3600;

        return Math.Round((degrees + minutes + seconds) * multiplier, 6, MidpointRounding.ToZero);
    }

    public static double ConvertDmmToDecimal(double degrees, double minutes, CardinalPoint cardinalPoint)
    {
        int multiplier = cardinalPoint is CardinalPoint.South or CardinalPoint.West ? -1 : 1;
          
        // Truncate decimal coordinates without binary floating-point rounding at the six-digit boundary.
        decimal decimalDegrees = decimal.Parse(degrees.ToString("G15", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        decimal decimalMinutes = decimal.Parse(minutes.ToString("G15", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        decimal coordinate = (decimalDegrees + decimalMinutes / 60) * multiplier;
        return (double)Math.Round(coordinate, 6, MidpointRounding.ToZero);
    }

    public static double ConvertStringToDecimal(string value, string cardinalDirection)
    {
        int multiplier = cardinalDirection is "S" or "W" ? -1 : 1;

        double result = double.Parse(value) * multiplier;

        return result;
    }

    public static double Convert(GpsFormat dateFormat, params string[] input)
    {
        return dateFormat switch
        {
            _ => Parse_DDDmmmmmm(input)
        };
    }

    private static double ConvertDmmToDecimal(string regExPattern, string point, string cardinalDirection)
    {
        MatchCollection matchCollection = new Regex(regExPattern).Matches(point);

        double degrees = double.Parse(matchCollection[0].Groups[1].Value);
        double minutes = double.Parse(matchCollection[0].Groups[2].Value);

        CardinalPoint cardinalPoint = cardinalDirection is "S" or "W" ? CardinalPoint.South : CardinalPoint.North;
        return ConvertDmmToDecimal(degrees, minutes, cardinalPoint);
    }

    private static double Parse_DDDmmmmmm(IReadOnlyList<string> input)
    {
        Match coordinateMatch = new Regex("(\\d{2,3})(\\d{2})(\\d{4})").Match(input[0]); // DD(D) mm mmmm

        return ConvertDmmLatToDecimal(
            $"{coordinateMatch.Groups[1].Value}{coordinateMatch.Groups[2].Value}.{coordinateMatch.Groups[3].Value}",
            input[1]);
    }
}

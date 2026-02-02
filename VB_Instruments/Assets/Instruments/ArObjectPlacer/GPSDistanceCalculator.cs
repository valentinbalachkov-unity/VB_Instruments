using System;

public class GPSDistanceCalculator
{
    public static double userLat;
    public static double userLng;
    
    public static double
        CalculateDistance(double lat1, double lng1, double lat2,
            double lng2)
    {
        const double R = 6371000;
        const double radPerDeg = Math.PI / 180;

        double lat1Rad = lat1 * radPerDeg;
        double lat2Rad = lat2 * radPerDeg;
        double deltaLat = (lat2 - lat1) * radPerDeg;
        double deltaLng = (lng2 - lng1) * radPerDeg;

        double a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                   Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                   Math.Sin(deltaLng / 2) * Math.Sin(deltaLng / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }
}
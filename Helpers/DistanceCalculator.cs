namespace BreweryApi.Helpers
{
    public static class DistanceCalculator
    {
        public static double? CalculateDistance(double? lat1, double? lon1, double? lat2, double? lon2)
        {
            if (!lat1.HasValue || !lon1.HasValue || !lat2.HasValue || !lon2.HasValue)
                return null;

            double deltaLat = lat2.Value - lat1.Value;
            double deltaLon = lon2.Value - lon1.Value;

            double distance = Math.Sqrt(deltaLat * deltaLat + deltaLon * deltaLon) * 111;
            return distance; 
        }
    }
}

namespace ClassLegacyLibrary
{
    public class GeoCalculator : IGeoCalculator, IUnitConverter
    {   
        private const double EarthRadiusKm = 6371.0;
        private const double DegreesToRadians = Math.PI / 180.0;
        private const double KmToMilesFactor = 0.621371;
        private const double MilesToKmFactor = 1.60934;
        private const double MetersToFeetFactor = 3.28084;
        private const double FeetToMetersFactor = 0.3048;
        private const double HectaresToAcresFactor = 2.47105;
        private const double AcresToHectaresFactor = 0.404686;

        private const double MinLatitude = -90.0;
        private const double MaxLatitude = 90.0;
        private const double MinLongitude = -180.0;
        private const double MaxLongitude = 180.0;

        private void ValidateCoordinate(double latitude, double longitude, string paramName)
        {
            if (latitude < MinLatitude || latitude > MaxLatitude)
                throw new ArgumentOutOfRangeException(nameof(latitude),
                    $"Широта должна быть в диапазоне [{MinLatitude}, {MaxLatitude}]");

            if (longitude < MinLongitude || longitude > MaxLongitude)
                throw new ArgumentOutOfRangeException(nameof(longitude),
                    $"Долгота должна быть в диапазоне [{MinLongitude}, {MaxLongitude}]");
        }

        private void ValidatePositive(double value, string paramName)
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(paramName,
                    $"{paramName} не может быть отрицательным");
        }

        public double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            ValidateCoordinate(lat1, lon1, "координат точки 1");
            ValidateCoordinate(lat2, lon2, "координат точки 2");

            double rlat1 = ToRadians(lat1);
            double rlon1 = ToRadians(lon1);
            double rlat2 = ToRadians(lat2);
            double rlon2 = ToRadians(lon2);

            double dlat = rlat2 - rlat1;
            double dlon = rlon2 - rlon1;
            double a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                      Math.Cos(rlat1) * Math.Cos(rlat2) *
                      Math.Sin(dlon / 2) * Math.Sin(dlon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusKm * c;
        }

        public double GetAzimuth(double lat1, double lon1, double lat2, double lon2)
        {
            ValidateCoordinate(lat1, lon1, "координат точки 1");
            ValidateCoordinate(lat2, lon2, "координат точки 2");

            double rlat1 = ToRadians(lat1);
            double rlon1 = ToRadians(lon1);
            double rlat2 = ToRadians(lat2);
            double rlon2 = ToRadians(lon2);

            double dlon = rlon2 - rlon1;
            double y = Math.Sin(dlon) * Math.Cos(rlat2);
            double x = Math.Cos(rlat1) * Math.Sin(rlat2) -
                      Math.Sin(rlat1) * Math.Cos(rlat2) * Math.Cos(dlon);

            double az = Math.Atan2(y, x);
            return (az * 180 / Math.PI + 360) % 360;
        }

        public double KmToMiles(double km)
        {
            ValidatePositive(km, nameof(km));
            return km * KmToMilesFactor;
        }

        public double MilesToKm(double miles)
        {
            ValidatePositive(miles, nameof(miles));
            return miles * MilesToKmFactor;
        }

        public double MetersToFeet(double meters)
        {
            ValidatePositive(meters, nameof(meters));
            return meters * MetersToFeetFactor;
        }

        public double FeetToMeters(double feet)
        {
            ValidatePositive(feet, nameof(feet));
            return feet * FeetToMetersFactor;
        }

        public double HectaresToAcres(double hectares)
        {
            ValidatePositive(hectares, nameof(hectares));
            return hectares * HectaresToAcresFactor;
        }

        public double AcresToHectares(double acres)
        {
            ValidatePositive(acres, nameof(acres));
            return acres * AcresToHectaresFactor;
        }

        // Вспомогательные публичные методы
        public double ToRadians(double deg)
        {
            return deg * DegreesToRadians;
        }

        public double Convert(string from, string to, double val)
        {
            ValidatePositive(val, nameof(val));

            if (string.IsNullOrWhiteSpace(from))
                throw new ArgumentException("Единица измерения 'from' не может быть пустой", nameof(from));

            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Единица измерения 'to' не может быть пустой", nameof(to));

            string fromLower = from.ToLower();
            string toLower = to.ToLower();

            if (fromLower == "km" && toLower == "miles")
                return KmToMiles(val);
            else if (fromLower == "miles" && toLower == "km")
                return MilesToKm(val);
            else if (fromLower == "meters" && toLower == "feet")
                return MetersToFeet(val);
            else if (fromLower == "feet" && toLower == "meters")
                return FeetToMeters(val);
            else if (fromLower == "hectares" && toLower == "acres")
                return HectaresToAcres(val);
            else if (fromLower == "acres" && toLower == "hectares")
                return AcresToHectares(val);
            else
                throw new ArgumentException($"Неизвестная конвертация: {from} -> {to}");
        }
    }
}

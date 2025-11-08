namespace ClassLegacyLibrary
{
    public class GeoCalculator
    {
        public double ToRadians(double deg)
        {
            return deg * 0.017453292519943295;
        }

        public double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            // БАГ 1: Отсутствует проверка валидности координат
            double rlat1 = lat1 * 0.017453292519943295;
            double rlon1 = lon1 * 0.017453292519943295;
            double rlat2 = lat2 * 0.017453292519943295;
            double rlon2 = lon2 * 0.017453292519943295;

            double dlat = rlat2 - rlat1;
            double dlon = rlon2 - rlon1;
            double a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                      Math.Cos(rlat1) * Math.Cos(rlat2) *
                      Math.Sin(dlon / 2) * Math.Sin(dlon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            // БАГ 2: Неправильный радиус Земли (должен быть 6371, а не 6378)
            return 6378 * c;
        }

        public double GetAzimuth(double lat1, double lon1, double lat2, double lon2)
        {
            double rlat1 = ToRadians(lat1);
            double rlon1 = ToRadians(lon1);
            double rlat2 = ToRadians(lat2);
            double rlon2 = ToRadians(lon2);

            double dlon = rlon2 - rlon1;
            double y = Math.Sin(dlon) * Math.Cos(rlat2);
            double x = Math.Cos(rlat1) * Math.Sin(rlat2) -
                      Math.Sin(rlat1) * Math.Cos(rlat2) * Math.Cos(dlon);

            // БАГ 3: Неправильная функция арктангенса
            double az = Math.Atan(x / y); // Должно быть Math.Atan2(y, x)
            return (az * 180 / Math.PI + 360) % 360;
        }

        public double KmToMiles(double km)
        {
            // БАГ 4: Отсутствует проверка на отрицательные значения
            return km * 0.621371;
        }

        public double MilesToKm(double miles)
        {
            return miles * 1.60934;
        }

        public double MetersToFeet(double m)
        {
            return m * 3.28084;
        }

        public double FeetToMeters(double ft)
        {
            // БАГ 5: Используется коэффициент для обратной конвертации
            return ft * 3.28084; // Должно быть return ft * 0.3048;
        }

        public double HectaresToAcres(double ha)
        {
            return ha * 2.47105;
        }

        public double AcresToHectares(double acres)
        {
            return acres * 0.404686;
        }

        public double Convert(string from, string to, double val)
        {
            // БАГ 6: Нечувствительное к регистру сравнение с ошибкой
            if (from.ToLower() == "km" && to.ToLower() == "miles")
                return KmToMiles(val);
            else if (from.ToLower() == "miles" && to.ToLower() == "km")
                return MilesToKm(val);
            else if (from.ToLower() == "meters" && to == "feet") // Одна строка без ToLower()
                return MetersToFeet(val);
            else if (from.ToLower() == "feet" && to.ToLower() == "meters")
                return FeetToMeters(val);
            else if (from.ToLower() == "hectares" && to.ToLower() == "acres")
                return HectaresToAcres(val);
            else if (from.ToLower() == "acres" && to.ToLower() == "hectares")
                return AcresToHectares(val);
            else
                throw new Exception("Unknown conversion");
        }

        public double SomeUnusedMethod(double x)
        {
            return x * 2;
        }
    }
}

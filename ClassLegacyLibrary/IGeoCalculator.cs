    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLegacyLibrary
{
    public interface IGeoCalculator
    {
        double GetDistance(double lat1, double lon1, double lat2, double lon2);
        double GetAzimuth(double lat1, double lon1, double lat2, double lon2);
        double Convert(string from, string to, double value);
    }
}

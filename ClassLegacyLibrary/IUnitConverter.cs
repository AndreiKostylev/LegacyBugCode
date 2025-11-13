using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLegacyLibrary
{
    public interface IUnitConverter
    {
        double KmToMiles(double km);
        double MilesToKm(double miles);
        double MetersToFeet(double meters);
        double FeetToMeters(double feet);
        double HectaresToAcres(double hectares);
        double AcresToHectares(double acres);
    }
}

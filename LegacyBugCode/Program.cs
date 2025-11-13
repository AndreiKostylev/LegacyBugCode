
using System;
using ClassLegacyLibrary;
using GeoLibrary;


namespace GeoLibrary.Client
{
    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new GeoCalculator();
            RunTestsWithImprovedOutput(calculator);

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void RunTestsWithImprovedOutput(IGeoCalculator calculator)
        {
            Console.WriteLine("===GEO CALCULATOR ===\n");

            RunCoordinateTests(calculator);
            RunConversionTests(calculator as IUnitConverter);
            RunValidationTests(calculator);
            RunUniversalConverterTests(calculator);
        }

        static void RunCoordinateTests(IGeoCalculator calculator)
        {
            Console.WriteLine("--- Тесты координат ---");

            try
            {
                double distance = calculator.GetDistance(55.7558, 37.6173, 59.9343, 30.3351);
                Console.WriteLine($"✓ Расстояние Москва-СПб: {distance:F1} км");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка расчета расстояния: {ex.Message}");
            }
        }

        static void RunConversionTests(IUnitConverter converter)
        {
            if (converter == null) return;

            Console.WriteLine("\n--- Тесты конвертации ---");

            try
            {
                double metersToFeet = converter.MetersToFeet(1000);
                double feetToMeters = converter.FeetToMeters(3280.84);
                Console.WriteLine($"✓ 1000 м = {metersToFeet:F2} футов");
                Console.WriteLine($"✓ 3280.84 футов = {feetToMeters:F1} м");

                double hectaresToAcres = converter.HectaresToAcres(50);
                double acresToHectares = converter.AcresToHectares(123.55);
                Console.WriteLine($"✓ 50 га = {hectaresToAcres:F2} акров");
                Console.WriteLine($"✓ 123.55 акров = {acresToHectares:F1} га");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка конвертации: {ex.Message}");
            }
        }

        static void RunValidationTests(IGeoCalculator calculator)
        {
            Console.WriteLine("\n--- Тесты валидации ---");

            try
            {
                calculator.GetDistance(200, 500, 100, 200);
                Console.WriteLine("✗ Невалидные координаты приняты!");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"✓ Валидация координат работает: {ex.ParamName}");
            }

            try
            {
                (calculator as IUnitConverter)?.KmToMiles(-100);
                Console.WriteLine("✗ Отрицательные значения приняты!");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"✓ Валидация отрицательных значений работает: {ex.ParamName}");
            }
        }

        static void RunUniversalConverterTests(IGeoCalculator calculator)
        {
            Console.WriteLine("\n--- Тесты универсального конвертера ---");

            try
            {
                double kmToMiles = calculator.Convert("km", "miles", 100);
                double metersToFeet = calculator.Convert("meters", "feet", 1000);
                Console.WriteLine($"✓ Универсальный конвертер: 100 км = {kmToMiles:F3} миль");
                Console.WriteLine($"✓ Универсальный конвертер: 1000 м = {metersToFeet:F2} футов");

                double uppercaseResult = calculator.Convert("KM", "MILES", 100);
                Console.WriteLine($"✓ Регистронезависимость: {uppercaseResult:F3} миль");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка универсального конвертера: {ex.Message}");
            }
        }
    }
}
using System;
using System.Linq;

/* * Лабораторна робота №7
 * Тема: Обробка структур
 * Виконав: студент 2-го курсу Мельников Тимур
 */

namespace LabWork6
{
    // Структура для опису авіарейсу
    struct SkyUp
    {
        public string Destination;  // Пункт призначення
        public string FlightNumber; // Номер рейсу
        public string PlaneType;    // Тип літака
    }

    class Program
    {
        static void Main(string[] args)
        {
            const int elementsCount = 7;
            SkyUp[] flights = new SkyUp[elementsCount];

            Console.WriteLine("--- Введення даних про рейси SkyUp ---");

            for (int i = 0; i < elementsCount; i++)
            {
                Console.WriteLine($"\nЗапис #{i + 1}:");

                Console.Write("Пункт призначення: ");
                flights[i].Destination = Console.ReadLine() ?? "";

                Console.Write("Номер рейсу: ");
                flights[i].FlightNumber = Console.ReadLine() ?? "";

                Console.Write("Тип літака: ");
                flights[i].PlaneType = Console.ReadLine() ?? "";
            }

            // Сортування масиву за алфавітом пунктів призначення
            flights = flights.OrderBy(f => f.Destination).ToArray();

            Console.WriteLine("\n--- Пошук рейсів за типом літака ---");
            Console.Write("Введіть тип літака для фільтрації: ");
            string searchType = Console.ReadLine() ?? "";

            Console.WriteLine("\nРезультати пошуку (відсортовано за містом):");
            bool isFound = false;

            foreach (var flight in flights)
            {
                // Пошук без урахування регістру літер
                if (flight.PlaneType.Equals(searchType, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Напрямок: {flight.Destination} | Рейс №: {flight.FlightNumber}");
                    isFound = true;
                }
            }

            if (!isFound)
            {
                Console.WriteLine("На жаль, рейсів з таким типом літака не знайдено.");
            }

            Console.WriteLine("\nРоботу завершено. Натисніть Enter для виходу.");
            Console.ReadLine();
        }
    }
}
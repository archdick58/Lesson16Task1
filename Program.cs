using System;

namespace ProjectOne
{
    class House
    {
        private int floors = 1;
        private int year = 2020;
        private string name = "Default";

        // Пустой конструктор
        public House()
        {
            Console.WriteLine("Empty constructor!");
        }

        // Конструктор с двумя параметрами
        public House(int year, string name)
        {
            this.year = year;
            this.name = name;
        }

        // Конструктор с тремя параметрами
        public House(int floors, int year, string name)
        {
            this.floors = floors;
            this.year = year;
            this.name = name;
        }

        // Вывод информации
        public void PrintAll()
        {
            Console.Write(this.name + " built in " + this.year + " year. ");
            Console.WriteLine("In " + this.name + " " + this.floors + " floors.");
        }

        // Подсчет возраста дома
        public int CountYears(int todayYear)
        {
            if (todayYear > this.year)
            {
                return todayYear - this.year;
            }
            else
            {
                Console.WriteLine("House still not built");
                return 0;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            House house1 = new House();

            House house2 = new House(2015, "Sunrise");

            House house3 = new House(12, 2005, "Skyscraper");

            Console.WriteLine();

            house2.PrintAll();
            Console.WriteLine("Age: " + house2.CountYears(2026));

            Console.WriteLine();

            house3.PrintAll();
            Console.WriteLine("Age: " + house3.CountYears(2026));
        }
    }
}
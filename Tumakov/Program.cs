using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("№4.1 && 4.2");
        int[] numberOfDays = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        Console.WriteLine("Введите номер дня: ");
        string input = Console.ReadLine();
        if (int.TryParse(input, out int daysOfYear))
        {
            if (daysOfYear < 1 || daysOfYear > 365)
            {
                Console.WriteLine("Исключение - число должно быть от 1 до 365.");
            }
            else
            {
                int monthNumber = 0;
                int daysNumber = daysOfYear;
                while (daysNumber > numberOfDays[monthNumber])
                {
                    daysNumber -= numberOfDays[monthNumber];
                    monthNumber++; git remote add origin https://github.com/dariacher07/dz4.git
                    git branch -M main
                   git push - u origin main
                }
                Console.WriteLine($"Это {monthNumber + 1} месяц и {daysNumber} день.");
            }
        }
        else
        {
            Console.WriteLine("Некорректный ввод.");
        }
        Console.WriteLine("dz №4.1");
        Console.WriteLine("Введите год: ");
        string userYear = Console.ReadLine();
        Console.WriteLine("Введите номер дня в году: ");
        string userDay = Console.ReadLine();

        if (int.TryParse(userYear, out int year) && int.TryParse(userDay, out int day))
        {
            bool leapYear = false;
            if (year % 400 == 0)
            {
                leapYear = true;
            }
            else if (year % 100 == 0)
            {
                leapYear = false;
            }
            else if (year % 400 == 0)
            {
                leapYear = true;
            }

            int[] monthsDays;
            if (leapYear)
            {
                monthsDays = new int[] { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            }
            else
            {
                monthsDays = new int[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            }

            int DaysInYear = 0;
            foreach (int days in monthsDays)
            {
                DaysInYear += days;
            }

            if (day < 1 || day > DaysInYear)
            {
                Console.WriteLine("Ошибка");
            }
            else
            {
                int dayCount = day;
                int monthNumberOfTheYear = 0;
                while (dayCount > monthsDays[monthNumberOfTheYear])
                {
                    dayCount -= monthsDays[monthNumberOfTheYear];
                    monthNumberOfTheYear++;
                }

                string[] monthsNames = { "января", "февраля", "марта", "апреля", "мая", "июня",
                                         "июля", "августа", "сентября", "октября", "ноября", "декабря" };

                Console.WriteLine($"Этот номер {day} в году {year} соответствует дате: {dayCount} {monthsNames[monthNumberOfTheYear]}");
            }
        }
        else
        {
            Console.WriteLine("Некорректный ввод");
        }
    }
}





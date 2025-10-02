using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("№1");
        Console.WriteLine("Введите последовательность из 10 чисел:");

        int[] number = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Число {i + 1}: ");
            while (!int.TryParse(Console.ReadLine(), out number[i]))
            {
                Console.WriteLine("Ошибка ввода. Нужно целое число:");
                Console.WriteLine($"Число {i + 1}: ");
            }
        }
        bool Ascending = true;
        int notOrdered = -1; 

        for (int i = 0; i < number.Length - 1; i++)
        {
            if (number[i] > number[i + 1])
            {
                Ascending = false;
                notOrdered = i + 2;
                break;
            }
        }

        if (Ascending)
        {
            Console.WriteLine("Последовательность упорядочена по возрастанию.");
        }
        else
        {
            Console.WriteLine($"Последовательность не упорядочена по возрастанию. " +
                $"Первое нарушение на элементе №{notOrdered} (число {number[notOrdered - 1]}).");
        }

        Console.WriteLine("№2");
        int k = 0;
        bool error = false;

        Console.Write("Введите номер карты: ");

        string cardNumber = Console.ReadLine();
        bool noErrors = int.TryParse(cardNumber, out k);

        if (!noErrors)
        {
            Console.WriteLine("Ошибка");
        }
        else if (k < 6 || k > 14)
        {
            Console.WriteLine("Ошибка");
        }
        else
        {
            string cardValue = string.Empty;
            switch (k)
            {
                case 11:
                    cardValue = "Валет";
                    break;
                case 12:
                    cardValue = "Дама";
                    break;
                case 13:
                    cardValue = "Король";
                    break;
                case 14:
                    cardValue = "Туз";
                    break;
                default:
                    cardValue = k.ToString();
                    break;
            }

            Console.WriteLine($"карта с номером {k} имеет достоинство: {cardValue}");
        }
        Console.WriteLine("№3");
        Console.WriteLine("Введите строку: ");
        string input = Console.ReadLine();

        string result = alcoholicDrinks(input);
        Console.WriteLine($"Результат: {result}");

        Console.WriteLine("№4");
        Console.Write("Введите номер дня недели: ");
        if (int.TryParse(Console.ReadLine(), out int dayNumber))
        {
            if (dayNumber >= 1 && dayNumber <= 7)
            {
                DaysOfTheWeek day = (DaysOfTheWeek)dayNumber;
                Console.WriteLine($"День недели: {day}");
            }
            else
            {
                Console.WriteLine("Ошибка");
            }
        }
        else
        {
            Console.WriteLine("Ошибка");
        }
        Console.WriteLine("№5");
        string[] dolls = { "Hello Kitty", "Barbie doll", "Bratz", "Rapunzel", "Hello Kitty"};

        int sumka = 0; 
        foreach (string doll in dolls)
        {
            if (doll == "Hello Kitty" || doll == "Barbie doll")
            {
                sumka++;
            }
        }
        Console.WriteLine($"Количество кукол в \"сумке\": {sumka}");

    }

    static string alcoholicDrinks(string input)
    { 
           switch (input.ToLower())
        {
            case "Jabroni":
                return "Patron Tequila";
            case "School counselor":
                return "Anything with Alcohol";
            case "Programmer":
                return "Hipster Craft Beer";
            case "Bike Gang Member":
                return "Moonshine";
            case "Politician":
                return "Your tax dollars";
            case "Rapper":
                return "Cristal";
            default:
                return "Beer";
        }
    }
}
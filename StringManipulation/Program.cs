namespace StringManipulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option = 0;
            string? optionStr;
            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                optionStr = Console.ReadLine();
                bool success = int.TryParse(optionStr, out option);
                if (!success)
                {
                    Console.WriteLine("Invalid option");
                    continue;
                }
                switch ((MenuOption)option)
                {
                    case MenuOption.CalculateTicketPrice:
                        CalculateTicketPrice();
                        break;
                    case MenuOption.CalculateGroupTicketPrice:
                        CalculateGroupTicketPrice();
                        break;
                    case MenuOption.RepeatText:
                        RepeatTextTenTimes();
                        break;
                    case MenuOption.ExtractThirdWord:
                        ExtractThirdWord();
                        break;
                    case MenuOption.Exit:
                        isRunning = false;
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }

            void ShowMenu()
            {
                Console.WriteLine("Choose an option:");

                string[] menuOptions = { "Calculate ticket price", "Calculate group ticket price", "Repeat this text 10 times", "Extract the third word" };
                for (int i = 0; i < menuOptions.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {menuOptions[i]}");
                }

                Console.WriteLine("0. Exit");
            }

            int CalculateTicketPrice()
            {
                bool completed = false;
                int price = 0;

                while (!completed)
                {
                    Console.Write("Enter age: ");
                    int age;
                    bool success = int.TryParse(Console.ReadLine(), out age);

                    if (success && age >= 0)
                    {
                        price = GetTicketPrice(age);
                        completed = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid age!");
                    }
                }
                return price;
            }

            void CalculateGroupTicketPrice()
            {
                Console.Write("Enter the amount of people: ");
                int amount;
                bool success = int.TryParse(Console.ReadLine(), out amount);
                if (success && amount > 0)
                {
                    int totalPrice = 0;

                    for (int i = 0; i < amount; i++)
                    {

                        totalPrice += CalculateTicketPrice();
                    }

                    Console.WriteLine($"Amount of people: {amount}, Price: {totalPrice}");
                }
                else
                {
                    Console.WriteLine("Invalid amount of people!");
                }
            }

            void RepeatTextTenTimes()
            {
                Console.Write("Enter text: ");
                string? text = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (i == 9)
                        {
                            Console.WriteLine($"{i + 1}. Your text: {text}");
                        }
                        else
                        {
                            Console.Write($"{i + 1}. Your text: {text}, ");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid text!");
                }
            }

            void ExtractThirdWord()
            {
                Console.Write("Enter a sentence, at least 3 words: ");
                string? text = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length > 2)
                    {
                        Console.WriteLine($"Third word: {words[2]}");
                    }
                    else
                    {
                        Console.WriteLine("Please enter at least 3 words!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid text!");
                }
            }

            int GetTicketPrice(int age)
            {
                if (age < 5)
                {
                    Console.WriteLine("Category: Child, Price: 0");
                    return 0;
                }
                else if (age < 20)
                {
                    Console.WriteLine("Category: Youth, Price: 80");
                    return 80;
                }
                else if (age < 65)
                {
                    Console.WriteLine("Category: Standard, Price: 120");
                    return 120;
                }
                else if (age <= 100)
                {
                    Console.WriteLine("Category: Pensioner, Price: 90");
                    return 90;
                }
                else
                {
                    Console.WriteLine("Category: Pensioner, Price: 0");
                    return 0;
                }
            }
        }
    }
}

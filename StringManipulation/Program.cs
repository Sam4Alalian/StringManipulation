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
                        
                        break;
                    case MenuOption.RepeatText:

                        break;
                    case MenuOption.ExtractThirdWord:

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

            void CalculateTicketPrice()
            {
                Console.Write("Enter age: ");
                int age;
                bool success = int.TryParse(Console.ReadLine(), out age);
                if (success && age >= 0)
                {
                    if (age < 20)
                    {
                        Console.WriteLine("Category: Youth, Price: 80");
                    }
                    else if (age >= 20 && age < 65)
                    {
                        Console.WriteLine("Category: Standard, Price: 120");
                    }
                    else
                    {
                        Console.WriteLine("Category: Pensioner, Price: 90");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid age!");
                }
            }

            void CalculateGroupTicketPrice()
            {

            }

            void RepeatTextTenTimes()
            {

            }

            void ExtractThirdWord()
            {

            }
        }
    }
}

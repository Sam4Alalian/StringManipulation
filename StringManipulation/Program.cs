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

                }
                switch (option)
                {
                    case 1:
                        
                        break;
                    case 2:
                        
                        break;
                    case 3:

                        break;
                    case 4:

                        break;
                    case 0:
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

                string[] menuOptions = { "Calculate ticket price", "Calculate group ticket price", "Repeat this text 10 times", "Extract the third word", "Exit" };
                for (int i = 0; i < menuOptions.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {menuOptions[i]}");
                }
            }
        }
    }
}

using System.ComponentModel.Design;

namespace topic_7_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random genorator = new Random();
            List<int> numbers = new List<int>();
            for (int i = 0; i < 25; i++)
                
            {
                numbers.Add(genorator.Next(10, 20));

            }

        





            string choice = "";

            while (choice != "q")
            {
                Console.WriteLine("Here are the numbers in the list:");
                foreach (int number in numbers)
                {
                    Console.Write(number + ", ");

                }
              Console.WriteLine();
                Console.WriteLine("Welcome to my generic menu.  Please select an option:");
                Console.WriteLine();
                Console.WriteLine("1 - sort the list 1");
                Console.WriteLine("2 - new list of random numbers 2");
                Console.WriteLine("...");
                Console.WriteLine("x - Menu Option x");
                Console.WriteLine("Q - Quit");
                Console.WriteLine();
                choice = Console.ReadLine().ToLower().Trim();
                Console.WriteLine();

                if (choice == "1")
                {
                    numbers.Sort();
                    Console.WriteLine("You chose option 1, Sort");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    numbers.Sort();
                    Console.WriteLine("the list has been sorted.");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    numbers.Clear();
                    


                }
                else if (choice == "2")
                {
                    // Do option 2
                    Console.WriteLine("You chose option 2, new list");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    numbers.Clear();
                    for (int i = 0; i < 25; i++)
                    {
                        numbers.Add(genorator.Next(10, 20));
                    }
                    Console.WriteLine();
                    Console.WriteLine("A new list has been generated.");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }
                // Add an else if for each valid choice...
                else
                {

                    Console.WriteLine("Invalid choice, press ENTER to continue.");
                    Console.ReadLine();
                }

                 else if (choice == "3")
                {
                    Console.WriteLine("You chose to quit.  Goodbye!");
                        }

        }
    }

}
}


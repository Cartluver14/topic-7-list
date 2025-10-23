using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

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
                int number;
                int removednumbers = 0;
                Console.WriteLine("Here are the numbers in the list:");
                foreach (int number1 in numbers)
                {
                    Console.Write(number1 + ", ");

                }
              Console.WriteLine();
                Console.WriteLine("Welcome to my generic menu.  Please select an option:");
              
                Console.WriteLine("1 - sort the list 1");
                Console.WriteLine("2 - new list of random numbers 2");
                Console.WriteLine("3- remove a number (by value");
                Console.WriteLine("4 - add value to the list");
                Console.WriteLine("5 - Count the number of occurrences of a specified number");
                Console.WriteLine("6 – Print the largest value");
                Console.WriteLine("7 – Print the smallest value");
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
                   Console.Clear();
                    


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
               



                 else if (choice == "3")
                {
                    Console.WriteLine("You chose option 3, remove a number by value");
                   
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.WriteLine("Please enter a number to remove:");
                    while (!int.TryParse(Console.ReadLine(), out number))
                    {
                        Console.WriteLine("try again");
                    }
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == number)
                        {
                            numbers.RemoveAt(i);
                            i--;
                            removednumbers++;
                        }
                    }
                    if (removednumbers > 0)
                    {
                        Console.WriteLine($"The number {number} was removed {removednumbers} times.");
                    }
                    else
                    {
                        Console.WriteLine($"The number {number} was not found in the list.");
                    }
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (choice == "4")
                {
                    Console.WriteLine("You chose option 4, add a value to the list");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.WriteLine("Please enter a number to add:");
                    while (!int.TryParse(Console.ReadLine(), out number))
                    {
                        Console.WriteLine("try again");
                    }
                    numbers.Add(number);
                    Console.WriteLine($"The number {number} was added to the list.");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (choice == "5")
                {
                    Console.WriteLine("You chose option 5, count occurrences of a specified number");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.WriteLine("Please enter a number to count:");
                    while (!int.TryParse(Console.ReadLine(), out number))
                    {
                        Console.WriteLine("try again");
                    }
                    int count = 0;
                    foreach (int num in numbers)
                    {
                        if (num == number)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"The number {number} occurs {count} times in the list.");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (choice == "6")
                {
                    Console.WriteLine("You chose option 6, print the largest value");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    if (numbers.Count > 0)
                    {
                        int max = numbers[0];
                        foreach (int num in numbers)
                        {
                            if (num > max)
                            {
                                max = num;
                            }
                        }
                        Console.WriteLine($"The largest value in the list is {max}.");
                    }
                    else
                    {
                        Console.WriteLine("The list is empty.");
                    }
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (choice == "7")
                {
                    Console.WriteLine("You chose option 7, print the smallest value");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    if (numbers.Count > 0)
                    {
                        int min = numbers[0];
                        foreach (int num in numbers)
                        {
                            if (num < min)
                                {
                                min = num;
                            }






                        }

                        Console.WriteLine($"The smallest value in the list is {min}.");
                        Console.ReadLine();
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine("The list is empty.");
                        Console.WriteLine("Hit ENTER to continue.");
                        Console.ReadLine();
                        Console.Clear();
                    }


                }
                else if (choice == "q")
                {
                    Console.WriteLine("Quitting the program. Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    Console.Clear();
                }


            }
        }
    }
}


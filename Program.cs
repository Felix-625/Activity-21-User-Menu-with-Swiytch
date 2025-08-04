using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            //Ask user to choose
            Console.WriteLine("Choose: [1] Greet, [2] Show Date, [3] Exit");
            choice = int.Parse(Console.ReadLine());

            switch (choice) { 

                case 1: // If the user chooses 1
                    Console.WriteLine("Hello, User!");
                    break; // break to exit the switch statement

                case 2: // If the user chooses 2
                    Console.WriteLine($"Today's date is: {DateTime.Now.ToShortDateString()}");
                    break; // break to exit the switch statement

                case 3: // If the user chooses 3
                    Console.WriteLine("Exiting the program.");
                    return;

                default: // If the user enters an invalid choice
                    Console.WriteLine("Invalid choice.");
                    break; // break to exit the switch statement

            }
        }
    }
}

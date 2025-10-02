using System;
using System.Windows.Forms;   // for MessageBox

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Start the program by creating an object of Program
            Program app = new Program();
        }

        public Program()
        {
            Console.WriteLine("Hello! Program started successfully.");

            // Show a popup window (Task 2 + Task 3)
            MessageBox.Show("Hello from Lab2!", "My First MessageBox",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Task 4 – BMI Program
            while (true) // keep looping until user types exit
            {
                // Ask for weight
                Console.WriteLine("Enter your weight in kilograms (or type exit to quit):");
                string weightInput = Console.ReadLine();

                // Allow user to exit
                if (weightInput.ToLower() == "exit")
                    break;

                // Convert weight input to float
                float weight = Single.Parse(weightInput);

                // Ask for height
                Console.WriteLine("Enter your height in metres:");
                string heightInput = Console.ReadLine();
                float height = Single.Parse(heightInput);

                // Calculate BMI
                float bmi = weight / (height * height);
                Console.WriteLine("Your BMI is: " + bmi.ToString("F1"));

                // Categorise BMI
                if (bmi < 18.5)
                    Console.WriteLine("You are underweight.");
                else if (bmi < 25)
                    Console.WriteLine("You are in the normal range.");
                else if (bmi < 30)
                    Console.WriteLine("You are overweight.");
                else
                    Console.WriteLine("You are obese.");

                Console.WriteLine(); // blank line before loop repeats
            }

            Console.WriteLine("Program finished. Goodbye!");
        }
    }
}

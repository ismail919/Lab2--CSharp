using System;
using System.Windows.Forms;   // for MessageBox

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Entry point
            Program app = new Program();
        }

        public Program()
        {
            Console.WriteLine("Hello! Program started successfully.");

            // Task 2 + 3: MessageBox
            MessageBox.Show("Hello from Lab2!", "My First MessageBox",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Task 4: BMI Program
            while (true) // repeat until exit
            {
                Console.WriteLine("Enter your weight in kilograms (or type 'exit' to quit):");
                string weightInput = Console.ReadLine();

                if (weightInput.ToLower() == "exit")
                    break; // exit loop if user types exit

                float weight = Single.Parse(weightInput);

                Console.WriteLine("Enter your height in metres:");
                string heightInput = Console.ReadLine();
                float height = Single.Parse(heightInput);

                // Calculate BMI
                float bmi = weight / (height * height);
                Console.WriteLine("Your BMI is: " + bmi.ToString("F1"));

                // Categorise
                if (bmi < 18.5)
                    Console.WriteLine("You are underweight.");
                else if (bmi < 25)
                    Console.WriteLine("You are in the normal range.");
                else if (bmi < 30)
                    Console.WriteLine("You are overweight.");
                else
                    Console.WriteLine("You are obese.");

                Console.WriteLine(); // spacing
            }

            Console.WriteLine("Program finished. Goodbye!");
        }
    }
}


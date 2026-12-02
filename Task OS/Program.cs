using System;
using System.IO;
using System.Threading;

namespace SimpleStudentThreads
{
    internal class Program
    {
        static string studentName = "";
        static int studentAge;
        static double[] grades = new double[5];
        static double totalMarks;
        static double percentage;

        static ManualResetEventSlim finishedInput = new ManualResetEventSlim(false);

        static void Main()
        {
            Thread t1 = new Thread(InputAndCalculate);
            Thread t2 = new Thread(SaveToFile);

            t1.Start();
            t2.Start();

            t1.Join();
            t2.Join();

            Console.WriteLine("\nDone! Press any key to exit.");
            Console.ReadKey();
        }

        // Thread 1
        static void InputAndCalculate()
        {
            Console.Write("Enter Student Name: ");
            studentName = Console.ReadLine() ?? "";

            Console.Write("Enter Student Age: ");
            studentAge = int.Parse(Console.ReadLine() ?? "0");

            totalMarks = 0;
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter grade for Subject {i + 1}: ");
                grades[i] = double.Parse(Console.ReadLine() ?? "0");
                totalMarks += grades[i];
            }

            percentage = (totalMarks / 500.0) * 100.0;
            Console.WriteLine($"\nCalculated Percentage: {percentage:F2}%");

           
            finishedInput.Set();
        }

        // Thread 2
        static void SaveToFile()
        {
           
            finishedInput.Wait();

            using (StreamWriter writer = new StreamWriter("Students.txt", append: true))
            {
                writer.WriteLine($"Name: {studentName}");
                writer.WriteLine($"Age: {studentAge}");
                writer.WriteLine("Grades: " + string.Join(", ", grades));
                writer.WriteLine($"Total Marks: {totalMarks} / 500");
                writer.WriteLine($"Percentage: {percentage:F2}%");
                writer.WriteLine("----------------------------------");
            }

            string fullPath = Path.GetFullPath("Students.txt");
            Console.WriteLine($"Data saved successfully to: {fullPath}");
        }
    }
}
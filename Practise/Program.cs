using System;

namespace Practise_Program
{
    class Program
    {
        static void Main(string[] args)
        {
            // Student information program
            string student_name = "Md. Arifin Hasan Ratul";
            int age = 16;
            int total_Subject = 12;
            decimal total_GPA = 4.78M;
            bool passed_or_not = true;

            // Printing information
            Console.Write("Student name is ");
            Console.Write(student_name);

            Console.WriteLine();

            Console.Write("His age is ");
            Console.Write(age);

            Console.WriteLine();

            Console.Write("His total subject is ");
            Console.Write(total_Subject);

            Console.WriteLine();

            Console.Write("His GPA is ");
            Console.Write(total_GPA);

            Console.WriteLine();

            Console.Write("He is passed?");
            Console.WriteLine(passed_or_not);

            Console.WriteLine();

            Console.ReadLine();
        }
    }
}
using System;


namespace Day_03
{
    public class TypeChecking
    {
        public static void Check()
        {
            int x = 200;
            int y = x;

            y = 500;
            Console.WriteLine(x);
            Console.WriteLine(y);

        }

        public static void DisplayAmount()
        {
            int person1 = 100;
            int person2 = person1;
            person2 = 250;

            Console.WriteLine("person1 amount is:" + person1);
            Console.WriteLine("person2 amount is:" + person2);

            Console.WriteLine("====================================");

            double price = 250.75;
            double discountPrice = 150.50;

            Console.WriteLine(price);
            Console.WriteLine(discountPrice);
            Console.WriteLine("====================================");

            int first = 10;
            int second = first;
            int third = second;
            third = 200;
            Console.WriteLine("first :" + first);
            Console.WriteLine("second :" + second);
            Console.WriteLine("third :" + third);
            Console.WriteLine("====================================");


            int marks = 58;
            int updatemarks = 88;
            Console.WriteLine(marks);
            Console.WriteLine(updatemarks);

            Console.WriteLine("====================================");


            double employeeSalary = 30000.50;
            int managerSalary = (int)employeeSalary;
            managerSalary = 80000;
            Console.WriteLine(employeeSalary);
            Console.WriteLine(managerSalary);


            Console.WriteLine("====================================");

            string name = "soumya";

            string name1 = name;

            name1 = "ramya";
            Console.WriteLine(name);
            Console.WriteLine(name1);

        }
    }

    public class Student 
    {
        public string studentname = "ravi";
        
    }
}

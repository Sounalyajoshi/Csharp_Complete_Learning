using System;
using System.Security.Cryptography;


namespace Day_03
{
  public class Program
    {
        public static void Main(string[] args)
        {
            TypeChecking.Check();

            TypeChecking.DisplayAmount();
            Student s1 = new Student();
            Student s2 = new Student();
            s2.studentname = s1.studentname;
            Console.WriteLine(s2.studentname);






        }
    }
}


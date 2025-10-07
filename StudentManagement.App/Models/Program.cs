using System;

namespace StudentManagement.App.Models
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Application();
        }

        static void Application()
        {
            Tools _tool = new();

            _tool.FakeData();

            Menu();

            Selection:
            string selection = _tool.GetSelection().ToUpper();

            switch (selection)
            {
                case "L":
                    _tool.ListStudent();
                    break;
                case "A":

                case "R":

                case "U":

                case "M":

                case "Q":

                default:
                    Console.WriteLine("\nInvalid choice is made.");
                    goto Selection;
            }

        }


        static void Menu()
        {
            Console.WriteLine("Student Management Application");
            Console.WriteLine("1- List Students (L)");
            Console.WriteLine("2- Add Student (A)");
            Console.WriteLine("3- Remove Student (R)");
            Console.WriteLine("4- Update Student (U)");
            Console.WriteLine("5- Menu (M)");
            Console.WriteLine("6- Quit (Q)");
        }

        
        


    }
}

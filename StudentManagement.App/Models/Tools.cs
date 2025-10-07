using System;
namespace StudentManagement.App.Models
{
	public class Tools
    {
        List<Students> _students = new();


        //METHODS
        public void ListStudent() {

            Console.WriteLine();

            Console.WriteLine("No".PadRight(7) + "Name".PadRight(9) + "LastName".PadRight(13) + "Class" );

            foreach (var item in _students)
            {
                Console.WriteLine($"{item.No}".PadRight(7) + $"{item.Name}".PadRight(9) + $"{item.LastName}".PadRight(13) + $"{item.Class}");
            }
        }

        public void AddStudent() { }

        public void RemoveStudent() { }

        public void UpdateStudent() { }

        public string GetSelection()
        {
            string selection;
            do
            {
                Console.Write("\nMake a choice from menu: ");

                selection = Console.ReadLine();

            } while (selection == null);

            return selection;
        }
    
        //Fake data publishing
        public void FakeData()
        {

            Students student1 = new Students();

            student1.No = 120;
            student1.Name = "John";
            student1.LastName = "Gilbert";
            student1.Class = 'A';

            Students student2 = new Students();
            student2.No = 124;
            student2.Name = "Mike";
            student2.LastName = "Ross";
            student2.Class = 'C';

            Students student3 = new Students();
            student3.No = 122;
            student3.Name = "Emma";
            student3.LastName = "Rider";
            student3.Class = 'B';

            _students.Add(student1);

            _students.Add(student2);

            _students.Add(student3);

        }


    }


}


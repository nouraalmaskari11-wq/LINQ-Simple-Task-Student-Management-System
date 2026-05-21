using System.Security.Cryptography.X509Certificates;

namespace LINQ_Simple_Task___Student_Management_System
{
    //step1. creating studnt class
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Department { get; set; }
        public double Grade { get; set; }
    }


    internal class Program
    {
       

        static void Main(string[] args)
        {   
            // step2. adding sample data
            List<Student> students = new List<Student>
{
new Student { Id = 1, Name = "Ali", Age = 20, Department = "CS", Grade = 90 },
new Student { Id = 2, Name = "Sara", Age = 22, Department = "IT", Grade = 75 },
new Student { Id = 3, Name = "Mona", Age = 21, Department = "CS", Grade = 88 },
new Student { Id = 4, Name = "Omar", Age = 23, Department = "IS", Grade = 60 },
new Student { Id = 5, Name = "Lina", Age = 20, Department = "IT", Grade = 95 },
new Student { Id = 6, Name = "Ahmed", Age = 24, Department = "CS", Grade = 70 }
};
            Console.WriteLine("===== student managment system =====\n");


            //1. get all student with grades greater than 80 using where linq
            Console.WriteLine("===== student with grades greater than 80 =====");
           
            var gradeHighThanEghteen = students.Where(s => s.Grade > 80).ToList();

            foreach (var student in gradeHighThanEghteen)
            {
                Console.WriteLine($"{student.Name}");
            }
            Console.WriteLine();
            //2. print only student names using select
            Console.WriteLine("==== All student names ====");
              
            var studentsNames = students.Select(s => s.Name);

            foreach (var name in studentsNames)
            {
                Console.WriteLine($" {name}");
            }
            Console.WriteLine();

            //3. get first student in CS department using firstOrDefault
            Console.WriteLine("==== first student in CS department ====");
           
            var firstCSstudent = students.FirstOrDefault(s=>s.Department == "CS");
            Console.WriteLine($"{firstCSstudent.Name} (ID: {firstCSstudent.Id} , Grade: {firstCSstudent.Grade})");
            Console.WriteLine();

            //4. STUDENT sorted by grade 

            Console.WriteLine("==== student sorted by grade ====");
           

            var sortStudents = students.OrderByDescending(s => s.Grade);
            foreach ( var student in sortStudents)
            {
                Console.WriteLine($"{student.Name} - Grade:{student.Grade}");
            }
            Console.WriteLine();

            //5. calculate average
            Console.WriteLine("==== average  grade ====");
            var aveGrade = students.Average(s => s.Grade);
            Console.WriteLine(aveGrade);
            Console.WriteLine();

            //6. count student in IT department 
            Console.WriteLine("==== number of student in IT department ====");
         
            var countITstudent = students.Count(s => s.Department == "IT");
            Console.WriteLine($"{countITstudent} students");
            Console.WriteLine();

            //bonus. get highest grade student
            Console.WriteLine("==== student whith highest grade is :");
       
            var highest = students.Max(s => s.Grade);
            var topStud = students.First(s => s.Grade == highest);
            Console.WriteLine($"{topStud.Name} - Grade : {topStud.Grade}");





        }
    }
}

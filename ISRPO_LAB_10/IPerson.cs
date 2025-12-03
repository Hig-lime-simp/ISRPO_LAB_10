using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Threading.Tasks;

namespace ISRPO_LAB_10
{
    public interface IPerson
    {
        string GetDescription();
    }
   public class Student : IPerson 
    {
        public string name { get; set; }
        public int Age { get; set; }
        public string Major { get; set; }

        public Student(string Name,int age,string maj)
        {
            name = Name;
            Age = age;
            Major = maj;
        }

        public string GetDescription()
        {
            return $"Студент {name}, {Age}, {Major}";
        }

    }
    public class Teacher : IPerson
    {
        public string name { get; set; }
        public string Departament { get; set; }

        public int Experience { get; set; }

        public Teacher(string Name, string dep, int exp )
        {
            name = Name;
            Departament = dep;
            Experience = exp;
        }
        public string GetDescription()
        {
            return $"Учитель {name}, {Departament}, {Experience}";
        }

    }
    public class University
    {
        private List<IPerson> list = new List<IPerson>();


        public void AddPers(IPerson person)
        {
            list.Add(person);
        }

        public static async Task<List<Student>> LoadStudentAsync()
        {
            
            Console.WriteLine("Загрузка...");
            await Task.Delay(2000);

            var student = new List<Student>
            {
                new Student("Никита",19,"Информатика"),
                new Student("Андрей",16,"Математика"),
                new Student("Ваня",21,"Физика"),
            };
            return student;
        }

        public void Linq_Stubents()
        {
            var studentOver20 = list.OfType<Student>().Where(s => s.Age > 20).ToList();
            Console.WriteLine("Студенты старше 20");
            foreach (var item in studentOver20)
            {
                Console.WriteLine($"{item.GetDescription()}");
            }
            Console.WriteLine();
        }

        public void Linq_Teachers(string? departament)
        {
            Console.WriteLine();
            Console.WriteLine($"Учителя с кафедры {departament}");
            var teachers = list.OfType<Teacher>().Where(t => t.Departament.Equals(departament, StringComparison.OrdinalIgnoreCase)).ToList(); //Метод StringComparison.OrdinalIgnoreCase обычное сравнение без учета регистра!
            
            foreach (var teacher in teachers)
            {
                Console.WriteLine(teacher.GetDescription());
            }
            Console.WriteLine();
        }

        public void SortOnName()
        {
            var people = list.OrderBy(p => //OrderBy метод Link сортировки по ключу
            {
                if (p is Student student) return student.name;
                if (p is Teacher teacher) return teacher.name;
                return "";
            }).ToList();

            foreach (var person in people)
            {
                Console.WriteLine(person.GetDescription());
            }
        }
    }
}

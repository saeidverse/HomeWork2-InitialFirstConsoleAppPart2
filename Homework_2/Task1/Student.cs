using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Student
    {
        //تعریف فیلد خصوصی
        private string? name;
        private int age;

        //تعریف پراپرتی برای دسترسی به مقدار فیلد خصوصی
        public string? Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }

        }


        //مقدار دهی فیلد خصوصی توسط سازنده 
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public void introduce()
        {
            Console.WriteLine($"Hello , my name is [{name}], and i am [{age}] years old");
        }
    }
}

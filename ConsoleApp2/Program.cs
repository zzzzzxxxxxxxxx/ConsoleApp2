using System;
using System.Collections.Generic;

namespace Lab6_Variant6
{
    // Базовый класс
    class YoungPerson
    {
        protected string name;
        protected int age;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public YoungPerson()
        {
            name = "Неизвестно";
            age = 0;
        }

        public YoungPerson(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Молодой человек: имя - {name}, возраст - {age}");
        }
    }

    // Производный класс Студент
    class Student : YoungPerson
    {
        protected string college;
        protected int course;

        public string College
        {
            get { return college; }
            set { college = value; }
        }

        public int Course
        {
            get { return course; }
            set { course = value; }
        }

        public Student() : base()
        {
            college = "Неизвестно";
            course = 1;
        }

        public Student(string name, int age, string college, int course) : base(name, age)
        {
            this.college = college;
            this.course = course;
        }

        public override void Show()
        {
            Console.WriteLine($"Студент: имя - {name}, возраст - {age}, колледж - {college}, курс - {course}");
        }
    }

    // Производный класс Рабочий
    class Worker : YoungPerson
    {
        protected string workPlace;

        public string WorkPlace
        {
            get { return workPlace; }
            set { workPlace = value; }
        }

        public Worker() : base()
        {
            workPlace = "Неизвестно";
        }

        public Worker(string name, int age, string workPlace) : base(name, age)
        {
            this.workPlace = workPlace;
        }

        public override void Show()
        {
            Console.WriteLine($"Рабочий: имя - {name}, возраст - {age}, место работы - {workPlace}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Создание объектов
            YoungPerson person1 = new YoungPerson("Алексей", 25);
            YoungPerson person2 = new YoungPerson("Елена", 30);

            Student student1 = new Student("Дмитрий", 19, "МГУ", 2);
            Student student2 = new Student("Анна", 18, "Колледж искусств", 1);

            Worker worker1 = new Worker("Иван", 35, "Завод");
            Worker worker2 = new Worker("Мария", 28, "Школа");

            // Сохранение в коллекцию
            List<YoungPerson> people = new List<YoungPerson>();

            people.Add(person1);
            people.Add(person2);
            people.Add(student1);
            people.Add(student2);
            people.Add(worker1);
            people.Add(worker2);

            // Вызов методов в цикле
            Console.WriteLine("Информация о всех людях:");
            Console.WriteLine("------------------------");

            foreach (YoungPerson p in people)
            {
                p.Show();
            }

            Console.WriteLine("------------------------");
            Console.WriteLine("Программа завершена.");
            Console.ReadKey();
        }
    }
}
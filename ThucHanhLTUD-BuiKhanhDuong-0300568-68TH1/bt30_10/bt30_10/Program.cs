using System;

namespace baitap3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // B2: Su dung class Person

            // Tao cac mang thong tin
            string[] name = { "Nam", "Tan", "Tien", "Linh", "Hoang" };

            int[] height = { 176, 154, 181, 167, 170 };

            int[] weight = { 85, 60, 75, 60, 70 };

            bool[] gender = { true, true, true, false, true };

            // Tao doi tuong Person
            Person person1 = new Person("Tien", 175, 65, true);

            Console.WriteLine("Thong tin Person:");

            Console.WriteLine(
                person1.name + "\t" +
                person1.height + "\t" +
                person1.weight + "\t" +
                person1.ismale
            );

            Console.WriteLine();

            // Tao mang 5 doi tuong Person
            Person[] people = new Person[5];

            people[0] = new Person("Nam", 176, 85, true);
            people[1] = new Person("Tan", 154, 60, true);
            people[2] = new Person("Tien", 181, 75, true);
            people[3] = new Person("Linh", 167, 60, false);
            people[4] = new Person("Hoang", 170, 70, true);

            Console.WriteLine("Ho Ten\tChieu Cao\tCan Nang\tGioi Tinh");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(
                    people[i].name + "\t" +
                    people[i].height + "\t\t" +
                    people[i].weight + "\t\t" +
                    people[i].ismale
                );
            }

            Console.WriteLine();

            // Vi du su dung class Character
            Character character1 = new Character();

            character1.Health = 200;

            Console.WriteLine("Health: " + character1.Health);

            Console.ReadLine();
        }
    }
}

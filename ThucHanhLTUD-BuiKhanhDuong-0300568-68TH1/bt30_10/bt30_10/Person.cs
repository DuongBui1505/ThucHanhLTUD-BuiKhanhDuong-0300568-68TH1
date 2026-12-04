using System;

namespace baitap3
{
    // B1: Class Person
    public class Person
    {
        public string name;
        public int height;
        public int weight;
        public bool ismale;

        public Person(string _name, int _height, int _weight, bool _ismale)
        {
            this.name = _name;
            this.height = _height;
            this.weight = _weight;
            this.ismale = _ismale;
        }
    }

    // Vi du game: Class Character
    public class Character
    {
        private int _health;

        public int MaxHealth { get; set; } = 100;

        public int Health
        {
            get => _health;
            set
            {
                if (value < 0)
                {
                    _health = 0;
                }
                else if (value > MaxHealth)
                {
                    _health = MaxHealth;
                    Console.WriteLine("Gia tri cua value: " + value);
                }
                else
                {
                    _health = value;
                }
            }
        }
    }
}
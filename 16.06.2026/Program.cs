namespace _16._06._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 4 Figure
            Figure[] figures =
            {
                new Rectangle(5, 4),
                new Circle(3),
                new RightTriangle(6, 8),                
            };

            foreach (Figure figure in figures)
            {
                Console.WriteLine(
                    $"{figure.GetType().Name} -> S: {figure.Area():F2}");
            }
            #endregion
            #region Task 5 Person Age
            int[] ages = { 25, -5, 130, 50, 0, 120 };

            foreach (int age in ages)
            {
                try
                {
                    Person person = new Person(age);
                    Console.WriteLine(person);
                }
                catch (InvalidAgeException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message} (введено {age})");
                }
            }

            #endregion

        }
        #region Task 4 Figure
        abstract class Figure
        {
            public abstract double Area();
        }
        class Rectangle : Figure
        {
            public double SideA { get; set; }
            public double SideB { get; set; }
            public Rectangle(double sideA, double sideB)
            {
                SideA = sideA;
                SideB = sideB;
            }
            public override double Area()
            {
                return SideA * SideB;
            }
        }
        class Circle : Figure
        {
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public override double Area()
            {
                return Math.PI * Radius * Radius;
            }
        }
        class RightTriangle : Figure
        {
            public double A { get; set; }
            public double B { get; set; }

            public RightTriangle(double a, double b)
            {
                A = a;
                B = b;
            }

            public override double Area()
            {
                return (A * B) / 2;
            }
        }
        #endregion


        #region Task 5 Person Age
        class InvalidAgeException : ArgumentException
        {
            public InvalidAgeException(string message) : base(message)
            {
            }
        }
        class Person
        {
            private int age;

            public int Age
            {
                get { return age; }
                set
                {
                    if (value < 0 || value > 120)
                    {
                        throw new InvalidAgeException("Age must be in range 0 - 120 years.");
                    }

                    age = value;
                }
            }
            public Person(int age)
            {
                Age = age; 
            }

            public override string ToString()
            {
                return $"Age = {Age}";
            }
        }

        #endregion
    }
}

using System;

namespace Homework
{
    internal class Human
    {
        protected string _name;
        protected int _age;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Age
        {
            get { return _age; }
            set { _age = value; }
        }

        public Human(string name, int age)
        {
            _name = name;
            _age = age;
        }

        public virtual void Print()
        {
            Console.WriteLine($"Human: {_name}, Age: {_age}");
        }
    }

    internal class Builder : Human
    {
        private int _experience;

        public int Experience
        {
            get { return _experience; }
            set { _experience = value; }
        }

        public Builder(string name, int age, int experience) : base(name, age)
        {
            _experience = experience;
        }

        public void BuildHouse()
        {
            Console.WriteLine($"{_name} is building a house");
        }

        public override void Print()
        {
            Console.WriteLine($"Builder: {_name}, Age: {_age}, Experience: {_experience} years");
        }
    }

    internal class Sailor : Human
    {
        private string _shipName;

        public string ShipName
        {
            get { return _shipName; }
            set { _shipName = value; }
        }

        public Sailor(string name, int age, string shipName) : base(name, age)
        {
            _shipName = shipName;
        }

        public void Sail()
        {
            Console.WriteLine($"{_name} is sailing on {_shipName}");
        }

        public override void Print()
        {
            Console.WriteLine($"Sailor: {_name}, Age: {_age}, Ship: {_shipName}");
        }
    }

    internal class Pilot : Human
    {
        private string _aircraftType;

        public string AircraftType
        {
            get { return _aircraftType; }
            set { _aircraftType = value; }
        }

        public Pilot(string name, int age, string aircraftType) : base(name, age)
        {
            _aircraftType = aircraftType;
        }

        public void Fly()
        {
            Console.WriteLine($"{_name} is flying {_aircraftType}");
        }

        public override void Print()
        {
            Console.WriteLine($"Pilot: {_name}, Age: {_age}, Aircraft: {_aircraftType}");
        }
    }

    internal class Passport
    {
        protected string _country;
        protected string _number;
        protected string _ownerName;

        public string Country
        {
            get { return _country; }
            set { _country = value; }
        }

        public string Number
        {
            get { return _number; }
            set { _number = value; }
        }

        public string OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; }
        }

        public Passport(string country, string number, string ownerName)
        {
            _country = country;
            _number = number;
            _ownerName = ownerName;
        }

        public virtual void PrintData()
        {
            Console.WriteLine($"Passport: {_country}, No: {_number}, Owner: {_ownerName}");
        }
    }

    internal class ForeignPassport : Passport
    {
        private string _foreignNumber;
        private string[] _visas;

        public string ForeignNumber
        {
            get { return _foreignNumber; }
            set { _foreignNumber = value; }
        }

        public string[] Visas
        {
            get { return _visas; }
            set { _visas = value; }
        }

        public ForeignPassport(string country, string number, string ownerName, string foreignNumber, string[] visas)
            : base(country, number, ownerName)
        {
            _foreignNumber = foreignNumber;
            _visas = visas;
        }

        public void AddVisa(string visa)
        {
            int oldLen = 0;
            if (_visas != null)
            {
                oldLen = _visas.Length;
            }

            string[] newArr = new string[oldLen + 1];
            for (int i = 0; i < oldLen; i++)
            {
                newArr[i] = _visas[i];
            }
            newArr[oldLen] = visa;
            _visas = newArr;
        }

        public override void PrintData()
        {
            Console.WriteLine($"Foreign Passport: {_country}, Domestic No: {_number}, Foreign No: {_foreignNumber}, Owner: {_ownerName}");
            Console.Write("Visas: ");
            if (_visas != null && _visas.Length > 0)
            {
                for (int i = 0; i < _visas.Length; i++)
                {
                    Console.Write(_visas[i]);
                    if (i < _visas.Length - 1)
                    {
                        Console.Write(", ");
                    }
                }
            }
            else
            {
                Console.Write("None");
            }
            Console.WriteLine();
        }
    }

    internal class Animal
    {
        protected string _name;
        protected string _info;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Info
        {
            get { return _info; }
            set { _info = value; }
        }

        public Animal(string name, string info)
        {
            _name = name;
            _info = info;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Animal: {_name}, {_info}");
        }
    }

    internal class Tiger : Animal
    {
        private int _stripeCount;

        public Tiger(string name, string info, int stripeCount) : base(name, info)
        {
            _stripeCount = stripeCount;
        }

        public void Hunt()
        {
            Console.WriteLine($"{_name} is hunting");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Tiger: {_name}, {_info}, Stripes: {_stripeCount}");
        }
    }

    internal class Crocodile : Animal
    {
        private double _length;

        public Crocodile(string name, string info, double length) : base(name, info)
        {
            _length = length;
        }

        public void Swim()
        {
            Console.WriteLine($"{_name} is swimming");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Crocodile: {_name}, {_info}, Length: {_length}m");
        }
    }

    internal class Kangaroo : Animal
    {
        private double _jumpHeight;

        public Kangaroo(string name, string info, double jumpHeight) : base(name, info)
        {
            _jumpHeight = jumpHeight;
        }

        public void Jump()
        {
            Console.WriteLine($"{_name} is jumping");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Kangaroo: {_name}, {_info}, Jump height: {_jumpHeight}m");
        }
    }

    internal abstract class Figure
    {
        public abstract double GetArea();
    }

    internal class Rectangle : Figure
    {
        private double _width;
        private double _height;

        public Rectangle(double width, double height)
        {
            _width = width;
            _height = height;
        }

        public override double GetArea()
        {
            return _width * _height;
        }
    }

    internal class Circle : Figure
    {
        private double _radius;

        public Circle(double radius)
        {
            _radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * _radius * _radius;
        }
    }

    internal class RightTriangle : Figure
    {
        private double _a;
        private double _b;

        public RightTriangle(double a, double b)
        {
            _a = a;
            _b = b;
        }

        public override double GetArea()
        {
            return 0.5 * _a * _b;
        }
    }

    internal class Trapezoid : Figure
    {
        private double _a;
        private double _b;
        private double _h;

        public Trapezoid(double a, double b, double h)
        {
            _a = a;
            _b = b;
            _h = h;
        }

        public override double GetArea()
        {
            return (_a + _b) / 2.0 * _h;
        }
    }

    internal class InvalidAgeException : ArgumentException
    {
        public InvalidAgeException(string message) : base(message)
        {
        }
    }

    internal class Person
    {
        private int _age;

        public string Name { get; set; }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0 || value > 120)
                {
                    throw new InvalidAgeException("Age must be between 0 and 120");
                }
                _age = value;
            }
        }
    }

    internal class MissingInvoiceDataException : Exception
    {
        public MissingInvoiceDataException(string message) : base(message)
        {
        }
    }

    internal abstract class Document
    {
        public string Title { get; set; }

        public abstract void Print();
    }

    internal class Report : Document
    {
        public string Content { get; set; }

        public override void Print()
        {
            Console.WriteLine($"Report [{Title}]: {Content}");
        }
    }

    internal class Invoice : Document
    {
        public string ClientName { get; set; }
        public double Amount { get; set; }

        public override void Print()
        {
            if (string.IsNullOrEmpty(ClientName) || Amount <= 0)
            {
                throw new MissingInvoiceDataException("Invoice missing client name or amount");
            }
            Console.WriteLine($"Invoice [{Title}] for {ClientName}: {Amount}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Builder builder = new Builder("Oleg", 30, 8);
            Sailor sailor = new Sailor("Mark", 26, "Black Pearl");
            Pilot pilot = new Pilot("Denys", 35, "Boeing 737");

            builder.Print();
            builder.BuildHouse();

            sailor.Print();
            sailor.Sail();

            pilot.Print();
            pilot.Fly();

            Console.WriteLine("==========");

            // Task 2
            ForeignPassport fp = new ForeignPassport("Ukraine", "AA112233", "Petro Ivanov", "FP998877", new string[] { "Schengen", "UK" });
            fp.AddVisa("US");
            fp.PrintData();

            Console.WriteLine("==========");

            // Task 3
            Tiger tiger = new Tiger("Sherkhan", "Wild cat", 120);
            Crocodile croc = new Crocodile("Gena", "River predator", 4.5);
            Kangaroo roo = new Kangaroo("Jack", "Australian jumper", 2.5);

            tiger.ShowInfo();
            tiger.Hunt();

            croc.ShowInfo();
            croc.Swim();

            roo.ShowInfo();
            roo.Jump();

            Console.WriteLine("==========");

            // Task 4
            Figure[] figures = new Figure[4];
            figures[0] = new Rectangle(4, 5);
            figures[1] = new Circle(3);
            figures[2] = new RightTriangle(3, 4);
            figures[3] = new Trapezoid(4, 6, 5);

            for (int i = 0; i < figures.Length; i++)
            {
                Console.WriteLine($"Figure {i + 1} area: {figures[i].GetArea()}");
            }

            Console.WriteLine("==========");

            // Task 5
            try
            {
                Person p1 = new Person { Name = "Alex", Age = 20 };
                Console.WriteLine($"{p1.Name}: {p1.Age}");

                Person p2 = new Person { Name = "ErrorPerson", Age = 150 };
                Console.WriteLine($"{p2.Name}: {p2.Age}");
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine($"InvalidAgeException: {ex.Message}");
            }

            Console.WriteLine("==========");

            // Task 6
            Document[] docs = new Document[3];
            docs[0] = new Report { Title = "Monthly Report", Content = "All good" };
            docs[1] = new Invoice { Title = "INV-01", ClientName = "Acme", Amount = 1200 };
            docs[2] = new Invoice { Title = "INV-02", ClientName = "", Amount = 0 };

            for (int i = 0; i < docs.Length; i++)
            {
                try
                {
                    docs[i].Print();
                }
                catch (MissingInvoiceDataException ex)
                {
                    Console.WriteLine($"Document error: {ex.Message}");
                }
            }
        }
    }
}
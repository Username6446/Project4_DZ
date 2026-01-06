using System.Reflection;
using System.Security.Cryptography;

namespace Project4_DZ
{

    partial class Freezer
    {
        private int height;
        private int width;
        private double temperature;

        private readonly int id;
        private string masterCode;

        public static int CountOfFreezers;
        public static double VoltageStandard;
    }

    partial class Freezer
    {
        public int Height
        {
            get { return height; }
            set { height = (value > 0) ? value : 50; }
        }

        public int Width
        {
            get { return width; }
            set { width = (value > 0) ? value : 50; }
        }

        public double Temperature
        {
            get { return temperature; }
            set
            {
                if (value <= 0) temperature = value;
                else temperature = -18.0;
            }
        }

        public bool HasScreen { get; set; }
        public char EnergyClass { get; set; }
        public string Model { get; set; }
        static Freezer()
        {
            CountOfFreezers = 0;
            VoltageStandard = 220.0;
        }
        public Freezer(string model, int h, int w, double temp, bool screen, char energy)
        {
            this.Model = model;
            this.HasScreen = screen;
            this.EnergyClass = energy;

            this.Height = h;
            this.Width = w;
            this.Temperature = temp;

            id = new Random().Next(1000, 9999);
            CountOfFreezers++;
        }

        public Freezer(string model, int h, int w)
            : this(model, h, w, -10.0, false, 'B')
        {
        }

        public Freezer()
            : this("Unknown Model", 100, 60, -5.0, false, 'C')
        {
        }
        public override string ToString()
        {
            return $"Model: {Model,-15} | Size: {Height}x{Width} | Temp: {Temperature}C | Screen: {HasScreen,-5} | Class: {EnergyClass}";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Freezer[] warehouse = new Freezer[5];

            warehouse[0] = new Freezer("Samsung", 180, 70, -20.5, true, 'A');
            warehouse[1] = new Freezer("LG Standard", 160, 60);
            warehouse[2] = new Freezer();
            warehouse[3] = new Freezer("Indesit", 150, 55, -18.0, false, 'B');

            warehouse[4] = new Freezer("Bosch", 200, 80);
            warehouse[4].Temperature = 5.0;

            Console.WriteLine($"Всього створено морозилок: {Freezer.CountOfFreezers}");
            Console.WriteLine($"Напруга мережі: {Freezer.VoltageStandard} V");
            Console.WriteLine(new string('-', 80));

            foreach (var item in warehouse)
            {
                Console.WriteLine(item.ToString());
            }
        }
    }
}

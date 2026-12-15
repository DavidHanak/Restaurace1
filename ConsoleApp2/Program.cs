namespace ProjektRestaurace1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vítejte v restauraci! Co si dáte k jídlu?");
            Console.WriteLine("1 - Svíčková");
            Console.WriteLine("2 - Řízek s bramborem");
            Console.WriteLine("3 - Smažený sýr");

            string volba = Console.ReadLine();
            Console.WriteLine("Vybral jste si možnost: " + volba);
        }
    }
}


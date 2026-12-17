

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
            string vybraneJidlo = "";

            switch (volba)
            {
                case "1":
                    vybraneJidlo = "Svíčkovou";
                    break;
                case "2":
                    vybraneJidlo = "Řízek s bramborem";
                    break;
                case "3":
                    vybraneJidlo = "Smažený sýr";
                    break;
                default:
                    vybraneJidlo = "Neznámé jídlo";
                    break;
            }

            Console.WriteLine($"Skvělá volba! Nesu vám {vybraneJidlo}. Dobrou chuť!");
        }
    }
}



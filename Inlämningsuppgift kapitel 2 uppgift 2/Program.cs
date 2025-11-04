using System;

namespace Inlämningsuppgift_kapitel_2_uppgift_2
{
     class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Hur långt hoppade Elin i längdhoppstävlingen?");
            string Elintext = Console.ReadLine();
            double Elin = double.Parse(Elintext);

            Console.WriteLine("Hur långt hoppade Alma i längdhoppstävlingen?");
            string Almatext = Console.ReadLine();
            double Alma = double.Parse(Almatext);
            double skillnad = Elin - Alma;



            Console.WriteLine("Elin hoppade " + skillnad +" meter längre än Alma.");



        }
    }
}

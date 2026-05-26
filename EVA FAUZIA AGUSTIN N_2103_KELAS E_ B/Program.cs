using System;   

namespace OOPRent
{
    public class Program
    {
        public static void Main(string[] args)
        {
            PesananKopi rs = new PesananKopi("Echa", 001, "Americano", "26-05-2026", "Takeaway");
            rs.CetakRiwayat(10, 6000, 5000);

            Console.WriteLine();

            PesananKopi rs1 = new PesananKopi("Devina", 002, "Latte", "28-12-2026", "Dinein");
            rs1.CetakRiwayat(9, 54000, 8700);

            Console.WriteLine();

            PesananKopi rs2 = new PesananKopi("Balerina capucino", 003, "Americano", "10-05-2026", "Regular");
            rs2.CetakRiwayat(54, 2000, 0);
        }
    }
}
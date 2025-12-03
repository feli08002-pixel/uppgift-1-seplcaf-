using System;

namespace uppgift_1_seplcafé
{
    class program
    {
        static void Main(string[] args)
        {
            Random slump = new Random();

            int[] draget = new int[52];

            Console.WriteLine("Hur många kort vill du dra? MAX 52 kort.");
            int antal = int.Parse(Console.ReadLine());

            int drag = 0;

            while (drag < antal && antal <= 52)
            {
                int kort = slump.Next(1, 53);

                if (draget[kort - 1] == 0)
                {
                    Console.WriteLine(kort);
                    draget[kort - 1] = 1;
                    drag++;
                }
            }
        }
    }
}
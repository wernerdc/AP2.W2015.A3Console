using System.Text;

namespace AP2.W2015.A3Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("AP2 I - Winter 2015 - Aufgabe 3 \n");
            Console.ForegroundColor = ConsoleColor.Gray;

            string id = "6258431979";
            bool isValidId = PruefeID(id);

            string result = isValidId ? "gültig" : "ungültig";
            Console.Write($"Die ID {id} ist {result} ");

            Console.WriteLine("\n\nPress [ENTER] to exit...");
            Console.ReadLine();
        }

        public static bool PruefeID(string id)
        {
            int sumGerade = 0;
            int sumUngerade = 0;

            for (int i = 0; i < id.Length - 1;  i++)
            {
                int ziffer = int.Parse(id[i].ToString());       // parse id[i] char to integer
                if (i % 2 == 0)
                {
                    int u = ziffer * 2;
                    sumUngerade += (u / 10) + (u % 10);
                }
                else
                {
                    sumGerade += ziffer;
                }
            }

            int sum = sumGerade + sumUngerade;
            int round = sum;
            if (sum % 10 != 0)
            {
                round = ((sum / 10) + 1) * 10;
            }
            int pruefZiffer = round - sum;

            return pruefZiffer == int.Parse(id[id.Length - 1].ToString());
        }
    }
}

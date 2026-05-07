namespace algoritmo_ordinamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numeri = { 1, 5, 8, 2, 3, 9, 0, 10, 4, 6 };
            int numMagg, indice = numeri.Length;

            for (int j = 0; j < numeri.Length; j++) { 
            for (int i = 0; i < (numeri.Length-1)-j; i++)
            {
                if (numeri[i] > numeri[i+1])
                {
                    numMagg = numeri[i + 1];
                    numeri[i+1] = numeri[i];
                    numeri[i] = numMagg;
                }

            }
            }

            for (int i = 0;i < numeri.Length;i++)
            {
                Console.Write($"[{numeri[i]}]");
            }
        }
    }
}

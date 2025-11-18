using System.Runtime.CompilerServices;

namespace Vettore_intersezione
{
    internal class Program
    {


        static void Main(string[] args)
        {
           int[] v1 = { 1, 2, 3, 4, 5 };
            int[] v2 = { 2, 5, 6, 5, 8 };
            int contV3 = 0;

            for(int i=0;i < v1.Length; i++)
            {
                for(int j=0; j < v2.Length; j++)
                {
                    if(v1[i] == v2[j])
                    {
                        contV3++;
                    }
                }
            }

            int [] v3 = new int[contV3];
            int indV3 = 0;

            for (int i = 0; i < v1.Length; i++)
            {
                for (int j = 0; j < v2.Length; j++)
                {
                    if (v1[i] == v2[j])
                    {
                        v3[indV3] = v2[j];
                        indV3++;    
                    }
                }
            }

            for(int i=0; i < v3.Length; i++)
            {
                Console.Write($"[{v3[i]}]");
            }



        }
    }
}

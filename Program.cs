using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication16_از_کوچک_به_بزرگ
{
    class Program
    {
        static void Main(string[] args)
        {
            //ناقص است
            int[] a = new int[10];
            int i, j;
            int temp;
            for (j = 0; j <= 9; j++)
            {
                Console.Write("Enter a number :");
                a[j] = int.Parse(Console.ReadLine());
            }
                for (i = 0; i <= 8; i++)
                {
                    if (a[i + 1] < a[i])
                    {
                        temp = a[i + 1];
                        a[i + 1] = a[i];
                        a[i] = temp;
                        //Array.Sort(a);
                    }
                }
            
             Console.ReadKey();

        }
    }
}

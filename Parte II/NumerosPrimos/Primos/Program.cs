using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Primos
{
    class Program
    {   
        public static bool isPrimo(int x)
        {
            int f = x/2 + 1;
            for (int i=2;i<f;++i)
                if (x%i == 0) return false;
            return true;
        }

        public static void meuMetodo(int vlInicial, int vlFinal)
        {
            DateTime inicio, fim;
            int k = 0;

            inicio = DateTime.Now;
            for (int i = vlInicial; i < vlFinal; ++i)
                if (isPrimo(i)) ++k;
            fim = DateTime.Now;

            Console.WriteLine("Foram encontrados " + k + " numeros primos.");
            Console.WriteLine("Tempo = " + (fim - inicio));

        }

        static void Main(string[] args)
        {   
            Thread t1= new Thread(() => meuMetodo(1,700000));
            Thread t2 = new Thread(() => meuMetodo(700001, 1000000));
            t1.Start();
            t2.Start();
            Console.ReadKey();
        }

    }
}

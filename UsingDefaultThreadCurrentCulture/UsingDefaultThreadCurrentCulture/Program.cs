using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace UsingDefaultThreadCurrentCulture
{
    class Program
    {
        static void Main(string[] args)
        {
            var data = DateTime.Now;
            var valor = 1982.81m;

            var cultura = new CultureInfo("en-US");

            Console.WriteLine("\nSem usar o DefaultThreadCurrentCulture apenas a Thread inicial é afetada pelo CultureInfo:");

            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;

            ExibirNaMesmaThread(data, valor);
            ExibirEmOutraThread(data, valor);

            Console.ReadKey();

            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;

            Console.WriteLine("\nUsando o DefaultThreadCurrentCulture todas as Threads da aplicação são afetadas:");

            Thread.CurrentThread.CurrentCulture = cultura;
            Thread.CurrentThread.CurrentUICulture = cultura;

            ExibirNaMesmaThread(data, valor);
            ExibirEmOutraThread(data, valor);

            Console.ReadKey();
        }

        private static void ExibirEmOutraThread(DateTime data, decimal valor)
        {
            Console.WriteLine(data);
            Console.WriteLine("{0:C2}", valor);
        }

        private static async void ExibirNaMesmaThread(DateTime data, decimal valor)
        {
            await Task.Delay(1000);
            Console.WriteLine(data);
            Console.WriteLine("{0:C2}", valor);
        }
    }
}

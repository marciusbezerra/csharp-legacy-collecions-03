using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;

namespace WFCServerExemplo
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceHost host = new ServiceHost(typeof(ServicoCliente), new Uri[]{});
            host.Open();
            Console.WriteLine("Serviço rodando...");
            Console.WriteLine("Tecle algo para finalizar");
            Console.ReadKey();
            host.Close();
        }
    }
}

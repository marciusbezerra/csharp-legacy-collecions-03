using System.Collections.Generic;
using System.Linq;

namespace WFCServerExemplo
{
    public class ServicoCliente : ICliente
    {
        private readonly List<Cliente> clientes = new List<Cliente>();

        public Cliente CriarCliente(int id, string nome, string email)
        {
            var cliente = new Cliente() {Nome = nome, Id = id, Email = email};
            clientes.Add(cliente);
            return cliente;
        }

        public Cliente GetClienteByNome(string nome)
        {
            return (from c in clientes where c.Nome == nome select c).FirstOrDefault();
        }

        public Cliente[] GetTodosOsClientes()
        {
            return clientes.ToArray();
        }
    }
}
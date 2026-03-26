
using System.ServiceModel;

namespace WFCServerExemplo
{
    [ServiceContract]
    public interface ICliente
    {
        [OperationContract]
        Cliente CriarCliente(int id, string nome, string email);
        [OperationContract]
        Cliente GetClienteByNome(string nome);
        //Precisa ser um array e não um List para que possa ser 
        //acessado de outras linguagens
        [OperationContract]
        Cliente[] GetTodosOsClientes();
    }
}
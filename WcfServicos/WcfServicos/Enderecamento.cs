using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace WcfServicos
{
    [ServiceContract(Namespace="http://www.mcbsistemas.com/WcfServicos")]
    public interface IEnderecamento
    {
        [OperationContract]
        Endereco GetEnderecoByCep(string cep);
    }

    [DataContract(Namespace="http://www.mcbsistemas.com/WcfServicos")]
    public class Endereco
    {

        private string logradouro;
        private int numero;

        [DataMember]
        public string Logradouro
        {
            get { return logradouro; }
            set { logradouro = value; }
        }

        [DataMember]
        public int Numero
        {
            get { return numero; }
            set { numero = value; }
        }
    }

}

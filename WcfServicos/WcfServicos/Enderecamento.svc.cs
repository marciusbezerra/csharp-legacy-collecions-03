using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace WcfServicos
{
    // NOTE: If you change the class name "Service1" here, you must also update the reference to "Service1" in Web.config and in the associated .svc file.
    public class Enderecamento : IEnderecamento
    {

        #region IEnderecamento Members

        public Endereco GetEnderecoByCep(string cep)
        {
            return new Endereco() { Logradouro = "Rua das Flores", Numero = 1000 };
        }

        #endregion
    }
}

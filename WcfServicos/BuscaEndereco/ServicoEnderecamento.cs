using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BuscaEndereco.Enderecamento;

namespace BuscaEndereco
{
    public partial class fmServicoEnderecamento : Form
    {
        public fmServicoEnderecamento()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnPegar.Enabled = false;
            try
            {
                EnderecamentoClient endCli = new EnderecamentoClient();
                Endereco endereco = endCli.GetEnderecoByCep(txCEP.Text);
                txEndereco.Text = String.Format("{0} {1}", endereco.Logradouro, endereco.Numero);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnPegar.Enabled = true;
            }
        }
    }
}

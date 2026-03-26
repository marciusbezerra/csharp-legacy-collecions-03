using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using UsoAwait.Properties;

namespace UsoAwait
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btProcessa_Click(object sender, EventArgs e)
        {
            // await Teste();
            // MessageBox.Show(@"Processamento iniciado!");
            _ = ExecuteMais();
            _ = Execute();
        }

        private async Task Teste()
        {
            MessageBox.Show("Antes");

            await Task.Yield();

            MessageBox.Show("Depois");
        }

        private async Task ExecuteMais()
        {
            await ProcessaA();
        }

        private async Task Execute()
        {
            await ProcessaB();
        }

        public async Task ProcessaA()
        {
            await Task.Run(() =>
                {
                    for (int i = 0; i <= 100; i++)
                    {
                        Action a = () => pbProcessoA.Value = i; 
                        pbProcessoA.BeginInvoke(a);
                        Thread.Sleep(150);
                    }        
                });
            MessageBox.Show(Resources.Tarefa_A_finalizada);
        }

        public async Task ProcessaB()
        {
            await Task.Run(() =>
                {
                    for (int i = 0; i <= 100; i++)
                    {
                        Action a = () => pbProcessoB.Value = i;
                        pbProcessoB.BeginInvoke(a);
                        Thread.Sleep(100);
                    }

                });
            MessageBox.Show(@"Tarefa B finalizada!");
        }
    }
}

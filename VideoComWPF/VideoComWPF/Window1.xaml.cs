using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Forms;

namespace VideoComWPF
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {

        private const string RETORNA = "&lt;&lt;";
        private const string AVANCA = "&gt;&gt;";
        private const string PAUSA = "||";
        private const string PARA = "[ ]";
        private const string TOCA = "&gt;";
        private const string ABRI = "Abrir";

        public Window1()
        {
            InitializeComponent();
            isPlaying(false);
        }

        private void btPara_Click(object sender, RoutedEventArgs e)
        {
            meVideo.Stop();
            btTocar.Content = TOCA;
            isPlaying(false);
            btTocar.IsEnabled = true;
        }

        private void btRetorna_Click(object sender, RoutedEventArgs e)
        {
            meVideo.Position -= TimeSpan.FromSeconds(1);
        }

        private void btAvanca_Click(object sender, RoutedEventArgs e)
        {
            meVideo.Position += TimeSpan.FromSeconds(1);
        }

        private void isPlaying(bool bValor)
        {
            btPara.IsEnabled = true;
            btTocar.IsEnabled = true;
            btAvanca.IsEnabled = true;
            btRetorna.IsEnabled = true;
        }

        private void btTocar_Click(object sender, RoutedEventArgs e)
        {
            isPlaying(true);
            if (btTocar.Content.ToString() == TOCA)
            {
                meVideo.Play();
                btTocar.Content = PAUSA;
            }
            else
            {
                meVideo.Pause();
                btTocar.Content = TOCA;
            }
        }

        private void btAbre_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Videos (*.wmv)|*.wmv";
            ofd.Filter += "|Videos (*.avi)|*.avi";
            ofd.Filter += "|Videos (*.mp*g)|*.mp*g";
            ofd.Filter += "|Videos (*.mp4)|*.mp4";

            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                meVideo.Source = new Uri(ofd.FileName);
                btAbre.IsEnabled = true;
                isPlaying(false);
            }
        }

        private void btPausa_Click(object sender, RoutedEventArgs e)
        {

        }
    }

}

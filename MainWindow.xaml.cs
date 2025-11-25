using System.IO;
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

namespace Feladat_konyvtar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public class Olvasok
        {
            public string Nev { get; set; }
            public int Eletkor { get; set; }
            public string Mufaj { get; set; }
            public bool Hirlevel { get; set; }
            public bool Sms { get; set; }
            public string TagsagiTipus { get; set; }
        }


        private void BtnMentes_Click(object sender, RoutedEventArgs e)
        {
            var olvaso = new Olvasok()
            {
                Nev = txtNev.Text,
                Eletkor = int.Parse(txtEletkor.Text),
                Mufaj = cmbMufaj.Text,
                Hirlevel = chkHirlevel.IsChecked.Value,
                Sms = chkSms.IsChecked.Value,
                TagsagiTipus = rbNormal.Content.ToString()
            };

            using (StreamWriter writetext = new StreamWriter("olvasok.txt"))
            {
                writetext.WriteLine("Nev;Eletkor;Mufaj;Hirlevel;Sms;TagsagiTipus");
                writetext.WriteLine(olvaso.Nev + ";" + olvaso.Eletkor + ";" + olvaso.Mufaj + ";" + olvaso.Hirlevel + ";" + olvaso.Sms + ";" + olvaso.TagsagiTipus);
            }
        }

        private void TxtEletkor_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);

        }
    }
}
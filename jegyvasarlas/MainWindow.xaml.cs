using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Jegyvasarlo
{
    public partial class MainWindow : Window
    {
        const int JEGYAR = 3500;
        string filePath = "vasarlasok.txt";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnVasarlas_Click(object sender, RoutedEventArgs e)
        {
            lblHiba.Content = "";

            string nev = txtNev.Text.Trim();
            string email = txtEmail.Text.Trim();
            ComboBoxItem eloadasItem = cmbEloadas.SelectedItem as ComboBoxItem;
            string eloadas = eloadasItem != null ? eloadasItem.Content.ToString() : "";
            string darabText = txtDarab.Text.Trim();

            if (string.IsNullOrEmpty(nev) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(eloadas) || string.IsNullOrEmpty(darabText))
            {
                lblHiba.Content = "Minden mezőt ki kell tölteni!";
                return;
            }

            string emailMinta = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailMinta))
            {
                lblHiba.Content = "Érvénytelen e-mail cím!";
                return;
            }

            if (!int.TryParse(darabText, out int darab) || darab <= 0)
            {
                lblHiba.Content = "A jegyek száma csak pozitív szám lehet!";
                return;
            }

            int osszeg = darab * JEGYAR;

            MessageBox.Show($"Sikeres vásárlás!\nFizetendő: {osszeg} Ft", "Vásárlás", MessageBoxButton.OK, MessageBoxImage.Information);

            string sor = $"{nev};{email};{eloadas};{darab};{osszeg}";
            File.AppendAllText(filePath, sor + Environment.NewLine);

            txtNev.Clear();
            txtEmail.Clear();
            txtDarab.Clear();
            cmbEloadas.SelectedIndex = -1;
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            lstVasarlasok.Items.Clear();

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Még nincs elmentett vásárlás.", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            foreach (var sor in File.ReadAllLines(filePath))
            {
                lstVasarlasok.Items.Add(sor);
            }
        }
    }
}

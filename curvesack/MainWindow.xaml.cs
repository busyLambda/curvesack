using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace curvesack
{
    public partial class MainWindow : Window
    {
        private const int TicketPrice = 3500;
        private const string FileName = "vasarlasok.txt";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void tbMultiLine_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void btnVasarlas_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            int count = int.Parse(txtDarab.Text);
            int totalAmount = count * TicketPrice;
            lblOsszeg.Content = $"{totalAmount} Ft";

            try
            {
                string name = txtNev.Text;
                string email = txtEmail.Text;
                string performance = ((ComboBoxItem)cmbElodas.SelectedItem).Content.ToString();

                string line = $"{name};{email};{performance};{count};{totalAmount}";

                File.AppendAllText(FileName, line + Environment.NewLine, Encoding.UTF8);

                lblHibaUzenet.Content = "Sikeres vásárlás!";
                lblHibaUzenet.Foreground = Brushes.Blue;
                lblHibaUzenet.Visibility = Visibility.Visible;

                MessageBox.Show($"Sikeres vásárlás!\nElőadás: {performance}\nDarab: {count}\nÖsszeg: {totalAmount} Ft", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);

                txtNev.Clear();
                txtEmail.Clear();
                txtDarab.Clear();
                lblOsszeg.Content = "0 Ft";
                cmbElodas.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                lblHibaUzenet.Content = "Hiba történt a fájl írása közben.";
                lblHibaUzenet.Foreground = Brushes.Red;
                lblHibaUzenet.Visibility = Visibility.Visible;
                MessageBox.Show($"Hiba: {ex.Message}", "Fájlhiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            lblHibaUzenet.Visibility = Visibility.Collapsed;
            string error = string.Empty;

            if (string.IsNullOrWhiteSpace(txtNev.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtDarab.Text) ||
                cmbElodas.SelectedItem == null)
            {
                error = "Minden mező kitöltése kötelező!";
            }
            else if (!int.TryParse(txtDarab.Text, out int count) || count <= 0)
            {
                error = "A jegyek száma érvénytelen (csak pozitív egész szám lehet)!";
            }

            if (!string.IsNullOrEmpty(error))
            {
                lblHibaUzenet.Content = error;
                lblHibaUzenet.Foreground = Brushes.Red;
                lblHibaUzenet.Visibility = Visibility.Visible;
                return false;
            }

            return true;
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            lbVasarlasok.Items.Clear();
            lblHibaUzenet.Visibility = Visibility.Collapsed;

            if (!File.Exists(FileName))
            {
                lblHibaUzenet.Content = "Még nincsenek korábbi vásárlások.";
                lblHibaUzenet.Foreground = Brushes.Orange;
                lblHibaUzenet.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(FileName, Encoding.UTF8);

                if (lines.Length == 0)
                {
                    lblHibaUzenet.Content = "A fájl üres, nincsenek vásárlások.";
                    lblHibaUzenet.Foreground = Brushes.Orange;
                    lblHibaUzenet.Visibility = Visibility.Visible;
                    return;
                }

                foreach (string line in lines)
                {
                    string[] data = line.Split(';');
                    if (data.Length == 5)
                    {
                        string listItem = $"[{data[2]}] {data[0]} ({data[3]} db) - {data[4]} Ft";
                        lbVasarlasok.Items.Add(listItem);
                    }
                }
            }
            catch (Exception ex)
            {
                lblHibaUzenet.Content = "Hiba történt a vásárlások betöltésekor.";
                lblHibaUzenet.Foreground = Brushes.Red;
                lblHibaUzenet.Visibility = Visibility.Visible;
                MessageBox.Show($"Hiba: {ex.Message}", "Fájlhiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
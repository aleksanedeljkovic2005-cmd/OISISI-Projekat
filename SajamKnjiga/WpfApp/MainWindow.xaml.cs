using Core.DAO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            // status bar: sat koji se osvezava svake sekunde
            OsveziSat();
            DispatcherTimer tajmer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            tajmer.Tick += (s, e) => OsveziSat();
            tajmer.Start();
            OsveziNazivTaba();
        }

        // ===== TOOLBAR (Aleksa) =====

        private void ToolbarDodaj_Click(object sender, RoutedEventArgs e)
        {
            Dodaj();
        }

        private void ToolbarIzmeni_Click(object sender, RoutedEventArgs e)
        {
            Izmeni();
        }

        private void ToolbarObrisi_Click(object sender, RoutedEventArgs e)
        {
            Obrisi();
        }

        private void ToolbarPretraga_Click(object sender, RoutedEventArgs e)
        {
            Pretrazi(PretragaTextBox.Text);
        }

        // ===== ZAJEDNICKE METODE (zovu ih i Menu i Toolbar) =====

        public void Dodaj()
        {
            if (Tabovi.SelectedItem == TabPosetioci)
            {
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                MessageBox.Show(this, "Dodavanje autora – uskoro.", "Sajam knjiga");
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
            }
        }

        public void Izmeni()
        {
            if (Tabovi.SelectedItem == TabPosetioci)
            {
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                MessageBox.Show(this, "Izmena autora – uskoro.", "Sajam knjiga");
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
            }
        }

        public void Obrisi()
        {
            if (Tabovi.SelectedItem == TabPosetioci)
            {
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                MessageBox.Show(this, "Brisanje autora – uskoro.", "Sajam knjiga");
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                MessageBox.Show(this, "Brisanje knjige – uskoro.", "Sajam knjiga");
            }
        }

        public void Pretrazi(string tekst)
        {
            MessageBox.Show(this, $"Pretraga za \"{tekst}\" – uskoro.", "Sajam knjiga");
        }

        // ===== MENU BAR (Bogdan) =====

        private void New_Click(object sender, RoutedEventArgs e) => Dodaj();
        private void Edit_Click(object sender, RoutedEventArgs e) => Izmeni();
        private void Delete_Click(object sender, RoutedEventArgs e) => Obrisi();

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Skladiste.Posetioci.SacuvajSve();
            Skladiste.Kupovine.SacuvajSve();
            Skladiste.Izdavaci.SacuvajSve();
            Skladiste.Adrese.SacuvajSve();
            Skladiste.Autori.SacuvajSve();
            Skladiste.Knjige.SacuvajSve();
            MessageBox.Show(this, "Podaci su sačuvani.", "Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedItem = TabPosetioci;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedItem = TabKnjige;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => Tabovi.SelectedItem = TabAutori;

        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Prozor za izdavače – uskoro.", "Sajam knjiga");
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "About – uskoro.", "Sajam knjiga");
        }

        // ===== STATUS BAR (Bogdan) =====

        private void OsveziSat()
        {
            StatusDatum.Text = DateTime.Now.ToString("dd.MM.yyyy.");
            StatusVreme.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void OsveziNazivTaba()
        {
            if (StatusTab == null)
                return;
            if (Tabovi.SelectedItem is TabItem tab)
                StatusTab.Text = tab.Header.ToString();
        }

        private void Tabovi_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OsveziNazivTaba();
        }
    }
}
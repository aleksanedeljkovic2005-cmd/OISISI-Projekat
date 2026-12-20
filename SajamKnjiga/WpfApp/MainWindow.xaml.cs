using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
        }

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
    }
}
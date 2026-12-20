using Core.Controllers;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class AutorWindow : Window
    {
        public AutorDTO Autor { get; }
        private readonly AutorController controller;

        public AutorWindow(AutorController controller)
        {
            InitializeComponent();
            this.controller = controller;
            Autor = new AutorDTO();
            Title = "Dodavanje autora";
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (controller.PostojiBrojLicneKarte(Autor.BrojLicneKarte.Trim(), Autor.Id))
            {
                MessageBox.Show(this, "Autor sa ovim brojem lične karte već postoji.",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            controller.Dodaj(Autor.ToAutor(), Autor.ToAdresa());
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
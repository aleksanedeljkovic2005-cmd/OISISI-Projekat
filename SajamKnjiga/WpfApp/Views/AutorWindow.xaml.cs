using Core.Controllers;
using Core.Models;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class AutorWindow : Window
    {
        public AutorDTO Autor { get; }
        private readonly AutorController controller;
        private readonly bool izmena;

        public AutorWindow(AutorController controller)
        {
            InitializeComponent();
            this.controller = controller;
            Autor = new AutorDTO();
            izmena = false;
            Title = "Dodavanje autora";
            DataContext = this;
        }

        public AutorWindow(AutorController controller, int autorId)
        {
            InitializeComponent();
            this.controller = controller;

            Autor a = controller.NadjiPoId(autorId)!;
            Autor = new AutorDTO(a, controller.NadjiAdresu(a.AdresaId));
            izmena = true;
            Title = "Izmena autora";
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

            if (izmena)
                controller.Izmeni(Autor.ToAutor(), Autor.ToAdresa());
            else
                controller.Dodaj(Autor.ToAutor(), Autor.ToAdresa());

            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
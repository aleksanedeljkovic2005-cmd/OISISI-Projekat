using Core.Controllers;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class KnjigaWindow : Window
    {
        public KnjigaDTO Knjiga { get; }
        private readonly KnjigaController controller;

        // dodavanje nove knjige
        public KnjigaWindow(KnjigaController controller)
        {
            InitializeComponent();
            this.controller = controller;
            Knjiga = new KnjigaDTO();
            Title = "Dodavanje knjige";

            IzdavacComboBox.ItemsSource = controller.VratiSveIzdavace();
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (controller.PostojiIsbn(Knjiga.ISBN.Trim(), Knjiga.Id))
            {
                MessageBox.Show(this, "Knjiga sa ovim ISBN-om već postoji.",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            controller.Dodaj(Knjiga.ToKnjiga());
            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
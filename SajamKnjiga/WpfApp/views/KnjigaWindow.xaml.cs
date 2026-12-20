using Core.Controllers;
using Core.Models;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class KnjigaWindow : Window
    {
        public KnjigaDTO Knjiga { get; }
        private readonly KnjigaController controller;
        private readonly bool izmena;   // false = dodavanje, true = izmena

        // dodavanje nove knjige
        public KnjigaWindow(KnjigaController controller)
        {
            InitializeComponent();
            this.controller = controller;
            Knjiga = new KnjigaDTO();
            izmena = false;
            Title = "Dodavanje knjige";

            IzdavacComboBox.ItemsSource = controller.VratiSveIzdavace();
            DataContext = this;
        }

        // izmena postojece knjige
        public KnjigaWindow(KnjigaController controller, int knjigaId)
        {
            InitializeComponent();
            this.controller = controller;

            Knjiga k = controller.NadjiPoId(knjigaId)!;
            Knjiga = new KnjigaDTO(k, controller.NadjiIzdavaca(k.IzdavacId), controller.AutoriKnjige(k));
            izmena = true;
            Title = "Izmena knjige";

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

            if (izmena)
                controller.Izmeni(Knjiga.ToKnjiga());
            else
                controller.Dodaj(Knjiga.ToKnjiga());

            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
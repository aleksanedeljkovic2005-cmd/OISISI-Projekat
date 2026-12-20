using Core.Controllers;
using Core.Models;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class PosetilacWindow : Window
    {
        public PosetilacDTO Posetilac { get; }
        private readonly PosetilacController controller;

        // dodavanje novog posetioca
        public PosetilacWindow(PosetilacController controller)
        {
            InitializeComponent();
            this.controller = controller;
            Posetilac = new PosetilacDTO();

            StatusComboBox.ItemsSource = Enum.GetValues<StatusPosetioca>();
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (controller.PostojiBrojKarte(Posetilac.BrojClanskeKarte.Trim(), Posetilac.Id))
            {
                MessageBox.Show(this, "Posetilac sa ovim brojem članske karte već postoji.",
                                "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            controller.Dodaj(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            DialogResult = true;   // zatvara dijalog
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
using Core.Controllers;
using Core.DAO;
using Core.Models;
using Core.Observer;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WpfApp.DTO;
using WpfApp.Views;

namespace WpfApp
{
    public partial class MainWindow : Window, IObserver   // NOVO: IObserver
    {
        // NOVO: podaci za tabelu posetilaca
        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();
        public PosetilacDTO? IzabraniPosetilac { get; set; }
        private readonly PosetilacController posetilacController = new PosetilacController();
        public ObservableCollection<AutorDTO> Autori { get; } = new ObservableCollection<AutorDTO>();
        public AutorDTO? IzabraniAutor { get; set; }
        private readonly AutorController autorController = new AutorController();
        public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();
        public KnjigaDTO? IzabranaKnjiga { get; set; }
        private readonly KnjigaController knjigaController = new KnjigaController();

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            // NOVO: MVC + Observer
            DataContext = this;
            posetilacController.Subscribe(this);
            autorController.Subscribe(this);
            knjigaController.Subscribe(this);
            Update();

            // status bar: sat koji se osvezava svake sekunde
            OsveziSat();
            DispatcherTimer tajmer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            tajmer.Tick += (s, e) => OsveziSat();
            tajmer.Start();
            OsveziNazivTaba();
        }

        // ===== OBSERVER (NOVO) =====

        // poziva se kad god se podaci promene; Aleksa ovde dodaje OsveziAutore() i OsveziKnjige()
        public void Update()
        {
            OsveziPosetioce();
            OsveziAutore();
            OsveziKnjige();
        }

        private void OsveziPosetioce()
        {
            Posetioci.Clear();
            foreach (Posetilac p in posetilacController.VratiSve())
                Posetioci.Add(new PosetilacDTO(p, posetilacController.NadjiAdresu(p.AdresaId)));
        }

        private void OsveziAutore()
        {
            Autori.Clear();
            foreach (Autor a in autorController.VratiSve())
                Autori.Add(new AutorDTO(a, autorController.NadjiAdresu(a.AdresaId)));
        }

        private void OsveziKnjige()
        {
            Knjige.Clear();
            foreach (Knjiga k in knjigaController.VratiSve())
                Knjige.Add(new KnjigaDTO(k, knjigaController.NadjiIzdavaca(k.IzdavacId), knjigaController.AutoriKnjige(k)));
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
                PosetilacWindow prozor = new PosetilacWindow(posetilacController) { Owner = this };
                prozor.ShowDialog();
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                AutorWindow prozor = new AutorWindow(autorController) { Owner = this };
                prozor.ShowDialog();
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                KnjigaWindow prozor = new KnjigaWindow(knjigaController) { Owner = this };
                prozor.ShowDialog();
            }
        }

        public void Izmeni()
        {
            if (Tabovi.SelectedItem == TabPosetioci)
            {
                if (IzabraniPosetilac == null)
                {
                    MessageBox.Show(this, "Izaberite posetioca u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                PosetilacWindow prozor = new PosetilacWindow(posetilacController, IzabraniPosetilac.Id) { Owner = this };
                prozor.ShowDialog();
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                if (IzabraniAutor == null)
                {
                    MessageBox.Show(this, "Izaberite autora u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                AutorWindow prozor = new AutorWindow(autorController, IzabraniAutor.Id) { Owner = this };
                prozor.ShowDialog();
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                if (IzabranaKnjiga == null)
                {
                    MessageBox.Show(this, "Izaberite knjigu u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                KnjigaWindow prozor = new KnjigaWindow(knjigaController, IzabranaKnjiga.Id) { Owner = this };
                prozor.ShowDialog();
            }
        }

        public void Obrisi()
        {
            if (Tabovi.SelectedItem == TabPosetioci)
            {
                if (IzabraniPosetilac == null)
                {
                    MessageBox.Show(this, "Izaberite posetioca u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                MessageBoxResult odgovor = MessageBox.Show(this,
                    $"Da li ste sigurni da želite da obrišete posetioca {IzabraniPosetilac.Ime} {IzabraniPosetilac.Prezime}?\n\n" +
                    "Biće obrisane i sve njegove kupovine.",
                    "Brisanje posetioca", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (odgovor == MessageBoxResult.Yes)
                    posetilacController.Obrisi(IzabraniPosetilac.Id);
            }
            else if (Tabovi.SelectedItem == TabAutori)
            {
                if (IzabraniAutor == null)
                {
                    MessageBox.Show(this, "Izaberite autora u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                Izdavac? izdavac = autorController.IzdavacKomeJeSef(IzabraniAutor.Id);
                if (izdavac != null)
                {
                    MessageBox.Show(this,
                        $"Autor {IzabraniAutor.Ime} {IzabraniAutor.Prezime} je šef izdavača \"{izdavac.Naziv}\" i ne može biti obrisan.\n\n" +
                        "Prvo postavite drugog šefa tom izdavaču.",
                        "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int brojKnjiga = autorController.BrojKnjigaAutora(IzabraniAutor.Id);

                MessageBoxResult odgovor = MessageBox.Show(this,
                    $"Da li ste sigurni da želite da obrišete autora {IzabraniAutor.Ime} {IzabraniAutor.Prezime}?\n\n" +
                    $"Autor će biti uklonjen iz {brojKnjiga} knjiga.",
                    "Brisanje autora", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (odgovor == MessageBoxResult.Yes)
                    autorController.Obrisi(IzabraniAutor.Id);
            }
            else if (Tabovi.SelectedItem == TabKnjige)
            {
                if (IzabranaKnjiga == null)
                {
                    MessageBox.Show(this, "Izaberite knjigu u tabeli.", "Sajam knjiga",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                int brojKupovina = knjigaController.BrojKupovinaKnjige(IzabranaKnjiga.Id);

                MessageBoxResult odgovor = MessageBox.Show(this,
                    $"Da li ste sigurni da želite da obrišete knjigu \"{IzabranaKnjiga.Naziv}\"?\n\n" +
                    $"Biće obrisano i {brojKupovina} kupovina ove knjige, a knjiga će biti uklonjena " +
                    "kod autora, izdavača i sa lista želja.",
                    "Brisanje knjige", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (odgovor == MessageBoxResult.Yes)
                    knjigaController.Obrisi(IzabranaKnjiga.Id);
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
            IzdavaciWindow prozor = new IzdavaciWindow { Owner = this };
            prozor.ShowDialog();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void About_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow prozor = new AboutWindow { Owner = this };
            prozor.ShowDialog();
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
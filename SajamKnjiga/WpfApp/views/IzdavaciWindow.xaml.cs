using Core.Controllers;
using Core.Models;
using Core.Observer;
using System.Collections.ObjectModel;
using System.Windows;
using WpfApp.DTO;

namespace WpfApp.Views
{
    public partial class IzdavaciWindow : Window, IObserver
    {
        public ObservableCollection<IzdavacDTO> Izdavaci { get; } = new ObservableCollection<IzdavacDTO>();
        private readonly IzdavacController controller = new IzdavacController();

        public IzdavaciWindow()
        {
            InitializeComponent();
            DataContext = this;
            controller.Subscribe(this);
            Update();

            Closed += (s, e) => controller.Unsubscribe(this);
        }

        public void Update()
        {
            Izdavaci.Clear();
            foreach (Izdavac i in controller.VratiSve())
                Izdavaci.Add(new IzdavacDTO(i, controller.NadjiSefa(i.SefId)));
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
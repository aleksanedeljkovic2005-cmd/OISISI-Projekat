using System.Windows;

namespace WpfApp.Views
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
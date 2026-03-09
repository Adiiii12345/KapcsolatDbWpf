using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KapcsolatDbWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                LoadContacts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadContacts()
        {
            List<Contact> contacts = Db.LoadAllContacts();
            Contact.ItemsSource = contacts;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = Contact.SelectedItem;
            if (selectedItem != null)
            {
				var result = MessageBox.Show("Biztos törölni szeretnéd?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (result == MessageBoxResult.Yes)
				{
					var selected = (Contact)Contact.SelectedItem;
					if (Db.DeleteContact(selected.Id))
					{
						MessageBox.Show("Sikeres törlés!");
						LoadContacts();
					}
				}
            else
            {
                MessageBox.Show("A törléshez jelöljön ki valamit elosszor");
            }
            }
        }
    }
}
             
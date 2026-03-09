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

namespace DotNetDz4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            companiesComboBox.ItemsSource = DatabaseControl.GetCompanies();
            phonesListBox.ItemsSource = DatabaseControl.GetAllPhones();
        }

        private void AddPhone_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int companyId = (int)companiesComboBox.SelectedValue;
                string title = titleTextBox.Text.Trim();
                decimal price = decimal.Parse(priceTextBox.Text.Trim());

                Phone newPhone = new Phone
                {
                    Title = title,
                    CompanyId = companyId,
                    Price = price
                };

                DatabaseControl.AddPhone(newPhone);
                LoadData();
            }
            catch
            {
                MessageBox.Show("Ошибка при добавлении телефона.");
            }
        }

        private void RemovePhone_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = phonesListBox.SelectedItem as Phone;
            if (selectedPhone == null)
            {
                MessageBox.Show("Сначала выберите телефон для удаления.");
                return;
            }

            if (MessageBox.Show(
                $"Вы действительно хотите удалить телефон '{selectedPhone.Title}'?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                DatabaseControl.DeletePhone(selectedPhone.Id);
                LoadData();
            }
        }

        private void EditPhone_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = phonesListBox.SelectedItem as Phone;
            if (selectedPhone == null)
            {
                MessageBox.Show("Сначала выберите телефон для редактирования.");
                return;
            }

            titleTextBox.Text = selectedPhone.Title;
            priceTextBox.Text = selectedPhone.Price.ToString();
            companiesComboBox.SelectedValue = selectedPhone.CompanyId;

            saveChangesButton.Visibility = Visibility.Visible;
            cancelChangesButton.Visibility = Visibility.Visible;
        }

        private void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            var selectedPhone = phonesListBox.SelectedItem as Phone;
            if (selectedPhone == null)
            {
                MessageBox.Show("Сначала выберите телефон для редактирования.");
                return;
            }

            try
            {
                selectedPhone.Title = titleTextBox.Text.Trim();
                selectedPhone.Price = decimal.Parse(priceTextBox.Text.Trim());
                selectedPhone.CompanyId = (int)companiesComboBox.SelectedValue;

                DatabaseControl.UpdatePhone(selectedPhone.Id, selectedPhone);
                LoadData();
            }
            catch
            {
                MessageBox.Show("Ошибка при сохранении изменений.");
            }

            saveChangesButton.Visibility = Visibility.Hidden;
            cancelChangesButton.Visibility = Visibility.Hidden;
        }

        private void CancelChanges_Click(object sender, RoutedEventArgs e)
        {
            saveChangesButton.Visibility = Visibility.Hidden;
            cancelChangesButton.Visibility = Visibility.Hidden;
        }
    }
}

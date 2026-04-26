using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            EditCheckBox.Checked += EditCheckBox_Checked;
            EditCheckBox.Unchecked += EditCheckBox_Unchecked;

            FirstNameTextBox.IsReadOnly = false;
            LastNameTextBox.IsReadOnly = false;
            PatronymicTextBox.IsReadOnly = false;
        }

        private void EditCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            FirstNameTextBox.IsReadOnly = false;
            LastNameTextBox.IsReadOnly = false;
            PatronymicTextBox.IsReadOnly = false;
        }

        private void EditCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            FirstNameTextBox.IsReadOnly = true;
            LastNameTextBox.IsReadOnly = true;
            PatronymicTextBox.IsReadOnly = true;
        }

        private void Button_Click_SaveData(object sender, RoutedEventArgs e)
        {
            ErrorResultFirstName.Text = string.Empty;
            ErrorResultLastName.Text = string.Empty;
            ErrorResultPatronymic.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ErrorResultFirstName.Text = "Некорректное имя";
                return;
            }
            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ErrorResultLastName.Text = "Некорректная фамилия";
                return;
            }
            var patronymic = PatronymicTextBox.Text.Trim();
            if (PatronymicTextBox.Text == string.Empty || patronymic.Length > 0)
            {
                var person = new Person
                {
                    FirstName = FirstNameTextBox.Text,
                    LastName = LastNameTextBox.Text,
                    Patronymic = PatronymicTextBox.Text,
                };
                File.WriteAllText("C:\\Users\\artem\\Desktop\\person.txt", JsonSerializer.Serialize(person));
            }
            else if (patronymic == string.Empty)
            {
                ErrorResultPatronymic.Text = "Некорректное отчество";
                return;
            }
        }
    }
}
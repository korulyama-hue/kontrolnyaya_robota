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

namespace WpfApp6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new EmployeeViewModel();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Обработка поиска
        }

        // Простой способ для RadioButton без конвертеров
        private void MaleRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is EmployeeViewModel vm)
                vm.CurrentEmployee.Gender = "Мужской";
        }

        private void FemaleRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (DataContext is EmployeeViewModel vm)
                vm.CurrentEmployee.Gender = "Женский";
        }
    }
}
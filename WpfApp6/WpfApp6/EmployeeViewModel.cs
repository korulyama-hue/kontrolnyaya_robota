using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace WpfApp6
{
    public class EmployeeViewModel : INotifyPropertyChanged
    {
        public Employee CurrentEmployee { get; set; }
        public ObservableCollection<Employee> Employees { get; }
        public ICommand AddCommand { get; }
        public ICommand ClearCommand { get; }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                OnPropertyChanged(nameof(FilteredEmployees));
            }
        }

        // Свойства для RadioButton
        public bool IsMale
        {
            get => CurrentEmployee.Gender == "Мужской";
            set
            {
                if (value) CurrentEmployee.Gender = "Мужской";
                OnPropertyChanged(nameof(IsMale));
                OnPropertyChanged(nameof(IsFemale));
            }
        }

        public bool IsFemale
        {
            get => CurrentEmployee.Gender == "Женский";
            set
            {
                if (value) CurrentEmployee.Gender = "Женский";
                OnPropertyChanged(nameof(IsMale));
                OnPropertyChanged(nameof(IsFemale));
            }
        }

        public ObservableCollection<Employee> FilteredEmployees =>
            string.IsNullOrWhiteSpace(SearchText)
                ? Employees
                : new ObservableCollection<Employee>(
                    Employees.Where(e => e.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                         e.INN.Contains(SearchText)));

        public EmployeeViewModel()
        {
            CurrentEmployee = new Employee();
            Employees = new ObservableCollection<Employee>();
            AddCommand = new RelayCommand(AddEmployee, CanAddEmployee);
            ClearCommand = new RelayCommand(ClearForm);
        }

        private void AddEmployee(object obj)
        {
            Employees.Add(new Employee
            {
                FullName = CurrentEmployee.FullName,
                BirthDate = CurrentEmployee.BirthDate,
                INN = CurrentEmployee.INN,
                Passport = CurrentEmployee.Passport,
                PhoneNumber = CurrentEmployee.PhoneNumber,
                Gender = CurrentEmployee.Gender
            });
            ClearForm(null);
        }

        private bool CanAddEmployee(object obj)
        {
            return !string.IsNullOrWhiteSpace(CurrentEmployee.FullName) &&
                   CurrentEmployee.BirthDate != DateTime.MinValue &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee.INN) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee.Passport) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee.PhoneNumber) &&
                   !string.IsNullOrWhiteSpace(CurrentEmployee.Gender);
        }

        private void ClearForm(object obj)
        {
            CurrentEmployee = new Employee();
            OnPropertyChanged(nameof(CurrentEmployee));
            OnPropertyChanged(nameof(IsMale));
            OnPropertyChanged(nameof(IsFemale));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp6
{
    public class Employee : INotifyPropertyChanged, IDataErrorInfo
    {
        private string _fullName;
        private DateTime _birthDate;
        private string _inn;
        private string _passport;
        private string _phoneNumber;
        private string _gender;

        public string FullName
        {
            get => _fullName;
            set { _fullName = value; OnPropertyChanged(nameof(FullName)); }
        }

        public DateTime BirthDate
        {
            get => _birthDate;
            set { _birthDate = value; OnPropertyChanged(nameof(BirthDate)); }
        }

        public string INN
        {
            get => _inn;
            set { _inn = value; OnPropertyChanged(nameof(INN)); }
        }

        public string Passport
        {
            get => _passport;
            set { _passport = value; OnPropertyChanged(nameof(Passport)); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        public string Gender
        {
            get => _gender;
            set { _gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(FullName):
                        if (string.IsNullOrWhiteSpace(FullName))
                            return "ФИО обязательно";
                        if (FullName.Length < 2)
                            return "Минимум 2 символа";
                        return null;

                    case nameof(BirthDate):
                        if (BirthDate == DateTime.MinValue)
                            return "Дата рождения обязательна";
                        if (BirthDate > DateTime.Now.AddYears(-14))
                            return "Должен быть старше 14 лет";
                        return null;

                    case nameof(INN):
                        if (string.IsNullOrWhiteSpace(INN))
                            return "ИНН обязателен";
                        if (INN.Length != 12 || !long.TryParse(INN, out _))
                            return "12 цифр";
                        return null;

                    case nameof(Passport):
                        if (string.IsNullOrWhiteSpace(Passport))
                            return "Паспорт обязателен";
                        return null;

                    case nameof(PhoneNumber):
                        if (string.IsNullOrWhiteSpace(PhoneNumber))
                            return "Телефон обязателен";
                        if (!PhoneNumber.StartsWith("+7") || PhoneNumber.Length != 12)
                            return "Формат: +7XXXXXXXXXX";
                        return null;

                    case nameof(Gender):
                        if (string.IsNullOrWhiteSpace(Gender))
                            return "Выберите пол";
                        return null;

                    default:
                        return null;
                }
            }
        }

        public string Error => null;

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

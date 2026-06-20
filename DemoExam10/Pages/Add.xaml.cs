using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DemoExam10.Models;

namespace DemoExam10.Pages
{
    public partial class Add : Page
    {
        // Переменная для хранения объекта (null = добавление, не null = редактирование)
        public Computer _computer = null;

        // Конструктор: computer = null при добавлении, или объект при редактировании
        public Add(Computer computer = null)
        {
            InitializeComponent();

            // Сохраняем переданный объект (или null)
            _computer = computer;

            // Загружаем номера компьютеров в выпадающий список
            var computerCodes = MainWindow.connection.ComputersCode.ToList();
            foreach (ComputerCode code in computerCodes)
            {
                cbComputerCode.Items.Add(code.Name);
            }

            // Если редактируем существующую запись
            if (_computer != null)
            {
                // Подставляем данные в поля
                dpDateTime.SelectedDate = _computer.DateTime;
                tDuration.Text = _computer.Duration.ToString();
                tFIO.Text = _computer.FIO;
                tPhone.Text = _computer.Phone;
                tPassport.Text = _computer.Passport;

                // Находим индекс выбранного компьютера
                int index = computerCodes.FindIndex(x => x.Id == _computer.IdComputerCode);
                if (index >= 0)
                {
                    cbComputerCode.SelectedIndex = index;
                }
            }
        }

        // Кнопка "Назад" - возвращаемся на главную страницу
        private void Back(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Main());

        // Кнопка "Сохранить" - проверяем данные и сохраняем в БД
        private void Save(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка: выбрана ли дата
                if (dpDateTime.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату и время бронирования");
                    return;
                }

                // Проверка: длительность (число)
                if (!int.TryParse(tDuration.Text, out int duration))
                {
                    MessageBox.Show("Введите длительность в часах (целое число)");
                    return;
                }

                // Проверка: ФИО
                if (string.IsNullOrWhiteSpace(tFIO.Text))
                {
                    MessageBox.Show("Введите ФИО клиента");
                    return;
                }

                // Проверка: телефон
                if (string.IsNullOrWhiteSpace(tPhone.Text))
                {
                    MessageBox.Show("Введите телефон клиента");
                    return;
                }

                // Проверка: паспорт
                if (string.IsNullOrWhiteSpace(tPassport.Text))
                {
                    MessageBox.Show("Введите паспортные данные");
                    return;
                }

                // Проверка: выбран ли номер компьютера
                if (cbComputerCode.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите номер компьютера");
                    return;
                }

                // Если это новая запись - создаём объект и добавляем в БД
                if (_computer == null)
                {
                    _computer = new Computer();
                    MainWindow.connection.Computers.Add(_computer);
                }

                // Заполняем объект данными из формы
                _computer.DateTime = dpDateTime.SelectedDate.Value;
                _computer.Duration = duration;
                _computer.FIO = tFIO.Text;
                _computer.Phone = tPhone.Text;
                _computer.Passport = tPassport.Text;

                // Получаем выбранный номер компьютера
                var selectedCode = MainWindow.connection.ComputersCode.ToList()[cbComputerCode.SelectedIndex];
                _computer.IdComputerCode = selectedCode.Id;

                // Сохраняем изменения в базе данных
                MainWindow.connection.SaveChanges();

                MessageBox.Show("Данные сохранены");

                // Возвращаемся на главную страницу
                Back(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
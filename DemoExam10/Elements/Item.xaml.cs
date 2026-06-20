using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DemoExam10.Models;
using DemoExam10.Pages;

namespace DemoExam10.Elements
{

    public partial class Item : UserControl
    {
        public Computer computer;
        public Main main;

        public Item(Computer computer, Main main, string codeName)
        {
            InitializeComponent();
            this.computer = computer;
            this.main = main;

            lDateTime.Content = $"Дата и время: {computer.DateTime}";
            lDuration.Content = $"Длительность: {computer.Duration}";
            lFIO.Content = $"ФИО: {computer.FIO}";
            lPhone.Content = $"Телефон: {computer.Phone}";
            lPassport.Content = $"Паспорт: {computer.Passport}";
            lComputerCode.Content = $"Номер компьютера: {codeName}";
        }

        private void Update(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Add(computer));

        private void Delete(object sender, RoutedEventArgs e)
        {
            if(MessageBox.Show("Вы уверены что хотиту удалить запись?", "Уведомление",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                MainWindow.connection.Computers.Remove(computer);
                MainWindow.connection.SaveChanges();
                main.spItems.Children.Remove(this);
            }
        }
    }
}

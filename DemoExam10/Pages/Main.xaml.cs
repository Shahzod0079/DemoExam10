using System.Windows;
using System.Windows.Controls;
using DemoExam10.Models;
using DemoExam10.Elements;


namespace DemoExam10.Pages
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Page
    {
        public Main()
        {
            InitializeComponent();
            ComputerLoad();
        }

        public void ComputerLoad()
        {
            spItems.Children.Clear();
            var codes = MainWindow.connection.ComputersCode.ToDictionary(x => x.Id, x => x.Name);
            foreach (Computer c in MainWindow.connection.Computers.ToList())
            {
                string codeName = codes.ContainsKey(c.IdComputerCode) ? codes[c.IdComputerCode] : "Не указан";
                spItems.Children.Add(new Item(c, this, codeName));
            }
        }

        private void Add(object sender, RoutedEventArgs e) =>
            MainWindow.Init.frame.Navigate(new Add());
    }
}

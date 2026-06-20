using System.Data.Common;
using System.Text;
using System.Windows;
using DbConnection = DemoExam10.Classes.DbConnection;
using DemoExam10.Pages;

namespace DemoExam10
{

    public partial class MainWindow : Window
    {
        public static DbConnection connection = new DbConnection();
        public static MainWindow Init;

        public MainWindow()
        {
            InitializeComponent();
            Init = this;
            frame.Navigate(new Main());
        }
    }
}
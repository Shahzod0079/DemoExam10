using System.Windows;
using DemoExam10.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoExam10.Classes
{
    public class DbConnection : DbContext
    {
        public DbSet<Computer> Computers { get; set; }
        public DbSet<ComputerCode> ComputersCode { get; set; }

        public DbConnection()
        {
            try
            {
                Database.EnsureCreated();
                Computers.Load();
                ComputersCode.Load();
            }
            catch(Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "server=127.0.0.1;port=3307;uid=root;pwd=;database=DemoExam10;AllowUserVariables=True",
                new MySqlServerVersion(new Version(8, 0, 11)));
        }
    }
}

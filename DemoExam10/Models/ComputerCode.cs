using System.ComponentModel.DataAnnotations;


namespace DemoExam10.Models
{
    public class ComputerCode
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}

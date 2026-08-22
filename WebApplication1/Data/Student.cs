using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Data
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        string Section { get; set; }
        public string Course { get; set; }
        public string Year { get; set; }
    }
}
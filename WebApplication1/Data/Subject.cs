using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Data
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public string Description { get; set; }
    }
}

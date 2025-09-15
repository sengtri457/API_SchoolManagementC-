using System.ComponentModel.DataAnnotations;

namespace School_ManagementApi.Models
{
    public class Subject
    {
        
        [Key]
        public int Id { get; set; }
        public string SubjectName { get; set; }
    }
}
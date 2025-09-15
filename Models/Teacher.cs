using System.ComponentModel.DataAnnotations;

namespace School_ManagementApi.Models
{
    public class Teacher
    {

        [Key]
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Gender { get; set; }
        public DateTime Dob { get; set; }
        public string Address { get; set; }
        public double Salary { get; set; }
    }
}
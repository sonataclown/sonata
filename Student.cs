using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolesSUHealthManager.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [MaxLength(20)]
        public string GroupName { get; set; }

        [MaxLength(100)]
        public string Faculty { get; set; }

        public DateTime DateOfBirth { get; set; }

        public virtual ICollection<HealthRecord> HealthRecords { get; set; }
        public virtual ICollection<FitnessRecord> FitnessRecords { get; set; }

        [NotMapped]
        public string FullName => $"{LastName} {FirstName}";
    }
}   
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolesSUHealthManager.Models
{
    public class HealthRecord
    {
        [Key]
        public int RecordId { get; set; }

        [Required]
        public DateTime RecordDate { get; set; }

        [Required]
        public decimal Height { get; set; } // в см

        [Required]
        public decimal Weight { get; set; } // в кг

        [Required]
        public int BloodPressureSystolic { get; set; }   // Верхнее давление

        [Required]
        public int BloodPressureDiastolic { get; set; }  // Нижнее давление

        [Required]
        public int HeartRate { get; set; } // Пульс

        [MaxLength(500)]
        public string? ChronicDiseases { get; set; }

        [MaxLength(10)]
        public string? HealthGroup { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // Внешний ключ
        [Required]
        public int StudentId { get; set; }

        // Навигационное свойство
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; } = null!;

        // Вычисляемое свойство
        [NotMapped]
        public string BloodPressure => $"{BloodPressureSystolic}/{BloodPressureDiastolic}";
    }
}
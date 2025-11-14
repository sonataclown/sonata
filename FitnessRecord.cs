using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PolesSUHealthManager.Models
{
    public class FitnessRecord
    {
        [Key]
        public int FitnessRecordId { get; set; }

        [Required]
        public DateTime RecordDate { get; set; }

        [Required]
        public int StudentId { get; set; }

        // Нормативы
        public decimal? Running100m { get; set; } // секунды
        public int? PullUps { get; set; } // количество подтягиваний
        public decimal? Swimming100m { get; set; } // секунды
        public int? PushUps { get; set; } // отжимания
        public decimal? LongJump { get; set; } // метры
        public int? Squats { get; set; } // приседания
        public decimal? Running1000m { get; set; } // секунды (для девушек - 500м)

        [MaxLength(20)]
        public string? FitnessGroup { get; set; } // Основная, подготовительная, спецгруппа

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Навигационные свойства
        [ForeignKey("StudentId")]
        public virtual Student Student { get; set; } = null!;

        // Вычисляемые свойства
        [NotMapped]
        public string Running100mDisplay => Running100m.HasValue ? $"{Running100m.Value:F1} с" : "—";

        [NotMapped]
        public string Swimming100mDisplay => Swimming100m.HasValue ? $"{Swimming100m.Value:F1} с" : "—";

        [NotMapped]
        public string LongJumpDisplay => LongJump.HasValue ? $"{LongJump.Value:F2} м" : "—";

        [NotMapped]
        public string Running1000mDisplay => Running1000m.HasValue ? $"{Running1000m.Value:F1} с" : "—";
    }
}
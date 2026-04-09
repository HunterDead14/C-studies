using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class TestResult
    {
        [Key]
        public int ResultId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int TestId { get; set; }

        public int Score { get; set; } // Набрані бали

        public int MaxScore { get; set; } // Максимальні бали

        [Column(TypeName = "decimal(5,2)")]
        public decimal Percentage { get; set; } // Відсоток

        public bool IsPassed { get; set; } = false; // Здав?

        public int AttemptNumber { get; set; } = 1; // Номер спроби

        public DateTime StartedAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        // Навігаційні властивості
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("TestId")]
        public virtual Tests Test { get; set; }

        public virtual ICollection<UserAnswer> UserAnswers { get; set; }

        public TestResult()
        {
            UserAnswers = new HashSet<UserAnswer>();
        }
    }
}

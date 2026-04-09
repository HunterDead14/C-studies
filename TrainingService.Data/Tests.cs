using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Tests
    {
        [Key]
        public int TestId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(200)]
        public string TestName { get; set; }

        public int PassScore { get; set; } // Прохідний бал у %

        public int MaxAttempts { get; set; } = 3; // Макс. кількість спроб

        public int? TimeLimit { get; set; } // Ліміт часу в хвилинах (NULL = необмежено)

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Навігаційні властивості
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }

        public virtual ICollection<Question> Questions { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }

        public Tests()
        {
            Questions = new HashSet<Question>();
            TestResults = new HashSet<TestResult>();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Answer
    {
        [Key]
        public int AnswerId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        [MaxLength(500)]
        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; } = false;

        // Навігаційні властивості
        [ForeignKey("QuestionId")]
        public virtual Question Question { get; set; }

        public virtual ICollection<UserAnswer> UserAnswers { get; set; }

        public Answer()
        {
            UserAnswers = new HashSet<UserAnswer>();
        }
    }
}

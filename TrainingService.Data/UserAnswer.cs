using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class UserAnswer
    {
        [Key]
        public int UserAnswerId { get; set; }

        [Required]
        public int ResultId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        public int? AnswerId { get; set; }

        [MaxLength]
        public string AnswerText { get; set; }

        public bool IsCorrect { get; set; } = false;

        [ForeignKey("ResultId")]
        public virtual TestResult TestResult { get; set; }

        [ForeignKey("QuestionId")]
        public virtual Question Question { get; set; }

        [ForeignKey("AnswerId")]
        public virtual Answer Answer { get; set; }
    }
}

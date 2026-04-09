using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Question
    {
        [Key]
        public int QuestionId { get; set; }

        [Required]
        public int TestId { get; set; }

        [Required]
        [MaxLength]
        public string QuestionText { get; set; }

        [Required]
        [MaxLength(50)]
        public string QuestionType { get; set; } // SingleChoice, MultipleChoice, TrueFalse, OpenEnded

        public int Points { get; set; } // Балів за питання

        public int OrderNumber { get; set; } // Порядок показу

        // Навігаційні властивості
        [ForeignKey("TestId")]
        public virtual Tests Test { get; set; }

        public virtual ICollection<Answer> Answers { get; set; }
        public virtual ICollection<Keyword> Keywords { get; set; }
        public virtual ICollection<UserAnswer> UserAnswers { get; set; }

        public Question()
        {
            Answers = new HashSet<Answer>();
            Keywords = new HashSet<Keyword>();
            UserAnswers = new HashSet<UserAnswer>();
        }
    }
}

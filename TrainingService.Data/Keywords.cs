using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Keyword
    {
        [Key]
        public int KeywordId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        [MaxLength(100)]
        public string KeywordText { get; set; }

        // Навігаційні властивості
        [ForeignKey("QuestionId")]
        public virtual Question Question { get; set; }
    }
}

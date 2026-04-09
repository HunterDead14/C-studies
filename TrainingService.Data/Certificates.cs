using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Certificate
    {
        [Key]
        public int CertificateId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; }

        // Навігаційні властивості
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }
    }
}

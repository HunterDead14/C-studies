using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Progress
    {
        [Key]
        public int ProgressId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int MaterialId { get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime? CompletedAt { get; set; }

        // Навігаційні властивості
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("MaterialId")]
        public virtual CourseMaterial Material { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class UserProgram
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProgramId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "InProgress"; // InProgress, Completed

        public DateTime? CompletedAt { get; set; }

        // Навігаційні властивості
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ProgramId")]
        public virtual Program Program { get; set; }
    }
}

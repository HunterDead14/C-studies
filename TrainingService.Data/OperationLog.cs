using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class OperationLog
    {
        [Key]
        public int LogId { get; set; }

        // NULL для системних операцій
        public int? UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string OperationType { get; set; }

        [Required]
        [MaxLength]
        public string Description { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        // Навігаційні властивості
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}

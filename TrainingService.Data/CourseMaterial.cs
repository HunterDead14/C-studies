using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class CourseMaterial
    {
        [Key]
        public int MaterialId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(200)]
        public string MaterialName { get; set; }

        [Required]
        [MaxLength(50)]
        public string MaterialType { get; set; } // Text, File, Video

        [MaxLength]
        public string Content { get; set; } // Для Text

        [MaxLength(500)]
        public string FilePath { get; set; } // Для File

        [MaxLength(500)]
        public string VideoUrl { get; set; } // Для Video

        public int OrderNumber { get; set; } // Порядок показу

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Навігаційні властивості
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; }

        public virtual ICollection<Progress> Progresses { get; set; }

        public CourseMaterial()
        {
            Progresses = new HashSet<Progress>();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CourseName { get; set; }

        [MaxLength]
        public string Description { get; set; }

        // NULL = окремий курс (не в програмі)
        public int? ProgramId { get; set; }

        [Required]
        public int TrainerId { get; set; }

        public int Duration { get; set; } // Тривалість курсу в годинах

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Draft"; // Draft, OnModeration, Published, Rejected, Archived

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Навігаційні властивості
        [ForeignKey("ProgramId")]
        public virtual Program Program { get; set; }

        [ForeignKey("TrainerId")]
        public virtual User Trainer { get; set; }

        [ForeignKey("CreatedBy")]
        public virtual User Creator { get; set; }

        public virtual ICollection<CourseMaterial> CourseMaterials { get; set; }
        public virtual ICollection<UserCourse> UserCourses { get; set; }
        public virtual ICollection<Tests> Tests { get; set; }
        public virtual ICollection<Certificate> Certificates { get; set; }

        public Course()
        {
            CourseMaterials = new HashSet<CourseMaterial>();
            UserCourses = new HashSet<UserCourse>();
            Tests = new HashSet<Tests>();
            Certificates = new HashSet<Certificate>();
        }
    }
}

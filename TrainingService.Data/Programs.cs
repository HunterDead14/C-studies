using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TrainingService.Data
{
    public class Program
    {
        [Key]
        public int ProgramId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProgramName { get; set; }

        [MaxLength]
        public string Description { get; set; }

        public int Duration { get; set; } // Тривалість в годинах

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Навігаційні властивості
        [ForeignKey("CreatedBy")]
        public virtual User Creator { get; set; }

        public virtual ICollection<Course> Courses { get; set; }
        public virtual ICollection<UserProgram> UserPrograms { get; set; }

        public Program()
        {
            Courses = new HashSet<Course>();
            UserPrograms = new HashSet<UserProgram>();
        }
    }
}

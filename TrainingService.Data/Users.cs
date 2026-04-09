using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TrainingService.Data
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [Required]
        [MaxLength(256)]
        public string PasswordHash { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Навігаційні властивості
        public virtual ICollection<UserRole> UserRoles { get; set; }
        public virtual ICollection<Program> CreatedPrograms { get; set; }
        public virtual ICollection<Course> TrainedCourses { get; set; } // Курси де тренер
        public virtual ICollection<Course> CreatedCourses { get; set; } // Курси які створив
        public virtual ICollection<UserProgram> UserPrograms { get; set; }
        public virtual ICollection<UserCourse> UserCourses { get; set; }
        public virtual ICollection<Progress> Progresses { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }
        public virtual ICollection<Certificate> Certificates { get; set; }
        public virtual ICollection<OperationLog> OperationLogs { get; set; }

        public User()
        {
            UserRoles = new HashSet<UserRole>();
            CreatedPrograms = new HashSet<Program>();
            TrainedCourses = new HashSet<Course>();
            CreatedCourses = new HashSet<Course>();
            UserPrograms = new HashSet<UserProgram>();
            UserCourses = new HashSet<UserCourse>();
            Progresses = new HashSet<Progress>();
            TestResults = new HashSet<TestResult>();
            Certificates = new HashSet<Certificate>();
            OperationLogs = new HashSet<OperationLog>();
        }
    }
}

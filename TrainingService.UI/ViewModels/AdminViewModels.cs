using System;

namespace TrainingService.UI.ViewModels
{
    public class UserViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string RolesText { get; set; }
    }

    public class CourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string ProgramName { get; set; }
        public string TrainerName { get; set; }
        public int Duration { get; set; }
        public string Status { get; set; }
        public bool IsActive { get; set; }
    }


    public class ProgramViewModel
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public int CoursesCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Модель для логів
    public class LogViewModel
    {
        public int LogId { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserName { get; set; }
        public string OperationType { get; set; }
        public string Description { get; set; }
    }
}
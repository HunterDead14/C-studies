using System;
using System.Windows; // Потрібно для Visibility

namespace TrainingService.UI.ViewModels
{
    public class CourseCatalogViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string TrainerName { get; set; }
        public string ProgramName { get; set; }
        public int? ProgramId { get; set; }
        public int Duration { get; set; }
        public bool CanEnroll { get; set; }
        public string ButtonText { get; set; }
        public string ButtonBackground { get; set; }
    }

    public class MyCourseViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int ProgressPercentage { get; set; }
        public int CompletedMaterials { get; set; }
        public int TotalMaterials { get; set; }
        public Visibility CertificateVisibility { get; set; }
    }

    public class MaterialViewModel
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; }
        public string MaterialType { get; set; }
        public string Content { get; set; }
        public string FilePath { get; set; }
        public string VideoUrl { get; set; }
        public bool IsCompleted { get; set; }
        public string IsCompletedSymbol { get; set; }
        public string IsCompletedColor { get; set; }
    }

    public class AnswerViewModel
    {
        public int AnswerId { get; set; }
        public string AnswerText { get; set; }
    }

    public class MyProgramProgressViewModel
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; }
        public int TotalCoursesCount { get; set; }
        public int CompletedCoursesCount { get; set; }
        public int TotalProgress { get; set; }
    }
}
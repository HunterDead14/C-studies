using System;
using System.Collections.Generic;

namespace TrainingService.UI.ViewModels
{
    public class TempQuestionModel
    {
        public Guid TempId { get; set; } = Guid.NewGuid();
        public string QuestionText { get; set; }
        public string QuestionType { get; set; }
        public List<TempAnswerModel> Answers { get; set; } = new List<TempAnswerModel>();

        public string TypeInfo => QuestionType == "Single" ? "Один вибір" : (QuestionType == "Multi" ? "Кілька виборів" : "Текст");
        public string AnswersCountInfo => QuestionType == "Text" ? "" : $"Варіантів: {Answers.Count}";
    }

    public class TempAnswerModel
    {
        public string AnswerText { get; set; }
        public bool IsCorrect { get; set; }
        public string IsCorrectSymbol => IsCorrect ? "✅" : "⭕";
        public string Color => IsCorrect ? "Green" : "Gray";
    }

    public class StudentWorkViewModel
    {
        public int ResultId { get; set; }
        public string StudentName { get; set; }
        public string TestName { get; set; }
        public string DateInfo { get; set; }
        public string ScoreInfo { get; set; }
    }
}
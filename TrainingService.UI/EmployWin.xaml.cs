using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using TrainingService.Data;
using TraningService.Repositories.Rep;
using TrainingService.UI.ViewModels;
using TrainigService.Servies.Service;

namespace TrainingService.UI.Views
{
    public partial class EmployWin : Window
    {
        // Прапорець для контролю закриття
        private bool _isLogout = false;

        private Dictionary<int, string> _userTextAnswers = new Dictionary<int, string>();
        private Dictionary<int, List<int>> _userMultiAnswers = new Dictionary<int, List<int>>();
        private readonly int _currentUserId;
        private readonly AuthService _authService;
        private readonly AppDbContext _dbContext;

        private readonly CourseRepository _courseRepo;
        private readonly UserCourseRepository _userCourseRepo;
        private readonly CourseMaterialRepository _materialRepo;
        private readonly ProgressRepository _progressRepo;
        private readonly TestRepository _testRepo;
        private readonly TestResultRepository _testResultRepo;
        private readonly UserAnswerRepository _userAnswerRepo;
        private readonly QuestionRepository _questionRepo;
        private readonly OperationLogRepository _logRepo;
        private readonly ProgramRepository _programRepo;

        private int? _currentCourseId = null;
        private int? _currentMaterialId = null;
        private string _currentFilePath = null;
        private List<CourseCatalogViewModel> _allCatalogCourses;

        private int? _currentTestId = null;
        private List<Question> _currentTestQuestions = null;
        private int _currentQuestionIndex = 0;
        private Dictionary<int, int> _userTestAnswers = new Dictionary<int, int>();

        public EmployWin(int userId, AuthService authService)
        {
            InitializeComponent();

            _currentUserId = userId;
            _authService = authService;
            _dbContext = new AppDbContext();

            _courseRepo = new CourseRepository(_dbContext);
            _userCourseRepo = new UserCourseRepository(_dbContext);
            _materialRepo = new CourseMaterialRepository(_dbContext);
            _progressRepo = new ProgressRepository(_dbContext);
            _testRepo = new TestRepository(_dbContext);
            _testResultRepo = new TestResultRepository(_dbContext);
            _userAnswerRepo = new UserAnswerRepository(_dbContext);
            _questionRepo = new QuestionRepository(_dbContext);
            _logRepo = new OperationLogRepository(_dbContext);
            _programRepo = new ProgramRepository(_dbContext);

            _userTestAnswers.Clear();
            _userMultiAnswers.Clear();
            _userTextAnswers.Clear();

            LoadCurrentUserInfo();
            LoadCatalog();
            LoadProgramsList();
            LoadProgramsFilter();
            CheckAdditionalRoles();
        }

        // --- ЛОГІКА ЗАКРИТТЯ ВІКНА ---
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (!_isLogout)
            {
                Application.Current.Shutdown();
            }
        }
        // -----------------------------

        private void LoadCurrentUserInfo()
        {
            var userRepo = new UserRepository(_dbContext);
            var user = userRepo.GetById(_currentUserId);
            if (user != null) UserNameText.Text = user.FullName;
        }

        private void CheckAdditionalRoles()
        {
            var userRepo = new UserRepository(_dbContext);
            var roles = userRepo.GetUserRoles(_currentUserId);
            bool isTrainer = roles.Any(r => r.RoleId == 2 || r.RoleName == "Тренер");

            if (isTrainer && BtnSwitchToTrainer != null)
            {
                BtnSwitchToTrainer.Visibility = Visibility.Visible;
            }
        }

        private void BtnSwitchToTrainer_Click(object sender, RoutedEventArgs e)
        {
            _isLogout = true;
            var trainerWin = new TrainerWin(_currentUserId, _authService);
            trainerWin.Show();
            this.Close();
        }

        private void LoadProgramsList()
        {
            var programs = _programRepo.GetActive();
            var progViewModels = programs.Select(p => new ProgramViewModel
            {
                ProgramId = p.ProgramId,
                ProgramName = p.ProgramName,
                Description = p.Description,
                Duration = p.Duration,
                CoursesCount = p.Courses?.Count(c => c.Status == "Published") ?? 0
            }).ToList();

            if (ProgramsItemsControl != null)
                ProgramsItemsControl.ItemsSource = progViewModels;
        }

        private void BtnOpenProgram_Click(object sender, RoutedEventArgs e)
        {
            int programId = (int)((Button)sender).Tag;
            BtnCatalog_Click(BtnCatalog, null);
            CmbProgramFilter.SelectedValue = programId;
        }

        private void BtnEnrollProgram_Click(object sender, RoutedEventArgs e)
        {
            int programId = (int)((Button)sender).Tag;
            var coursesInProgram = _dbContext.Courses
                .Where(c => c.ProgramId == programId && c.Status == "Published")
                .ToList();

            if (!coursesInProgram.Any())
            {
                MessageBox.Show("У цій програмі поки немає доступних курсів.");
                return;
            }

            int enrolledCount = 0;

            foreach (var course in coursesInProgram)
            {
                bool isAlreadyEnrolled = _userCourseRepo.IsEnrolled(_currentUserId, course.CourseId);
                if (!isAlreadyEnrolled)
                {
                    _userCourseRepo.Add(new UserCourse
                    {
                        UserId = _currentUserId,
                        CourseId = course.CourseId,
                        EnrolledAt = DateTime.Now,
                        Status = "InProgress",
                        Progress = 0
                    });
                    enrolledCount++;
                }
            }

            var existingUserProgram = _dbContext.UserPrograms
                .FirstOrDefault(up => up.UserId == _currentUserId && up.ProgramId == programId);

            if (existingUserProgram == null)
            {
                var newUserProgram = new UserProgram
                {
                    UserId = _currentUserId,
                    ProgramId = programId,
                    EnrolledAt = DateTime.Now,
                    Status = "InProgress",
                    CompletedAt = null
                };

                _dbContext.UserPrograms.Add(newUserProgram);
                _dbContext.SaveChanges();
            }

            if (enrolledCount > 0)
            {
                LogOperation("ProgramEnroll", $"Program ID: {programId}, Added: {enrolledCount}");
                MessageBox.Show($"Ви успішно записались на програму!\nДодано нових курсів: {enrolledCount}",
                                "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadCatalog();
            }
            else
            {
                MessageBox.Show("Ви вже записані на всі курси цієї програми!", "Інфо", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LoadProgramsFilter()
        {
            var programs = _programRepo.GetActive();
            programs.Insert(0, new TrainingService.Data.Program { ProgramId = 0, ProgramName = "Всі програми" });
            CmbProgramFilter.ItemsSource = programs;
            CmbProgramFilter.SelectedIndex = 0;
        }

        private void LoadCatalog()
        {
            var courses = _courseRepo.GetByStatus("Published");

            _allCatalogCourses = courses.Select(c =>
            {
                bool isEnrolled = _userCourseRepo.IsEnrolled(_currentUserId, c.CourseId);
                return new CourseCatalogViewModel
                {
                    CourseId = c.CourseId,
                    CourseName = c.CourseName,
                    Description = c.Description,
                    TrainerName = c.Trainer?.FullName ?? "Не призначено",
                    ProgramName = c.Program?.ProgramName ?? "Без програми",
                    ProgramId = c.ProgramId,
                    Duration = c.Duration,
                    CanEnroll = !isEnrolled,
                    ButtonText = isEnrolled ? "Вже записані" : "Записатись",
                    ButtonBackground = isEnrolled ? "#9E9E9E" : "#4CAF50"
                };
            }).ToList();

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (CatalogItemsControl == null || _allCatalogCourses == null) return;

            var filtered = _allCatalogCourses.AsEnumerable();

            string searchText = SearchCatalogTextBox.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(searchText) && searchText != "пошук курсів...")
            {
                filtered = filtered.Where(c => c.CourseName.ToLower().Contains(searchText));
            }

            if (CmbProgramFilter.SelectedValue != null && (int)CmbProgramFilter.SelectedValue != 0)
            {
                int progId = (int)CmbProgramFilter.SelectedValue;
                filtered = filtered.Where(c => c.ProgramId == progId);
            }

            CatalogItemsControl.ItemsSource = filtered.ToList();
        }

        private void SearchCatalog_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CmbProgramFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void BtnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            SearchCatalogTextBox.Text = "Пошук курсів...";
            SearchCatalogTextBox.Foreground = Brushes.Gray;
            CmbProgramFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void BtnEnrollCourse_Click(object sender, RoutedEventArgs e)
        {
            int courseId = (int)((Button)sender).Tag;
            if (MessageBox.Show("Записатись на цей курс?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _userCourseRepo.Add(new UserCourse
                {
                    UserId = _currentUserId,
                    CourseId = courseId,
                    EnrolledAt = DateTime.Now,
                    Status = "InProgress",
                    Progress = 0
                });
                LogOperation("CourseEnrolled", $"Course ID: {courseId}");
                MessageBox.Show("Ви успішно записались!");
                LoadCatalog();
            }
        }

        private void LoadMyCourses()
        {
            if (MyProgramsLevel == null) return;

            MyProgramsLevel.Visibility = Visibility.Visible;
            MyProgramCoursesLevel.Visibility = Visibility.Collapsed;

            var userCourses = _userCourseRepo.GetByUser(_currentUserId);

            var programGroups = userCourses
                .Where(uc => uc.Course.ProgramId != null)
                .GroupBy(uc => uc.Course.Program)
                .Select(g =>
                {
                    int totalCourses = g.Count();
                    int completedCourses = g.Count(uc => uc.Status == "Completed");

                    double avgProgress = g.Average(uc =>
                    {
                        int total = _progressRepo.GetTotalMaterialsCount(uc.CourseId);
                        int completed = _progressRepo.GetCompletedCount(_currentUserId, uc.CourseId);
                        return total > 0 ? (completed * 100.0 / total) : 0;
                    });

                    return new MyProgramProgressViewModel
                    {
                        ProgramId = g.Key.ProgramId,
                        ProgramName = g.Key.ProgramName,
                        TotalCoursesCount = totalCourses,
                        CompletedCoursesCount = completedCourses,
                        TotalProgress = (int)avgProgress
                    };
                }).ToList();

            if (MyProgramsItemsControl != null)
                MyProgramsItemsControl.ItemsSource = programGroups;

            var otherCourses = userCourses
                .Where(uc => uc.Course.ProgramId == null)
                .Select(uc => CreateMyCourseViewModel(uc))
                .ToList();

            if (otherCourses.Any())
            {
                OtherCoursesTitle.Visibility = Visibility.Visible;
                MyOtherCoursesItemsControl.Visibility = Visibility.Visible;
                MyOtherCoursesItemsControl.ItemsSource = otherCourses;
            }
            else
            {
                OtherCoursesTitle.Visibility = Visibility.Collapsed;
                MyOtherCoursesItemsControl.Visibility = Visibility.Collapsed;
            }
        }

        private MyCourseViewModel CreateMyCourseViewModel(UserCourse uc)
        {
            int total = _progressRepo.GetTotalMaterialsCount(uc.CourseId);
            int completed = _progressRepo.GetCompletedCount(_currentUserId, uc.CourseId);
            int percent = total > 0 ? (completed * 100 / total) : 0;

            bool isExamPassed = true;
            var test = _dbContext.Tests.FirstOrDefault(t => t.CourseId == uc.CourseId);

            if (test != null)
            {
                bool passed = _dbContext.TestResults.Any(tr => tr.UserId == _currentUserId && tr.TestId == test.TestId && tr.IsPassed);
                if (!passed)
                {
                    isExamPassed = false;
                }
            }

            return new MyCourseViewModel
            {
                CourseId = uc.CourseId,
                CourseName = uc.Course.CourseName,
                ProgressPercentage = percent,
                CompletedMaterials = completed,
                TotalMaterials = total,
                CertificateVisibility = (percent == 100 && isExamPassed) ? Visibility.Visible : Visibility.Collapsed
            };
        }

        private void BtnOpenMyProgram_Click(object sender, RoutedEventArgs e)
        {
            int programId = (int)((Button)sender).Tag;

            var userCourses = _userCourseRepo.GetByUser(_currentUserId)
                .Where(uc => uc.Course.ProgramId == programId)
                .Select(uc => CreateMyCourseViewModel(uc))
                .ToList();

            MyCoursesInsideProgramItemsControl.ItemsSource = userCourses;

            MyProgramsLevel.Visibility = Visibility.Collapsed;
            MyProgramCoursesLevel.Visibility = Visibility.Visible;
        }

        private void BtnBackToPrograms_Click(object sender, RoutedEventArgs e)
        {
            MyProgramsLevel.Visibility = Visibility.Visible;
            MyProgramCoursesLevel.Visibility = Visibility.Collapsed;
            LoadMyCourses();
        }

        private void BtnContinueCourse_Click(object sender, RoutedEventArgs e)
        {
            int courseId = (int)((Button)sender).Tag;
            OpenCourseContent(courseId);
        }

        private void UpdateCourseProgress()
        {
            if (_currentCourseId == null) return;
            int total = _progressRepo.GetTotalMaterialsCount(_currentCourseId.Value);
            int completed = _progressRepo.GetCompletedCount(_currentUserId, _currentCourseId.Value);
            int percent = total > 0 ? (completed * 100 / total) : 0;

            var uc = _userCourseRepo.GetByCourseAndUser(_currentUserId, _currentCourseId.Value);
            if (uc != null)
            {
                uc.Progress = percent;
                if (percent == 100 && uc.Status != "Completed")
                {
                    uc.Status = "Completed";
                    uc.CompletedAt = DateTime.Now;
                    LogOperation("CourseCompleted", $"Course ID: {_currentCourseId}");
                }
                _userCourseRepo.Update(uc);
            }
        }

        private void OpenCourseContent(int courseId)
        {
            _currentCourseId = courseId;
            var course = _courseRepo.GetById(courseId);
            if (course != null)
            {
                ModalCourseTitle.Text = course.CourseName;
                var materials = _materialRepo.GetByCourse(courseId);

                var materialViewModels = materials.Select(m =>
                {
                    var progress = _progressRepo.GetByUserAndMaterial(_currentUserId, m.MaterialId);
                    bool isCompleted = progress != null && progress.IsCompleted;
                    return new MaterialViewModel
                    {
                        MaterialId = m.MaterialId,
                        MaterialName = m.MaterialName,
                        MaterialType = m.MaterialType,
                        Content = m.Content ?? "",
                        FilePath = m.FilePath ?? "",
                        VideoUrl = m.VideoUrl ?? "",
                        IsCompleted = isCompleted,
                        IsCompletedSymbol = isCompleted ? "✓" : "○",
                        IsCompletedColor = isCompleted ? "#4CAF50" : "#9E9E9E"
                    };
                }).ToList();

                var tests = _testRepo.GetByCourse(courseId);
                if (tests.Any())
                {
                    var test = tests.First();
                    materialViewModels.Add(new MaterialViewModel
                    {
                        MaterialId = -1,
                        MaterialName = $"📝 ТЕСТ: {test.TestName}",
                        MaterialType = "Test",
                        Content = $"TestId:{test.TestId}",
                        IsCompleted = false,
                        IsCompletedSymbol = "📝",
                        IsCompletedColor = "#FF9800"
                    });
                }

                MaterialsListBox.ItemsSource = materialViewModels;
                ModalCourseContentOverlay.Visibility = Visibility.Visible;
            }
        }

        private void MaterialsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsListBox.SelectedItem is MaterialViewModel material)
            {
                _currentMaterialId = material.MaterialId;
                _currentFilePath = null;
                MaterialTitleText.Text = material.MaterialName;

                switch (material.MaterialType)
                {
                    case "Test":
                        int testId = int.Parse(material.Content.Replace("TestId:", ""));
                        ShowTestContent(testId);
                        return;
                    case "Text":
                        MaterialContentText.Text = material.Content;
                        MaterialContentText.Visibility = Visibility.Visible;
                        BtnOpenFile.Visibility = Visibility.Collapsed;
                        break;
                    case "File":
                        _currentFilePath = material.FilePath;
                        MaterialContentText.Text = $"Файл: {Path.GetFileName(material.FilePath)}\nНатисніть кнопку нижче.";
                        MaterialContentText.Visibility = Visibility.Visible;
                        BtnOpenFile.Visibility = Visibility.Visible;
                        BtnOpenFile.Content = "Відкрити файл";
                        BtnOpenFile.Tag = null;
                        break;
                    case "Video":
                        MaterialContentText.Text = "Натисніть кнопку, щоб переглянути відео.";
                        MaterialContentText.Visibility = Visibility.Visible;
                        BtnOpenFile.Content = "▶ Відкрити відео";
                        BtnOpenFile.Visibility = Visibility.Visible;
                        BtnOpenFile.Tag = material.VideoUrl;
                        break;
                }

                BtnMarkCompleted.Visibility = material.IsCompleted ? Visibility.Collapsed : Visibility.Visible;
                BtnMarkCompleted.Content = "Позначити як вивчене";
                BtnMarkCompleted.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#4CAF50"));
                BtnMarkCompleted.Tag = null;
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            if (BtnOpenFile.Content.ToString().Contains("відео"))
            {
                string url = BtnOpenFile.Tag?.ToString();
                if (!string.IsNullOrEmpty(url)) Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                return;
            }
            if (!string.IsNullOrEmpty(_currentFilePath) && File.Exists(_currentFilePath))
            {
                try { Process.Start(new ProcessStartInfo(_currentFilePath) { UseShellExecute = true }); }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
            else MessageBox.Show("Файл не знайдено!");
        }

        private void BtnMarkCompleted_Click(object sender, RoutedEventArgs e)
        {
            if (BtnMarkCompleted.Content.ToString() == "Почати тест")
            {
                StartTest((int)BtnMarkCompleted.Tag);
                return;
            }
            if (_currentMaterialId == null) return;

            var progress = _progressRepo.GetByUserAndMaterial(_currentUserId, _currentMaterialId.Value);
            if (progress == null) _progressRepo.Add(new Progress { UserId = _currentUserId, MaterialId = _currentMaterialId.Value, IsCompleted = true, CompletedAt = DateTime.Now });
            else
            {
                progress.IsCompleted = true;
                _progressRepo.Update(progress);
            }

            LogOperation("MaterialCompleted", $"ID: {_currentMaterialId}");
            UpdateCourseProgress();
            MessageBox.Show("Матеріал пройдено!");
            if (_currentCourseId != null) OpenCourseContent(_currentCourseId.Value);
        }

        private void ShowTestContent(int testId)
        {
            BtnOpenFile.Visibility = Visibility.Collapsed;

            var test = _testRepo.GetById(testId);
            if (test == null) return;
            int attempts = _testResultRepo.GetAttemptCount(_currentUserId, testId);

            if (attempts >= test.MaxAttempts)
            {
                MaterialContentText.Text = $"Ви використали всі спроби ({test.MaxAttempts}).";
                MaterialContentText.Visibility = Visibility.Visible;
                BtnMarkCompleted.Visibility = Visibility.Collapsed;
                return;
            }

            MaterialContentText.Text = $"ТЕСТ: {test.TestName}\nПрохідний бал: {test.PassScore}%\nСпроба {attempts + 1} з {test.MaxAttempts}";
            MaterialContentText.Visibility = Visibility.Visible;
            BtnMarkCompleted.Content = "Почати тест";
            BtnMarkCompleted.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF9800"));
            BtnMarkCompleted.Visibility = Visibility.Visible;
            BtnMarkCompleted.Tag = testId;
        }

        private void StartTest(int testId)
        {
            var test = _testRepo.GetById(testId);
            var questions = _questionRepo.GetByTest(testId);
            if (!questions.Any()) { MessageBox.Show("У тесті немає питань!"); return; }

            _currentTestId = testId;
            _currentTestQuestions = questions;
            _currentQuestionIndex = 0;
            _userTestAnswers.Clear();

            TestTakingTitle.Text = test.TestName;
            ShowQuestion();
            ModalCourseContentOverlay.Visibility = Visibility.Collapsed;
            ModalTestTakingOverlay.Visibility = Visibility.Visible;
        }

        private void ShowQuestion()
        {
            if (_currentTestQuestions == null || _currentQuestionIndex >= _currentTestQuestions.Count) return;

            var q = _currentTestQuestions[_currentQuestionIndex];
            TestTakingProgress.Text = $"Питання {_currentQuestionIndex + 1} з {_currentTestQuestions.Count} (Тип: {GetTypeName(q.QuestionType)})";
            QuestionText.Text = q.QuestionText;

            SingleChoiceContainer.Visibility = Visibility.Collapsed;
            MultiChoiceContainer.Visibility = Visibility.Collapsed;
            TextAnswerContainer.Visibility = Visibility.Collapsed;
            TxtUserAnswer.Text = "";

            var answers = q.Answers.Select(a => new AnswerViewModel { AnswerId = a.AnswerId, AnswerText = a.AnswerText }).ToList();

            if (q.QuestionType == "Multi")
            {
                MultiChoiceContainer.Visibility = Visibility.Visible;
                MultiChoiceContainer.ItemsSource = answers;
            }
            else if (q.QuestionType == "Text")
            {
                TextAnswerContainer.Visibility = Visibility.Visible;
            }
            else
            {
                SingleChoiceContainer.Visibility = Visibility.Visible;
                SingleChoiceContainer.ItemsSource = answers;
            }

            BtnNextQuestion.Content = (_currentQuestionIndex == _currentTestQuestions.Count - 1) ? "Завершити тест" : "Далі";
        }

        private string GetTypeName(string type)
        {
            if (type == "Multi") return "Кілька відповідей";
            if (type == "Text") return "Відкрита відповідь";
            return "Одна відповідь";
        }

        private void BtnNextQuestion_Click(object sender, RoutedEventArgs e)
        {
            var q = _currentTestQuestions[_currentQuestionIndex];
            bool isAnswered = false;

            if (q.QuestionType == "Text")
            {
                string textAns = TxtUserAnswer.Text.Trim();
                if (!string.IsNullOrEmpty(textAns))
                {
                    _userTextAnswers[q.QuestionId] = textAns;
                    isAnswered = true;
                }
            }
            else if (q.QuestionType == "Multi")
            {
                var selectedIds = new List<int>();
                foreach (var item in MultiChoiceContainer.Items)
                {
                    var container = MultiChoiceContainer.ItemContainerGenerator.ContainerFromItem(item) as DependencyObject;
                    var chk = FindVisualChild<CheckBox>(container);
                    if (chk != null && chk.IsChecked == true) selectedIds.Add((int)chk.Tag);
                }

                if (selectedIds.Any())
                {
                    _userMultiAnswers[q.QuestionId] = selectedIds;
                    isAnswered = true;
                }
            }
            else
            {
                foreach (var item in SingleChoiceContainer.Items)
                {
                    var container = SingleChoiceContainer.ItemContainerGenerator.ContainerFromItem(item) as DependencyObject;
                    var radio = FindVisualChild<RadioButton>(container);
                    if (radio != null && radio.IsChecked == true)
                    {
                        _userTestAnswers[q.QuestionId] = (int)radio.Tag;
                        isAnswered = true;
                        break;
                    }
                }
            }

            if (!isAnswered)
            {
                MessageBox.Show("Будь ласка, дайте відповідь на питання!");
                return;
            }

            _currentQuestionIndex++;
            if (_currentQuestionIndex < _currentTestQuestions.Count) ShowQuestion();
            else FinishTest();
        }

        private void FinishTest()
        {
            var test = _testRepo.GetById(_currentTestId.Value);
            int score = 0;
            int maxScore = _currentTestQuestions.Sum(q => q.Points);
            var userAnswersToSave = new List<UserAnswer>();

            foreach (var q in _currentTestQuestions)
            {
                bool isCorrect = false;
                string answerText = "";
                int? answerId = null;

                if (q.QuestionType == "Text")
                {
                    if (_userTextAnswers.ContainsKey(q.QuestionId))
                    {
                        answerText = _userTextAnswers[q.QuestionId];
                    }
                    userAnswersToSave.Add(new UserAnswer
                    {
                        QuestionId = q.QuestionId,
                        AnswerText = answerText ?? "",
                        IsCorrect = false
                    });
                }
                else if (q.QuestionType == "Multi")
                {
                    if (_userMultiAnswers.ContainsKey(q.QuestionId))
                    {
                        var userSelectedIds = _userMultiAnswers[q.QuestionId];
                        var correctIds = q.Answers.Where(a => a.IsCorrect).Select(a => a.AnswerId).ToList();
                        bool allCorrect = !correctIds.Except(userSelectedIds).Any() && !userSelectedIds.Except(correctIds).Any();

                        if (allCorrect) score += q.Points;

                        foreach (var id in userSelectedIds)
                        {
                            userAnswersToSave.Add(new UserAnswer
                            {
                                QuestionId = q.QuestionId,
                                AnswerId = id,
                                IsCorrect = allCorrect,
                                AnswerText = ""
                            });
                        }
                    }
                }
                else
                {
                    if (_userTestAnswers.ContainsKey(q.QuestionId))
                    {
                        answerId = _userTestAnswers[q.QuestionId];
                        var selectedAns = q.Answers.FirstOrDefault(a => a.AnswerId == answerId);
                        if (selectedAns != null && selectedAns.IsCorrect)
                        {
                            score += q.Points;
                            isCorrect = true;
                        }
                        userAnswersToSave.Add(new UserAnswer
                        {
                            QuestionId = q.QuestionId,
                            AnswerId = answerId,
                            IsCorrect = isCorrect,
                            AnswerText = ""
                        });
                    }
                }
            }

            var result = new TestResult
            {
                UserId = _currentUserId,
                TestId = test.TestId,
                Score = score,
                MaxScore = maxScore,
                Percentage = maxScore > 0 ? (decimal)score / maxScore * 100 : 0,
                AttemptNumber = _testResultRepo.GetAttemptCount(_currentUserId, test.TestId) + 1,
                CompletedAt = DateTime.Now
            };
            result.IsPassed = result.Percentage >= test.PassScore;

            _testResultRepo.Add(result);

            foreach (var ua in userAnswersToSave)
            {
                ua.ResultId = result.ResultId;
                _userAnswerRepo.Add(ua);
            }

            ModalTestTakingOverlay.Visibility = Visibility.Collapsed;
            string msg = $"Тест завершено!\nРезультат: {result.Percentage:F1}%";
            if (_userTextAnswers.Any()) msg += "\n(Текстові відповіді потребують перевірки тренером)";

            MessageBox.Show(msg);
            UpdateCourseProgress();
            if (_currentCourseId != null) OpenCourseContent(_currentCourseId.Value);
        }

        private void BtnGetCertificate_Click(object sender, RoutedEventArgs e)
        {
            int courseId = (int)((Button)sender).Tag;
            var course = _courseRepo.GetById(courseId);
            var user = new UserRepository(_dbContext).GetById(_currentUserId);

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "HTML Certificate (*.html)|*.html",
                FileName = $"Certificate_{user.FullName}_{course.CourseName}.html"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string html = $@"<html><body style='text-align:center; padding:50px; font-family:serif; background:#f0f0f0;'><div style='border:10px solid #3F51B5; padding:50px; background:white; width:800px; margin:0 auto;'><h1>СЕРТИФІКАТ</h1><h2>про завершення курсу</h2><p>Видано:</p><h2 style='border-bottom:2px solid black; display:inline-block;'>{user.FullName}</h2><p>Курс:</p><h2 style='color:#3F51B5;'>{course.CourseName}</h2><p>Дата: {DateTime.Now:dd.MM.yyyy}</p></div></body></html>";
                File.WriteAllText(saveFileDialog.FileName, html, Encoding.UTF8);

                try
                {
                    var newCert = new Certificate
                    {
                        UserId = _currentUserId,
                        CourseId = courseId,
                        IssuedAt = DateTime.Now,
                        FilePath = saveFileDialog.FileName
                    };

                    _dbContext.Certificates.Add(newCert);
                    _dbContext.SaveChanges();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка збереження сертифікату в БД: " + ex.Message);
                }

                MessageBox.Show("Сертифікат збережено та зафіксовано в реєстрі!");
                Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
            }
        }

        private void LogOperation(string type, string desc) => _logRepo.Add(new OperationLog { UserId = _currentUserId, OperationType = type, Description = desc, Timestamp = DateTime.Now });

        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            if (parent == null) return null;
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result) return result;
                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null) return childOfChild;
            }
            return null;
        }

        private void SetActiveButton(Button btn)
        {
            BtnCatalog.FontWeight = FontWeights.Normal; BtnCatalog.Background = Brushes.Transparent;
            BtnMyCourses.FontWeight = FontWeights.Normal; BtnMyCourses.Background = Brushes.Transparent;
            BtnPrograms.FontWeight = FontWeights.Normal; BtnPrograms.Background = Brushes.Transparent;

            btn.FontWeight = FontWeights.Bold;
            btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#303F9F"));
        }

        private void BtnCatalog_Click(object sender, RoutedEventArgs e)
        {
            CatalogContent.Visibility = Visibility.Visible;
            MyCoursesContent.Visibility = Visibility.Collapsed;
            ProgramsListContent.Visibility = Visibility.Collapsed;
            SetActiveButton(BtnCatalog); PageTitle.Text = "Каталог курсів"; LoadCatalog();
        }

        private void BtnMyCourses_Click(object sender, RoutedEventArgs e)
        {
            CatalogContent.Visibility = Visibility.Collapsed;
            MyCoursesContent.Visibility = Visibility.Visible;
            ProgramsListContent.Visibility = Visibility.Collapsed;
            SetActiveButton(BtnMyCourses); PageTitle.Text = "Мої курси"; LoadMyCourses();
        }

        private void BtnPrograms_Click(object sender, RoutedEventArgs e)
        {
            CatalogContent.Visibility = Visibility.Collapsed;
            MyCoursesContent.Visibility = Visibility.Collapsed;
            ProgramsListContent.Visibility = Visibility.Visible;
            SetActiveButton(BtnPrograms); PageTitle.Text = "Програми навчання"; LoadProgramsList();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вийти?", "Вихід", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _isLogout = true;
                _authService.Logout(_currentUserId);
                new LoginWindow().Show();
                this.Close();
            }
        }

        private void BtnCloseModal_Click(object sender, RoutedEventArgs e) { ModalCourseContentOverlay.Visibility = Visibility.Collapsed; LoadMyCourses(); }
        private void BtnCancelTest_Click(object sender, RoutedEventArgs e) { ModalTestTakingOverlay.Visibility = Visibility.Collapsed; ModalCourseContentOverlay.Visibility = Visibility.Visible; }

        private void SearchCatalog_GotFocus(object sender, RoutedEventArgs e) { if (SearchCatalogTextBox.Text == "Пошук курсів...") { SearchCatalogTextBox.Text = ""; SearchCatalogTextBox.Foreground = Brushes.Black; } }
        private void SearchCatalog_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(SearchCatalogTextBox.Text)) { SearchCatalogTextBox.Text = "Пошук курсів..."; SearchCatalogTextBox.Foreground = Brushes.Gray; } }
    }

}
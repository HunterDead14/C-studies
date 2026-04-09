using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TrainingService.Data;
using TraningService.Repositories.Rep;
using TrainigService.Servies.Service;
using TrainingService.UI.ViewModels;

namespace TrainingService.UI.Views
{
    public partial class TrainerWin : Window
    {
        #region Fields & Services

        private readonly int _currentUserId;
        private readonly AuthService _authService;
        private AppDbContext _dbContext;

        // Repositories
        private CourseRepository _courseRepo;
        private CourseMaterialRepository _materialRepo;
        private TestRepository _testRepo;
        private QuestionRepository _questionRepo;
        private AnswerRepository _answerRepo;
        private OperationLogRepository _logRepo;

        // State Variables
        private int? _selectedCourseId = null;
        private int? _editingMaterialId = null;
        private string _selectedFilePath = null;

        // Temporary Lists for Test Constructor (Візуальний конструктор)
        private List<TempQuestionModel> _tempQuestionsList = new List<TempQuestionModel>();
        private List<TempAnswerModel> _currentDraftAnswers = new List<TempAnswerModel>();

        #endregion

        #region Initialization

        public TrainerWin(int userId, AuthService authService)
        {
            InitializeComponent();

            _currentUserId = userId;
            _authService = authService;

            // Init DB & Repos
            _dbContext = new AppDbContext();
            _courseRepo = new CourseRepository(_dbContext);
            _materialRepo = new CourseMaterialRepository(_dbContext);
            _testRepo = new TestRepository(_dbContext);
            _questionRepo = new QuestionRepository(_dbContext);
            _answerRepo = new AnswerRepository(_dbContext);
            _logRepo = new OperationLogRepository(_dbContext);

            LoadCurrentUserInfo();
            LoadMyCourses();
            CheckAdditionalRoles();
        }

        private void LoadCurrentUserInfo()
        {
            var user = _dbContext.Users.Find(_currentUserId);
            if (user != null) UserNameText.Text = user.FullName;
        }

        private void CheckAdditionalRoles()
        {
            var userRepo = new UserRepository(_dbContext);
            var roles = userRepo.GetUserRoles(_currentUserId);

            // Перевіряємо, чи є роль Співробітника/Студента
            bool isStudent = roles.Any(r => r.RoleId == 3 || r.RoleName == "Співробітник" || r.RoleName == "Student");

            if (isStudent && BtnSwitchToStudent != null)
            {
                BtnSwitchToStudent.Visibility = Visibility.Visible;
            }
        }

        private void BtnSwitchToStudent_Click(object sender, RoutedEventArgs e)
        {
            var employWin = new EmployWin(_currentUserId, _authService);
            employWin.Show();
            this.Close();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вийти з системи?", "Вихід", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _authService.Logout(_currentUserId);
                new LoginWindow().Show();
                Close();
            }
        }

        private void LogOperation(string type, string desc)
        {
            _logRepo.Add(new OperationLog
            {
                UserId = _currentUserId,
                OperationType = type,
                Description = desc,
                Timestamp = DateTime.Now
            });
        }

        #endregion

        #region Course Management

        private void LoadMyCourses()
        {
            var courses = _courseRepo.GetByTrainer(_currentUserId);
            TrainerCoursesGrid.ItemsSource = courses;
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadMyCourses();

        private void BtnCreateCourse_Click(object sender, RoutedEventArgs e)
        {
            TxtNewCourseName.Clear();
            TxtNewCourseDesc.Clear();
            TxtNewCourseDuration.Text = "0";
            CreateCourseOverlay.Visibility = Visibility.Visible;
        }

        private void BtnSubmitNewCourse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewCourseName.Text)) return;

            var newCourse = new Course
            {
                CourseName = TxtNewCourseName.Text,
                Description = TxtNewCourseDesc.Text,
                Duration = int.TryParse(TxtNewCourseDuration.Text, out int d) ? d : 0,
                TrainerId = _currentUserId,
                CreatedBy = _currentUserId,
                Status = "Draft",
                CreatedAt = DateTime.Now
            };

            _courseRepo.Add(newCourse);
            LogOperation("CreateCourse", newCourse.CourseName);

            CreateCourseOverlay.Visibility = Visibility.Collapsed;
            LoadMyCourses();
            MessageBox.Show("Курс створено! Додайте матеріали.");
        }

        private void BtnCancelCreate_Click(object sender, RoutedEventArgs e) => CreateCourseOverlay.Visibility = Visibility.Collapsed;

        private void BtnEditCourse_Click(object sender, RoutedEventArgs e)
        {
            int courseId = (int)((Button)sender).Tag;
            var course = _courseRepo.GetById(courseId);
            if (course != null)
            {
                _selectedCourseId = courseId;
                TxtEditCourseName.Text = course.CourseName;
                TxtEditCourseDesc.Text = course.Description;

                foreach (ComboBoxItem item in CmbEditStatus.Items)
                {
                    if (item.Tag.ToString() == course.Status)
                    {
                        CmbEditStatus.SelectedItem = item;
                        break;
                    }
                }
                CourseEditOverlay.Visibility = Visibility.Visible;
            }
        }

        private void BtnSaveCourseEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourseId == null) return;
            var course = _courseRepo.GetById(_selectedCourseId.Value);

            course.CourseName = TxtEditCourseName.Text;
            course.Description = TxtEditCourseDesc.Text;
            course.Status = (CmbEditStatus.SelectedItem as ComboBoxItem)?.Tag.ToString();

            _courseRepo.Update(course);
            CourseEditOverlay.Visibility = Visibility.Collapsed;
            LoadMyCourses();
        }

        private void BtnCloseCourseEdit_Click(object sender, RoutedEventArgs e) => CourseEditOverlay.Visibility = Visibility.Collapsed;

        #endregion

        #region Materials Management

        private void BtnMaterials_Click(object sender, RoutedEventArgs e)
        {
            _selectedCourseId = (int)((Button)sender).Tag;
            LoadMaterials();
            MaterialsOverlay.Visibility = Visibility.Visible;
            ClearMaterialForm();
        }

        private void LoadMaterials()
        {
            if (_selectedCourseId == null) return;
            MaterialsList.ItemsSource = _materialRepo.GetByCourse(_selectedCourseId.Value);
        }

        private void BtnSaveMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourseId == null) return;
            if (string.IsNullOrWhiteSpace(TxtMaterialName.Text))
            {
                MessageBox.Show("Введіть назву матеріалу!");
                return;
            }

            string type = (CmbMaterialType.SelectedItem as ComboBoxItem).Tag.ToString();

            CourseMaterial material;
            if (_editingMaterialId == null)
            {
                material = new CourseMaterial
                {
                    CourseId = _selectedCourseId.Value,
                    CreatedAt = DateTime.Now,
                    OrderNumber = _materialRepo.GetByCourse(_selectedCourseId.Value).Count + 1,
                    // Ініціалізуємо порожніми рядками, щоб не було NULL
                    FilePath = "",
                    VideoUrl = "",
                    Content = ""
                };
            }
            else
            {
                material = _materialRepo.GetById(_editingMaterialId.Value);
            }

            material.MaterialName = TxtMaterialName.Text;
            material.MaterialType = type;

            // Заповнення полів залежно від типу
            if (type == "Text")
            {
                material.Content = TxtMaterialContent.Text ?? "";
                material.FilePath = "";
                material.VideoUrl = "";
            }
            else if (type == "Video")
            {
                material.VideoUrl = TxtVideoUrl.Text ?? "";
                material.Content = "";
                material.FilePath = "";
            }
            else if (type == "File")
            {
                material.Content = "";
                material.VideoUrl = "";

                if (_selectedFilePath != null && File.Exists(_selectedFilePath))
                {
                    string filesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CourseFiles");
                    if (!Directory.Exists(filesDir)) Directory.CreateDirectory(filesDir);

                    string destPath = Path.Combine(filesDir, $"{DateTime.Now.Ticks}_{Path.GetFileName(_selectedFilePath)}");
                    File.Copy(_selectedFilePath, destPath, true);
                    material.FilePath = destPath;
                }

                // Гарантія, що не буде NULL
                if (material.FilePath == null) material.FilePath = "";
            }

            // Фінальна перевірка на NULL перед збереженням
            if (material.FilePath == null) material.FilePath = "";
            if (material.VideoUrl == null) material.VideoUrl = "";
            if (material.Content == null) material.Content = "";

            if (_editingMaterialId == null) _materialRepo.Add(material);
            else _materialRepo.Update(material);

            LogOperation("MaterialSaved", material.MaterialName);
            LoadMaterials();
            ClearMaterialForm();
            MessageBox.Show("Матеріал збережено!");
        }

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == true)
            {
                _selectedFilePath = dlg.FileName;
                TxtFilePath.Text = _selectedFilePath;
            }
        }

        private void BtnDeleteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (MaterialsList.SelectedItem is CourseMaterial mat)
            {
                if (MessageBox.Show("Видалити?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _materialRepo.Delete(mat.MaterialId);
                    LoadMaterials();
                }
            }
        }

        private void MaterialsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsList.SelectedItem is CourseMaterial mat)
            {
                _editingMaterialId = mat.MaterialId;
                TxtMaterialName.Text = mat.MaterialName;

                foreach (ComboBoxItem item in CmbMaterialType.Items)
                {
                    if (item.Tag.ToString() == mat.MaterialType)
                    {
                        CmbMaterialType.SelectedItem = item;
                        break;
                    }
                }

                TxtMaterialContent.Text = mat.Content;
                TxtVideoUrl.Text = mat.VideoUrl;
                TxtFilePath.Text = mat.FilePath;
                _selectedFilePath = null;
            }
        }

        private void CmbMaterialType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TextContentPanel == null) return;
            string type = (CmbMaterialType.SelectedItem as ComboBoxItem).Tag.ToString();

            TextContentPanel.Visibility = type == "Text" ? Visibility.Visible : Visibility.Collapsed;
            FileContentPanel.Visibility = type == "File" ? Visibility.Visible : Visibility.Collapsed;
            VideoContentPanel.Visibility = type == "Video" ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ClearMaterialForm()
        {
            _editingMaterialId = null;
            TxtMaterialName.Clear();
            TxtMaterialContent.Clear();
            TxtVideoUrl.Clear();
            TxtFilePath.Clear();
            _selectedFilePath = null;
            CmbMaterialType.SelectedIndex = 0;
        }

        private void BtnCloseMaterials_Click(object sender, RoutedEventArgs e) => MaterialsOverlay.Visibility = Visibility.Collapsed;

        #endregion

        #region Visual Test Constructor (ВІЗУАЛЬНИЙ КОНСТРУКТОР)

        private void BtnTests_Click(object sender, RoutedEventArgs e)
        {
            _selectedCourseId = (int)((Button)sender).Tag;
            // Очищаємо все перед новим тестом
            TxtTestName.Clear();
            TxtPassScore.Text = "70";
            TxtMaxAttempts.Text = "3";
            _tempQuestionsList.Clear();
            LstAddedQuestions.ItemsSource = null;
            ClearNewQuestionForm();

            TestsOverlay.Visibility = Visibility.Visible;
        }

        private void ClearNewQuestionForm()
        {
            TxtNewQText.Clear();
            TxtNewAnsText.Clear();
            ChkNewAnsCorrect.IsChecked = false;
            _currentDraftAnswers.Clear();
            LstDraftAnswers.ItemsSource = null;
            CmbNewQType.SelectedIndex = 0;
        }

        private void CmbNewQType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DraftAnswersPanel == null) return; // ВИПРАВЛЕНО
            var type = (CmbNewQType.SelectedItem as ComboBoxItem)?.Tag.ToString();

            // Якщо текстове питання - ховаємо панель відповідей
            if (type == "Text") DraftAnswersPanel.Visibility = Visibility.Collapsed;
            else DraftAnswersPanel.Visibility = Visibility.Visible;
        }

        private void BtnAddAnswerToDraft_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNewAnsText.Text)) return;

            _currentDraftAnswers.Add(new TempAnswerModel
            {
                AnswerText = TxtNewAnsText.Text,
                IsCorrect = ChkNewAnsCorrect.IsChecked == true
            });

            // Оновлюємо відображення списку
            LstDraftAnswers.ItemsSource = null;
            LstDraftAnswers.ItemsSource = _currentDraftAnswers;

            TxtNewAnsText.Text = "";
            ChkNewAnsCorrect.IsChecked = false;
        }

        private void BtnClearDraftAnswers_Click(object sender, RoutedEventArgs e)
        {
            _currentDraftAnswers.Clear();
            LstDraftAnswers.ItemsSource = null;
        }

        private void BtnAddQuestionToTest_Click(object sender, RoutedEventArgs e)
        {
            string qText = TxtNewQText.Text;
            if (string.IsNullOrWhiteSpace(qText))
            {
                MessageBox.Show("Введіть текст питання!");
                return;
            }

            string type = (CmbNewQType.SelectedItem as ComboBoxItem).Tag.ToString();

            // Валідація
            if (type != "Text")
            {
                if (_currentDraftAnswers.Count < 2)
                {
                    MessageBox.Show("Додайте мінімум 2 варіанти відповіді!");
                    return;
                }
                if (!_currentDraftAnswers.Any(a => a.IsCorrect) && type == "Single")
                {
                    MessageBox.Show("Має бути хоча б одна правильна відповідь (для типу Single)!");
                    return;
                }
            }

            // Додаємо в загальний список
            var newQ = new TempQuestionModel
            {
                QuestionText = qText,
                QuestionType = type,
                Answers = new List<TempAnswerModel>(_currentDraftAnswers) // Копіюємо
            };

            _tempQuestionsList.Add(newQ);

            // Оновлюємо UI списку доданих питань
            LstAddedQuestions.ItemsSource = null;
            LstAddedQuestions.ItemsSource = _tempQuestionsList;

            // Очищаємо форму
            ClearNewQuestionForm();
        }

        private void BtnRemoveQuestion_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            Guid tempId = (Guid)btn.Tag;
            var item = _tempQuestionsList.FirstOrDefault(q => q.TempId == tempId);
            if (item != null)
            {
                _tempQuestionsList.Remove(item);
                LstAddedQuestions.ItemsSource = null;
                LstAddedQuestions.ItemsSource = _tempQuestionsList;
            }
        }

        // ЗБЕРЕЖЕННЯ ТЕСТУ В БД
        private void BtnSaveTest_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCourseId == null) return;
            if (string.IsNullOrWhiteSpace(TxtTestName.Text)) { MessageBox.Show("Введіть назву тесту!"); return; }
            if (_tempQuestionsList.Count == 0) { MessageBox.Show("Додайте хоча б одне питання!"); return; }

            // 1. Створюємо Тест
            var newTest = new Tests
            {
                CourseId = _selectedCourseId.Value,
                TestName = TxtTestName.Text,
                PassScore = int.Parse(TxtPassScore.Text),
                MaxAttempts = int.Parse(TxtMaxAttempts.Text),
                TimeLimit = 0,
                CreatedAt = DateTime.Now
            };
            _testRepo.Add(newTest);

            // 2. Додаємо Питання та Відповіді
            int order = 1;
            foreach (var tempQ in _tempQuestionsList)
            {
                var dbQ = new Question
                {
                    TestId = newTest.TestId,
                    QuestionText = tempQ.QuestionText,
                    QuestionType = tempQ.QuestionType,
                    Points = 1,
                    OrderNumber = order++
                };
                _questionRepo.Add(dbQ);

                if (tempQ.QuestionType != "Text")
                {
                    foreach (var tempA in tempQ.Answers)
                    {
                        _answerRepo.Add(new Answer
                        {
                            QuestionId = dbQ.QuestionId,
                            AnswerText = tempA.AnswerText,
                            IsCorrect = tempA.IsCorrect
                        });
                    }
                }
            }

            LogOperation("TestCreated", newTest.TestName);
            MessageBox.Show("Тест успішно створено!");

            TestsOverlay.Visibility = Visibility.Collapsed;
        }

        private void BtnCloseTests_Click(object sender, RoutedEventArgs e) => TestsOverlay.Visibility = Visibility.Collapsed;

        #endregion

        #region Grading / Checking Works (ПЕРЕВІРКА РОБІТ)

        private void BtnCheckWorks_Click(object sender, RoutedEventArgs e)
        {
            int courseId = (int)((Button)sender).Tag;
            LoadStudentWorks(courseId);
            CheckWorksOverlay.Visibility = Visibility.Visible;
        }

        private void LoadStudentWorks(int courseId)
        {
            // Шукаємо тести курсу
            var courseTests = _testRepo.GetByCourse(courseId).Select(t => t.TestId).ToList();

            // Отримуємо результати (TestResults)
            var results = _dbContext.TestResults
                .Include(tr => tr.User)
                .Include(tr => tr.Test)
                .Where(tr => courseTests.Contains(tr.TestId))
                .OrderByDescending(tr => tr.CompletedAt)
                .ToList();

            var viewModels = results.Select(r => new StudentWorkViewModel
            {
                ResultId = r.ResultId,
                StudentName = r.User.FullName,
                TestName = r.Test.TestName,
                // ВИПРАВЛЕННЯ: Перевірка HasValue
                DateInfo = r.CompletedAt.HasValue ? r.CompletedAt.Value.ToString("dd.MM.yyyy HH:mm") : "Не завершено",
                ScoreInfo = $"Бал: {r.Score}/{r.MaxScore} ({r.Percentage:F0}%)"
            }).ToList();

            StudentWorksList.ItemsSource = viewModels;
            if (GradingAnswersPanel != null) GradingAnswersPanel.Children.Clear(); // ВИПРАВЛЕНО
        }

        private void StudentWorksList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentWorksList.SelectedItem is StudentWorkViewModel work)
            {
                if (GradingAnswersPanel == null) return; // ВИПРАВЛЕНО
                GradingAnswersPanel.Children.Clear();

                // Завантажуємо детальні відповіді
                var userAnswers = _dbContext.UserAnswers
                    .Include(ua => ua.Question)
                    .Where(ua => ua.ResultId == work.ResultId)
                    .ToList();

                foreach (var ans in userAnswers)
                {
                    // Питання
                    var qBlock = new TextBlock
                    {
                        Text = $"❓ {ans.Question.QuestionText}",
                        FontWeight = FontWeights.Bold,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 10, 0, 5)
                    };
                    GradingAnswersPanel.Children.Add(qBlock);

                    // Відповідь
                    string ansText = string.IsNullOrEmpty(ans.AnswerText)
                        ? (ans.AnswerId != null ? "Обрано варіант зі списку" : "(Пусто)")
                        : ans.AnswerText;

                    var aBlock = new TextBlock
                    {
                        Text = $"✏️ {ansText}",
                        Foreground = ans.IsCorrect ? Brushes.Green : Brushes.Red,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(15, 0, 0, 5)
                    };
                    GradingAnswersPanel.Children.Add(aBlock);

                    // Якщо це Текстове питання і воно ще не зараховане - показуємо кнопку
                    if (ans.Question.QuestionType == "Text" && !ans.IsCorrect)
                    {
                        var btnApprove = new Button
                        {
                            Content = "✅ Зарахувати цю відповідь",
                            Background = Brushes.Orange,
                            Foreground = Brushes.White,
                            Padding = new Thickness(10, 5, 10, 5),
                            HorizontalAlignment = HorizontalAlignment.Left,
                            Margin = new Thickness(15, 0, 0, 10),
                            Tag = ans
                        };
                        btnApprove.Click += BtnApproveAnswer_Click;
                        GradingAnswersPanel.Children.Add(btnApprove);
                    }
                }
            }
        }

        private void BtnApproveAnswer_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var ans = (UserAnswer)btn.Tag;

            // 1. Оновлюємо відповідь
            ans.IsCorrect = true;
            _dbContext.UserAnswers.Update(ans);

            // 2. Перераховуємо бал за тест
            var result = _dbContext.TestResults
                .Include(tr => tr.Test)
                .FirstOrDefault(tr => tr.ResultId == ans.ResultId);

            if (result != null)
            {
                // Додаємо бали за це питання
                result.Score += ans.Question.Points;

                // Перераховуємо %
                if (result.MaxScore > 0)
                {
                    result.Percentage = (decimal)result.Score / result.MaxScore * 100;
                }

                result.IsPassed = result.Percentage >= result.Test.PassScore;
                _dbContext.TestResults.Update(result);
            }

            _dbContext.SaveChanges();
            MessageBox.Show("Відповідь зараховано! Бал студента оновлено.");

            // Ховаємо кнопку
            btn.Visibility = Visibility.Collapsed;

            // Оновлюємо список зліва
            LoadStudentWorks(result.Test.CourseId);
        }

        private void BtnCloseCheckWorks_Click(object sender, RoutedEventArgs e) => CheckWorksOverlay.Visibility = Visibility.Collapsed;

        #endregion
    }

}
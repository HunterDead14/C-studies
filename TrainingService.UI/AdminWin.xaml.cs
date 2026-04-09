using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TrainigService.Servies.Helper;
using TrainigService.Servies.Service;
using TrainingService.Data;
using TrainingService.UI.ViewModels;
using TraningService.Repositories.Rep;

namespace TrainingService.UI.Views
{
    public partial class AdminWin : Window
    {
        private readonly int _currentUserId;
        private readonly AuthService _authService;

        // Репозиторії
        private readonly UserRepository _userRepo;
        private readonly OperationLogRepository _logRepo;
        private readonly CourseRepository _courseRepo;
        private readonly ProgramRepository _programRepo;
        private readonly AppDbContext _dbContext;

        // Змінні стану редагування
        private int? _editingUserId = null;
        private int? _editingCourseId = null;
        private int? _editingProgramId = null;

        // Списки даних для відображення
        private List<UserViewModel> _allUsers;
        private List<CourseViewModel> _allCourses;
        private List<ProgramViewModel> _allPrograms;
        private List<LogViewModel> _allLogs;

        public AdminWin(int userId, AuthService authService)
        {
            InitializeComponent();

            _currentUserId = userId;
            _authService = authService;

            // Ініціалізація БД
            _dbContext = new AppDbContext();
            _userRepo = new UserRepository(_dbContext);
            _logRepo = new OperationLogRepository(_dbContext);
            _courseRepo = new CourseRepository(_dbContext);
            _programRepo = new ProgramRepository(_dbContext);

            // Завантаження інтерфейсу
            LoadCurrentUserInfo();
            SetCurrentDate();

            // Завантаження даних
            LoadUsers();
            LoadCourses();
            LoadPrograms();
        }

        // ==========================================
        // ЗАГАЛЬНІ МЕТОДИ
        // ==========================================

        private void LoadCurrentUserInfo()
        {
            var user = _userRepo.GetById(_currentUserId);
            if (user != null)
            {
                UserNameText.Text = user.FullName;
            }
        }

        private void SetCurrentDate()
        {
            CurrentDateText.Text = DateTime.Now.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("uk-UA"));
        }

        private void LogOperation(string operationType, string description)
        {
            var log = new OperationLog
            {
                UserId = _currentUserId,
                OperationType = operationType,
                Description = description,
                Timestamp = DateTime.Now
            };
            _logRepo.Add(log);
        }

        private void ShowContent(UIElement contentToShow)
        {
            UsersContent.Visibility = Visibility.Collapsed;
            CoursesContent.Visibility = Visibility.Collapsed;
            ProgramsContent.Visibility = Visibility.Collapsed;
            LogsContent.Visibility = Visibility.Collapsed;
            ReportsContent.Visibility = Visibility.Collapsed;

            contentToShow.Visibility = Visibility.Visible;
        }

        private void SetActiveMenuButton(Button activeButton)
        {
            BtnUsers.Style = (Style)FindResource("MenuButtonStyle");
            BtnCourses.Style = (Style)FindResource("MenuButtonStyle");
            BtnPrograms.Style = (Style)FindResource("MenuButtonStyle");
            BtnLogs.Style = (Style)FindResource("MenuButtonStyle");
            BtnReports.Style = (Style)FindResource("MenuButtonStyle");

            activeButton.Style = (Style)FindResource("MenuButtonActiveStyle");
        }

        // ==========================================
        // НАВІГАЦІЯ
        // ==========================================

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            ShowContent(UsersContent);
            SetActiveMenuButton(BtnUsers);
            PageTitle.Text = "Управління користувачами";
            PageSubtitle.Text = "Додавання, редагування та видалення користувачів";
        }

        private void BtnCourses_Click(object sender, RoutedEventArgs e)
        {
            ShowContent(CoursesContent);
            SetActiveMenuButton(BtnCourses);
            PageTitle.Text = "Управління курсами";
            PageSubtitle.Text = "Створення, модерація та редагування курсів";
            LoadCourses();
        }

        private void BtnPrograms_Click(object sender, RoutedEventArgs e)
        {
            ShowContent(ProgramsContent);
            SetActiveMenuButton(BtnPrograms);
            PageTitle.Text = "Управління програмами";
            PageSubtitle.Text = "Налаштування навчальних програм";
            LoadPrograms();
        }

        private void BtnLogs_Click(object sender, RoutedEventArgs e)
        {
            ShowContent(LogsContent);
            SetActiveMenuButton(BtnLogs);
            PageTitle.Text = "Журнал операцій";
            PageSubtitle.Text = "Історія дій користувачів";
            LoadLogs();
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            ShowContent(ReportsContent);
            SetActiveMenuButton(BtnReports);
            PageTitle.Text = "Звіти";
            PageSubtitle.Text = "Аналітика та експорт даних";
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Ви впевнені, що хочете вийти?", "Вихід", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _authService.Logout(_currentUserId);
                new LoginWindow().Show();
                this.Close();
            }
        }

        // ==========================================
        // 1. КОРИСТУВАЧІ
        // ==========================================

        private void LoadUsers()
        {
            var users = _userRepo.GetAll().Where(u => u.IsActive).ToList();
            _allUsers = users.Select(u => new UserViewModel
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                RolesText = string.Join(", ", u.UserRoles.Select(ur => ur.Roles.RoleName))
            }).ToList();

            if (UsersDataGrid != null) UsersDataGrid.ItemsSource = _allUsers;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (UsersDataGrid == null || _allUsers == null) return;

            string searchText = SearchTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "пошук...")
            {
                UsersDataGrid.ItemsSource = _allUsers;
            }
            else
            {
                UsersDataGrid.ItemsSource = _allUsers.Where(u =>
                    u.FullName.ToLower().Contains(searchText) ||
                    u.Email.ToLower().Contains(searchText) ||
                    (u.Phone != null && u.Phone.Contains(searchText))
                ).ToList();
            }
        }

        private void BtnRefreshUsers_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
            MessageBox.Show("Список оновлено.");
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            _editingUserId = null;
            ModalTitle.Text = "Додати користувача";
            TxtFullName.Text = "";
            TxtEmail.Text = "";
            TxtPhone.Text = "";
            TxtPassword.Password = "";
            ChkAdmin.IsChecked = false;
            ChkTrainer.IsChecked = false;
            ChkEmployee.IsChecked = false;
            ChkActive.IsChecked = true;
            ModalOverlay.Visibility = Visibility.Visible;
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            int id = (int)btn.Tag;
            _editingUserId = id;

            var user = _userRepo.GetById(id);
            if (user != null)
            {
                ModalTitle.Text = "Редагувати користувача";
                TxtFullName.Text = user.FullName;
                TxtEmail.Text = user.Email;
                TxtPhone.Text = user.Phone;
                TxtPassword.Password = "";
                ChkActive.IsChecked = user.IsActive;

                var roles = _userRepo.GetUserRoles(id);
                ChkAdmin.IsChecked = roles.Any(r => r.RoleName == "Адміністратор");
                ChkTrainer.IsChecked = roles.Any(r => r.RoleName == "Тренер");
                ChkEmployee.IsChecked = roles.Any(r => r.RoleName == "Співробітник");

                ModalOverlay.Visibility = Visibility.Visible;
            }
        }

        private void BtnSaveUser_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Заповніть ПІБ та Email.");
                return;
            }

            try
            {
                if (_editingUserId == null) // СТВОРЕННЯ
                {
                    if (_userRepo.EmailExists(TxtEmail.Text))
                    {
                        MessageBox.Show("Такий Email вже існує.");
                        return;
                    }

                    var newUser = new User
                    {
                        FullName = TxtFullName.Text,
                        Email = TxtEmail.Text,
                        Phone = TxtPhone.Text,
                        IsActive = ChkActive.IsChecked ?? true,
                        CreatedAt = DateTime.Now,
                        PasswordHash = PasswordHasher.Hash(string.IsNullOrEmpty(TxtPassword.Password) ? "123456" : TxtPassword.Password)
                    };
                    _userRepo.Add(newUser);

                    if (ChkAdmin.IsChecked == true) _userRepo.AddRole(newUser.UserId, 1);
                    if (ChkTrainer.IsChecked == true) _userRepo.AddRole(newUser.UserId, 2);
                    if (ChkEmployee.IsChecked == true) _userRepo.AddRole(newUser.UserId, 3);

                    LogOperation("UserCreated", $"Створено: {newUser.Email}");
                }
                else // РЕДАГУВАННЯ
                {
                    var user = _userRepo.GetById(_editingUserId.Value);
                    user.FullName = TxtFullName.Text;
                    user.Email = TxtEmail.Text;
                    user.Phone = TxtPhone.Text;
                    user.IsActive = ChkActive.IsChecked ?? true;
                    if (!string.IsNullOrEmpty(TxtPassword.Password))
                        user.PasswordHash = PasswordHasher.Hash(TxtPassword.Password);

                    _userRepo.Update(user);

                    // Оновлення ролей
                    var currentRoles = _userRepo.GetUserRoles(user.UserId);
                    foreach (var r in currentRoles) _userRepo.RemoveRole(user.UserId, r.RoleId);

                    if (ChkAdmin.IsChecked == true) _userRepo.AddRole(user.UserId, 1);
                    if (ChkTrainer.IsChecked == true) _userRepo.AddRole(user.UserId, 2);
                    if (ChkEmployee.IsChecked == true) _userRepo.AddRole(user.UserId, 3);

                    LogOperation("UserUpdated", $"Оновлено: {user.Email}");
                }

                ModalOverlay.Visibility = Visibility.Collapsed;
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Видалити користувача?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                var btn = sender as Button;
                int id = (int)btn.Tag;
                if (id == _currentUserId)
                {
                    MessageBox.Show("Не можна видалити себе.");
                    return;
                }

                _userRepo.Delete(id);
                LogOperation("UserDeleted", $"ID: {id}");
                LoadUsers();
            }
        }

        private void BtnCancelModal_Click(object sender, RoutedEventArgs e) => ModalOverlay.Visibility = Visibility.Collapsed;

        // ==========================================
        // 2. КУРСИ
        // ==========================================

        private void LoadCourses()
        {
            // Завантажуємо всі активні курси
            var courses = _courseRepo.GetAll().Where(c => c.IsActive).ToList();
            _allCourses = courses.Select(c => new CourseViewModel
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                Description = c.Description,
                ProgramName = c.Program?.ProgramName ?? "-",
                TrainerName = c.Trainer?.FullName ?? "-",
                Duration = c.Duration,
                Status = c.Status,
                IsActive = c.IsActive
            }).ToList();

            if (CoursesDataGrid != null) CoursesDataGrid.ItemsSource = _allCourses;
        }

        private void SearchCoursesTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CoursesDataGrid == null || _allCourses == null) return;

            string txt = SearchCoursesTextBox.Text.ToLower();
            if (string.IsNullOrWhiteSpace(txt) || txt == "пошук курсів...")
            {
                CoursesDataGrid.ItemsSource = _allCourses;
            }
            else
            {
                CoursesDataGrid.ItemsSource = _allCourses.Where(c => c.CourseName.ToLower().Contains(txt)).ToList();
            }
        }

        private void BtnRefreshCourses_Click(object sender, RoutedEventArgs e) => LoadCourses();

        private void BtnAddCourse_Click(object sender, RoutedEventArgs e)
        {
            _editingCourseId = null;
            ModalCourseTitle.Text = "Додати курс";
            TxtCourseName.Text = "";
            TxtCourseDescription.Text = "";
            TxtCourseDuration.Text = "0";
            CmbCourseStatus.SelectedIndex = 0;
            ChkCourseActive.IsChecked = true;

            LoadProgramsComboBox();
            LoadTrainersComboBox();
            ModalCourseOverlay.Visibility = Visibility.Visible;
        }

        private void BtnEditCourse_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            _editingCourseId = id;
            var c = _courseRepo.GetById(id);
            if (c != null)
            {
                ModalCourseTitle.Text = "Редагувати курс";
                TxtCourseName.Text = c.CourseName;
                TxtCourseDescription.Text = c.Description;
                TxtCourseDuration.Text = c.Duration.ToString();
                ChkCourseActive.IsChecked = c.IsActive;

                LoadProgramsComboBox();
                LoadTrainersComboBox();

                CmbProgram.SelectedValue = c.ProgramId;
                CmbTrainer.SelectedValue = c.TrainerId;

                foreach (ComboBoxItem item in CmbCourseStatus.Items)
                {
                    if (item.Tag.ToString() == c.Status) CmbCourseStatus.SelectedItem = item;
                }

                ModalCourseOverlay.Visibility = Visibility.Visible;
            }
        }

        private void BtnSaveCourse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtCourseName.Text)) return;
            int.TryParse(TxtCourseDuration.Text, out int duration);
            string status = (CmbCourseStatus.SelectedItem as ComboBoxItem)?.Tag.ToString() ?? "Draft";

            try
            {
                if (_editingCourseId == null)
                {
                    var newCourse = new Course
                    {
                        CourseName = TxtCourseName.Text,
                        Description = TxtCourseDescription.Text,
                        Duration = duration,
                        Status = status,
                        IsActive = ChkCourseActive.IsChecked ?? true,
                        ProgramId = (int?)CmbProgram.SelectedValue,
                        TrainerId = (int)CmbTrainer.SelectedValue,
                        CreatedBy = _currentUserId,
                        CreatedAt = DateTime.Now
                    };
                    _courseRepo.Add(newCourse);
                    LogOperation("CourseCreated", newCourse.CourseName);
                }
                else
                {
                    var c = _courseRepo.GetById(_editingCourseId.Value);
                    c.CourseName = TxtCourseName.Text;
                    c.Description = TxtCourseDescription.Text;
                    c.Duration = duration;
                    c.Status = status;
                    c.IsActive = ChkCourseActive.IsChecked ?? true;
                    c.ProgramId = (int?)CmbProgram.SelectedValue;
                    c.TrainerId = (int)CmbTrainer.SelectedValue;
                    _courseRepo.Update(c);
                    LogOperation("CourseUpdated", c.CourseName);
                }
                ModalCourseOverlay.Visibility = Visibility.Collapsed;
                LoadCourses();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnDeleteCourse_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Видалити курс?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = (int)((Button)sender).Tag;
                _courseRepo.Delete(id);
                LogOperation("CourseDeleted", $"ID: {id}");
                LoadCourses();
            }
        }

        // МОДЕРАЦІЯ
        private void BtnApproveCourse_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var c = _courseRepo.GetById(id);
            if (c != null)
            {
                c.Status = "Published";
                _courseRepo.Update(c);
                LogOperation("CourseApproved", c.CourseName);
                LoadCourses();
                MessageBox.Show("Курс схвалено і опубліковано.");
            }
        }

        private void BtnRejectCourse_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var c = _courseRepo.GetById(id);
            if (c != null)
            {
                c.Status = "Rejected"; // Або "Draft"
                _courseRepo.Update(c);
                LogOperation("CourseRejected", c.CourseName);
                LoadCourses();
                MessageBox.Show("Курс відхилено.");
            }
        }

        private void BtnCancelCourseModal_Click(object sender, RoutedEventArgs e) => ModalCourseOverlay.Visibility = Visibility.Collapsed;

        private void LoadProgramsComboBox() => CmbProgram.ItemsSource = _programRepo.GetActive();
        private void LoadTrainersComboBox() => CmbTrainer.ItemsSource = _userRepo.GetAll().Where(u => u.UserRoles.Any(ur => ur.Roles.RoleName == "Тренер")).ToList();

        // ==========================================
        // 3. ПРОГРАМИ
        // ==========================================

        private void LoadPrograms()
        {
            var progs = _programRepo.GetAll().Where(p => p.IsActive).ToList();
            _allPrograms = progs.Select(p => new ProgramViewModel
            {
                ProgramId = p.ProgramId,
                ProgramName = p.ProgramName,
                Description = p.Description,
                Duration = p.Duration,
                CoursesCount = p.Courses?.Count ?? 0,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            }).ToList();

            if (ProgramsDataGrid != null) ProgramsDataGrid.ItemsSource = _allPrograms;
        }

        private void BtnRefreshPrograms_Click(object sender, RoutedEventArgs e) => LoadPrograms();

        private void BtnAddProgram_Click(object sender, RoutedEventArgs e)
        {
            _editingProgramId = null;
            ModalProgramTitle.Text = "Додати програму";
            TxtProgramName.Text = "";
            TxtProgramDescription.Text = "";
            TxtProgramDuration.Text = "0";
            ChkProgramActive.IsChecked = true;
            ModalProgramOverlay.Visibility = Visibility.Visible;
        }

        private void BtnEditProgram_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            _editingProgramId = id;
            var p = _programRepo.GetById(id);
            if (p != null)
            {
                ModalProgramTitle.Text = "Редагувати програму";
                TxtProgramName.Text = p.ProgramName;
                TxtProgramDescription.Text = p.Description;
                TxtProgramDuration.Text = p.Duration.ToString();
                ChkProgramActive.IsChecked = p.IsActive;
                ModalProgramOverlay.Visibility = Visibility.Visible;
            }
        }

        private void BtnSaveProgram_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtProgramName.Text)) return;
            int.TryParse(TxtProgramDuration.Text, out int duration);

            try
            {
                if (_editingProgramId == null)
                {
                    var newProg = new Program
                    {
                        ProgramName = TxtProgramName.Text,
                        Description = TxtProgramDescription.Text,
                        Duration = duration,
                        IsActive = ChkProgramActive.IsChecked ?? true,
                        CreatedAt = DateTime.Now,
                        CreatedBy = _currentUserId
                    };
                    _programRepo.Add(newProg);
                    LogOperation("ProgramCreated", newProg.ProgramName);
                }
                else
                {
                    var p = _programRepo.GetById(_editingProgramId.Value);
                    p.ProgramName = TxtProgramName.Text;
                    p.Description = TxtProgramDescription.Text;
                    p.Duration = duration;
                    p.IsActive = ChkProgramActive.IsChecked ?? true;
                    _programRepo.Update(p);
                    LogOperation("ProgramUpdated", p.ProgramName);
                }
                ModalProgramOverlay.Visibility = Visibility.Collapsed;
                LoadPrograms();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnDeleteProgram_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Видалити програму?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                int id = (int)((Button)sender).Tag;
                _programRepo.Delete(id);
                LogOperation("ProgramDeleted", $"ID: {id}");
                LoadPrograms();
            }
        }

        private void BtnCancelProgramModal_Click(object sender, RoutedEventArgs e) => ModalProgramOverlay.Visibility = Visibility.Collapsed;

        // ==========================================
        // 4. ЖУРНАЛ ОПЕРАЦІЙ
        // ==========================================

        private void LoadLogs()
        {
            var logs = _logRepo.GetAll();
            _allLogs = logs.Select(l => new LogViewModel
            {
                LogId = l.LogId,
                Timestamp = l.Timestamp,
                UserName = l.User != null ? $"{l.User.FullName} ({l.User.Email})" : (l.UserId.HasValue ? $"ID: {l.UserId}" : "Система"),
                OperationType = l.OperationType,
                Description = l.Description
            }).ToList();

            ApplyLogFilter();
        }

        private void ApplyLogFilter()
        {
            if (_allLogs == null) return;

            var filtered = _allLogs.AsEnumerable();

            if (DpLogFrom.SelectedDate.HasValue)
                filtered = filtered.Where(l => l.Timestamp.Date >= DpLogFrom.SelectedDate.Value);

            if (DpLogTo.SelectedDate.HasValue)
                filtered = filtered.Where(l => l.Timestamp.Date <= DpLogTo.SelectedDate.Value);

            if (CmbLogType.SelectedItem is ComboBoxItem selectedItem && selectedItem.Content.ToString() != "Всі")
            {
                string type = selectedItem.Content.ToString();
                filtered = filtered.Where(l => l.OperationType == type);
            }

            LogsDataGrid.ItemsSource = filtered.OrderByDescending(l => l.Timestamp).ToList();
        }

        private void FilterLogs_Changed(object sender, SelectionChangedEventArgs e) => ApplyLogFilter();
        private void BtnRefreshLogs_Click(object sender, RoutedEventArgs e) => LoadLogs();
        private void BtnResetLogs_Click(object sender, RoutedEventArgs e)
        {
            DpLogFrom.SelectedDate = null;
            DpLogTo.SelectedDate = null;
            CmbLogType.SelectedIndex = 0;
            LoadLogs();
        }

        // ==========================================
        // 5. ЗВІТИ (EXPORT)
        // ==========================================

        private void BtnReportUsers_Click(object sender, RoutedEventArgs e)
        {
            var users = _userRepo.GetAll();
            var dataToExport = new DataTable("Users");
            dataToExport.Columns.Add("ID");
            dataToExport.Columns.Add("ПІБ");
            dataToExport.Columns.Add("Email");
            dataToExport.Columns.Add("Телефон");
            dataToExport.Columns.Add("Ролі");
            dataToExport.Columns.Add("Статус");
            dataToExport.Columns.Add("Дата реєстрації");

            foreach (var u in users)
            {
                string roles = string.Join(", ", u.UserRoles.Select(ur => ur.Roles.RoleName));
                string status = u.IsActive ? "Активний" : "Заблокований";
                dataToExport.Rows.Add(u.UserId, u.FullName, u.Email, u.Phone, roles, status, u.CreatedAt.ToString("dd.MM.yyyy"));
            }

            ExportData(dataToExport, "UsersReport");
        }

        private void BtnReportCourses_Click(object sender, RoutedEventArgs e)
        {
            // Отримуємо всі дані
            var courses = _courseRepo.GetAll(); // Переконайся, що тут завантажуються пов'язані сутності (Include)

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"Звіт_Курси_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        // ==========================================
                        // АРКУШ 1: Детальний список (те, що на скріні)
                        // ==========================================
                        var wsData = workbook.Worksheets.Add("Всі курси");

                        // Заголовки
                        wsData.Cell(1, 1).Value = "ID";
                        wsData.Cell(1, 2).Value = "Назва курсу";
                        wsData.Cell(1, 3).Value = "Програма";
                        wsData.Cell(1, 4).Value = "Тренер";
                        wsData.Cell(1, 5).Value = "Тривалість (год)";
                        wsData.Cell(1, 6).Value = "Статус";
                        wsData.Cell(1, 7).Value = "Дата створення";

                        // Стиль заголовків
                        var headerRange = wsData.Range("A1:G1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int row = 2;
                        foreach (var c in courses)
                        {
                            wsData.Cell(row, 1).Value = c.CourseId;
                            wsData.Cell(row, 2).Value = c.CourseName;
                            wsData.Cell(row, 3).Value = c.Program?.ProgramName ?? "-";
                            wsData.Cell(row, 4).Value = c.Trainer?.FullName ?? "-";
                            wsData.Cell(row, 5).Value = c.Duration;

                            // Фарбуємо статус
                            var statusCell = wsData.Cell(row, 6);
                            statusCell.Value = c.Status;
                            if (c.Status == "Published") statusCell.Style.Font.FontColor = XLColor.Green;
                            else if (c.Status == "Draft") statusCell.Style.Font.FontColor = XLColor.Orange;
                            else statusCell.Style.Font.FontColor = XLColor.Red;

                            wsData.Cell(row, 7).Value = c.CreatedAt;
                            row++;
                        }
                        wsData.Columns().AdjustToContents(); // Автоширина колонок

                        // ==========================================
                        // АРКУШ 2: Статистика (Аналітика)
                        // ==========================================
                        var wsStats = workbook.Worksheets.Add("Аналітика");

                        wsStats.Cell("A1").Value = "ЗАГАЛЬНА СТАТИСТИКА";
                        wsStats.Range("A1:B1").Merge().Style.Font.Bold = true;
                        wsStats.Range("A1:B1").Style.Font.FontSize = 14;

                        // 1. Кількість курсів по статусах
                        wsStats.Cell("A3").Value = "Статус";
                        wsStats.Cell("B3").Value = "Кількість";
                        wsStats.Range("A3:B3").Style.Font.Bold = true;
                        wsStats.Range("A3:B3").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                        var statusStats = courses.GroupBy(c => c.Status)
                                                 .Select(g => new { Status = g.Key, Count = g.Count() })
                                                 .ToList();

                        int statRow = 4;
                        foreach (var item in statusStats)
                        {
                            wsStats.Cell(statRow, 1).Value = item.Status;
                            wsStats.Cell(statRow, 2).Value = item.Count;
                            statRow++;
                        }

                        // 2. Топ тренерів (хто веде найбільше курсів)
                        statRow += 2; // Відступ
                        wsStats.Cell(statRow, 1).Value = "ТОП ТРЕНЕРІВ";
                        wsStats.Range(statRow, 1, statRow, 2).Merge().Style.Font.Bold = true;
                        statRow++;

                        var trainerStats = courses.GroupBy(c => c.Trainer?.FullName ?? "Без тренера")
                                                  .Select(g => new { Trainer = g.Key, Count = g.Count() })
                                                  .OrderByDescending(x => x.Count)
                                                  .Take(5) // Беремо топ-5
                                                  .ToList();

                        foreach (var item in trainerStats)
                        {
                            wsStats.Cell(statRow, 1).Value = item.Trainer;
                            wsStats.Cell(statRow, 2).Value = item.Count;
                            statRow++;
                        }

                        // 3. Середня тривалість курсів
                        statRow += 2;
                        double avgDuration = courses.Any() ? courses.Average(c => c.Duration) : 0;
                        wsStats.Cell(statRow, 1).Value = "Середня тривалість (год):";
                        wsStats.Cell(statRow, 1).Style.Font.Bold = true;
                        wsStats.Cell(statRow, 2).Value = Math.Round(avgDuration, 1);

                        wsStats.Columns().AdjustToContents();

                        // Збереження
                        workbook.SaveAs(saveFileDialog.FileName);
                    }

                    LogOperation("ReportGenerated", "Звіт по курсах (Excel)");
                    MessageBox.Show("Звіт успішно сформовано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Відкрити файл після створення
                    Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void BtnBackup_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Backup Files (*.bak)|*.bak",
                FileName = $"TrainingDb_Backup_{DateTime.Now:yyyyMMdd_HHmm}.bak",
                Title = "Зберегти резервну копію бази даних"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string backupPath = saveFileDialog.FileName;

                try
                {
                    // Отримуємо назву бази даних
                    var dbName = _dbContext.Database.GetDbConnection().Database;

                    // Формуємо SQL команду
                    // FORMAT - перезаписує файл, якщо він існує
                    // INIT - ініціалізує носій
                    string sqlCommand = $"BACKUP DATABASE [{dbName}] TO DISK = '{backupPath}' WITH FORMAT, INIT, NAME = 'Full Backup of {dbName}';";

                    // Виконуємо команду через EF Core
                    // УВАГА: Для цього треба додати: using Microsoft.EntityFrameworkCore;
                    _dbContext.Database.ExecuteSqlRaw(sqlCommand);

                    LogOperation("BackupCreated", $"Файл: {Path.GetFileName(backupPath)}");
                    MessageBox.Show("Резервну копію успішно створено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка створення бекапу:\n{ex.Message}\n\nПереконайтеся, що програма має права запису в обрану папку.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportData(DataTable dataTable, string defaultFileName)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV (Comma delimited) (*.csv)|*.csv",
                FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    string ext = Path.GetExtension(saveFileDialog.FileName).ToLower();

                    if (ext == ".xlsx")
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add(dataTable);
                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(saveFileDialog.FileName);
                        }
                    }
                    else if (ext == ".csv")
                    {
                        SaveToCsv(dataTable, saveFileDialog.FileName);
                    }

                    LogOperation("ReportGenerated", $"Експорт {defaultFileName} ({ext})");
                    MessageBox.Show("Звіт успішно збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                    Process.Start(new ProcessStartInfo(saveFileDialog.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка експорту: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveToCsv(DataTable dataTable, string filePath)
        {
            var sb = new StringBuilder();
            IEnumerable<string> columnNames = dataTable.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames));

            foreach (DataRow row in dataTable.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field =>
                    field.ToString().Contains(",") ? $"\"{field.ToString()}\"" : field.ToString());
                sb.AppendLine(string.Join(",", fields));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        // ==========================================
        // UI HELPERS (PLACEHOLDERS)
        // ==========================================

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Пошук...") { SearchTextBox.Text = ""; SearchTextBox.Foreground = Brushes.Black; }
        }
        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text)) { SearchTextBox.Text = "Пошук..."; SearchTextBox.Foreground = Brushes.Gray; }
        }

        private void SearchCoursesTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchCoursesTextBox.Text == "Пошук курсів...") { SearchCoursesTextBox.Text = ""; SearchCoursesTextBox.Foreground = Brushes.Black; }
        }
        private void SearchCoursesTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchCoursesTextBox.Text)) { SearchCoursesTextBox.Text = "Пошук курсів..."; SearchCoursesTextBox.Foreground = Brushes.Gray; }
        }
    }

}
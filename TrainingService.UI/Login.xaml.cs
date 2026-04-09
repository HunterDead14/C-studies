using System;
using System.Windows;
using TrainigService.Servies.Service;
using TrainingService.Data;
using TraningService.Repositories.Rep;

namespace TrainingService.UI.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();

            // Ініціалізація сервісів
            var dbContext = new AppDbContext();
            var userRepo = new UserRepository(dbContext);
            var logRepo = new OperationLogRepository(dbContext);
            _authService = new AuthService(userRepo, logRepo);
        }

        /// <summary>
        /// Обробка натискання кнопки "Увійти"
        /// </summary>
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Сховати попереднє повідомлення про помилку
            ErrorMessage.Visibility = Visibility.Collapsed;

            // Отримати дані з полів
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            // Валідація
            if (string.IsNullOrEmpty(email))
            {
                ShowError("Введіть email");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                ShowError("Введіть пароль");
                return;
            }

            // Спроба входу
            var user = _authService.Login(email, password);

            if (user == null)
            {
                ShowError("Невірний email або пароль");
                return;
            }

            // Успішний вхід - визначити роль і відкрити відповідне вікно
            OpenMainWindow(user.UserId);
        }

        /// <summary>
        /// Відкрити головне вікно залежно від ролі
        /// </summary>
        private void OpenMainWindow(int userId)
        {
            // Визначити ролі користувача
            bool isAdmin = _authService.IsAdmin(userId);
            bool isTrainer = _authService.IsTrainer(userId);
            bool isEmployee = _authService.IsEmployee(userId);

            // Пріоритет: Адмін > Тренер > Співробітник
            if (isAdmin)
            {
                // Відкрити вікно адміністратора (тут назва класу AdminWindow, перевірте, як ви назвали файл)
                var adminWin = new AdminWin(userId, _authService);
                adminWin.Show();
            }
            else if (isTrainer)
            {
                // Відкрити вікно тренера
                var trainerWindow = new TrainerWin(userId, _authService);
                trainerWindow.Show();
            }
            else if (isEmployee)
            {
                // Відкрити вікно співробітника
                var employeeWindow = new EmployWin(userId, _authService);
                employeeWindow.Show();
            }
            else
            {
                ShowError("У користувача немає жодної ролі");
                return;
            }

            // Закрити вікно входу
            this.Close();
        }

        /// <summary>
        /// Показати повідомлення про помилку
        /// </summary>
        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}
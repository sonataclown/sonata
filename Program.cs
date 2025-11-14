using PolesSUHealthManager.Data;
using PolesSUHealthManager.Forms;
using PolesSUHealthManager.Models;
using System;
using System.Windows.Forms;

namespace PolesSUHealthManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Создаем базу данных при первом запуске
            try
            {
                using (var context = new AppDbContext())
                {
                    context.Database.EnsureCreated();
                    context.SeedTestData(); // Добавляем тестовые данные только если их нет
                    Console.WriteLine("База данных готова!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подключении к базе данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Стандартная инициализация Windows Forms
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем форму авторизации
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInUser != null)
            {
                Application.Run(new ModernMainForm(loginForm.LoggedInUser));
            }
        }
    }
}
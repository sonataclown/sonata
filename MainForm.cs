using PolesSUHealthManager.Models;
using System;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class MainForm : Form
    {
        private MenuStrip menuStrip;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem студентыToolStripMenuItem;
        private ToolStripMenuItem медицинскиеДанныеToolStripMenuItem;
        private ToolStripMenuItem физподготовкаToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem системаToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem управлениеСтудентамиToolStripMenuItem;
        private ToolStripMenuItem вводМедицинскихДанныхToolStripMenuItem;
        private ToolStripMenuItem просмотрДанныхToolStripMenuItem;
        private ToolStripMenuItem моиДанныеToolStripMenuItem;
        private ToolStripMenuItem учетФизподготовкиToolStripMenuItem;
        private ToolStripMenuItem создатьОтчетToolStripMenuItem;
        private ToolStripMenuItem управлениеБэкапамиToolStripMenuItem;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;

        public User CurrentUser { get; set; }

        public MainForm(User user)
        {
            CurrentUser = user;
            InitializeComponent();
            SetupUserPermissions();
        }

        private void InitializeComponent()
        {
            this.menuStrip = new MenuStrip();
            this.файлToolStripMenuItem = new ToolStripMenuItem();
            this.студентыToolStripMenuItem = new ToolStripMenuItem();
            this.медицинскиеДанныеToolStripMenuItem = new ToolStripMenuItem();
            this.физподготовкаToolStripMenuItem = new ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new ToolStripMenuItem();
            this.системаToolStripMenuItem = new ToolStripMenuItem();
            this.справкаToolStripMenuItem = new ToolStripMenuItem();
            this.выходToolStripMenuItem = new ToolStripMenuItem();
            this.управлениеСтудентамиToolStripMenuItem = new ToolStripMenuItem();
            this.вводМедицинскихДанныхToolStripMenuItem = new ToolStripMenuItem();
            this.просмотрДанныхToolStripMenuItem = new ToolStripMenuItem();
            this.моиДанныеToolStripMenuItem = new ToolStripMenuItem();
            this.учетФизподготовкиToolStripMenuItem = new ToolStripMenuItem();
            this.создатьОтчетToolStripMenuItem = new ToolStripMenuItem();
            this.управлениеБэкапамиToolStripMenuItem = new ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new ToolStripMenuItem();

            this.SuspendLayout();
            this.Text = $"Управление здоровьем студентов ПолесГУ - {CurrentUser.Username} ({CurrentUser.Role})";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            this.menuStrip.Items.AddRange(new ToolStripItem[] {
                this.файлToolStripMenuItem,
                this.студентыToolStripMenuItem,
                this.медицинскиеДанныеToolStripMenuItem,
                this.физподготовкаToolStripMenuItem,
                this.отчетыToolStripMenuItem,
                this.системаToolStripMenuItem,
                this.справкаToolStripMenuItem
            });

            this.файлToolStripMenuItem.Text = "Файл";
            this.файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.выходToolStripMenuItem
            });

            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new EventHandler(this.выходToolStripMenuItem_Click);

            this.студентыToolStripMenuItem.Text = "Студенты";
            this.студентыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.управлениеСтудентамиToolStripMenuItem
            });

            this.управлениеСтудентамиToolStripMenuItem.Text = "Управление студентами";
            this.управлениеСтудентамиToolStripMenuItem.Click += new EventHandler(this.управлениеСтудентамиToolStripMenuItem_Click);

            this.медицинскиеДанныеToolStripMenuItem.Text = "Медицинские данные";
            this.медицинскиеДанныеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.вводМедицинскихДанныхToolStripMenuItem,
                this.просмотрДанныхToolStripMenuItem,
                this.моиДанныеToolStripMenuItem
            });

            this.вводМедицинскихДанныхToolStripMenuItem.Text = "Ввод медицинских данных";
            this.вводМедицинскихДанныхToolStripMenuItem.Click += new EventHandler(this.вводМедицинскихДанныхToolStripMenuItem_Click);

            this.просмотрДанныхToolStripMenuItem.Text = "Просмотр данных";
            this.просмотрДанныхToolStripMenuItem.Click += new EventHandler(this.просмотрДанныхToolStripMenuItem_Click);

            this.моиДанныеToolStripMenuItem.Text = "Мои данные";
            this.моиДанныеToolStripMenuItem.Click += new EventHandler(this.моиДанныеToolStripMenuItem_Click);

            this.физподготовкаToolStripMenuItem.Text = "Физподготовка";
            this.физподготовкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.учетФизподготовкиToolStripMenuItem
            });

            this.учетФизподготовкиToolStripMenuItem.Text = "Учет физподготовки";
            this.учетФизподготовкиToolStripMenuItem.Click += new EventHandler(this.учетФизподготовкиToolStripMenuItem_Click);

            this.отчетыToolStripMenuItem.Text = "Отчеты";
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.создатьОтчетToolStripMenuItem
            });

            this.создатьОтчетToolStripMenuItem.Text = "Создать отчет";
            this.создатьОтчетToolStripMenuItem.Click += new EventHandler(this.создатьОтчетToolStripMenuItem_Click);

            this.системаToolStripMenuItem.Text = "Система";
            this.системаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.управлениеБэкапамиToolStripMenuItem
            });

            this.управлениеБэкапамиToolStripMenuItem.Text = "Управление бэкапами";
            this.управлениеБэкапамиToolStripMenuItem.Click += new EventHandler(this.управлениеБэкапамиToolStripMenuItem_Click);

            this.справкаToolStripMenuItem.Text = "Справка";
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                this.оПрограммеToolStripMenuItem
            });

            this.оПрограммеToolStripMenuItem.Text = "О программе";
            this.оПрограммеToolStripMenuItem.Click += new EventHandler(this.оПрограммеToolStripMenuItem_Click);

            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupUserPermissions()
        {
            switch (CurrentUser.Role)
            {
                case "Student":
                    управлениеСтудентамиToolStripMenuItem.Enabled = false;
                    вводМедицинскихДанныхToolStripMenuItem.Enabled = false;
                    просмотрДанныхToolStripMenuItem.Enabled = false;
                    учетФизподготовкиToolStripMenuItem.Enabled = false;
                    создатьОтчетToolStripMenuItem.Enabled = false;
                    управлениеБэкапамиToolStripMenuItem.Enabled = false;
                    моиДанныеToolStripMenuItem.Enabled = true;
                    break;
                case "Doctor":
                    управлениеСтудентамиToolStripMenuItem.Enabled = false;
                    моиДанныеToolStripMenuItem.Enabled = false;
                    управлениеБэкапамиToolStripMenuItem.Enabled = false;
                    break;
                case "Admin":
                    моиДанныеToolStripMenuItem.Enabled = false;
                    break;
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void управлениеСтудентамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var studentsForm = new StudentsForm();
            studentsForm.ShowDialog();
        }

        private void вводМедицинскихДанныхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var healthForm = new HealthRecordsForm();
            healthForm.ShowDialog();
        }

        private void просмотрДанныхToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var healthForm = new HealthRecordsForm();
            healthForm.ShowDialog();
        }

        private void моиДанныеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var studentForm = new StudentViewForm(CurrentUser);
            studentForm.ShowDialog();
        }

        private void учетФизподготовкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var fitnessForm = new FitnessRecordsForm();
            fitnessForm.ShowDialog();
        }

        private void создатьОтчетToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void управлениеБэкапамиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var backupForm = new BackupForm();
            backupForm.ShowDialog();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }
    }
}
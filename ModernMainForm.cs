using Microsoft.EntityFrameworkCore;
using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using PolesSUHealthManager.Themes;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class ModernMainForm : Form
    {
        private Panel panelSidebar;
        private Panel panelHeader;
        private Panel panelContent;
        private Label labelWelcome;
        private Label labelRole;
        private Button[] menuButtons;
        private PictureBox pictureBoxAvatar;
        private Button buttonLogout;

        public User CurrentUser { get; set; }

        public ModernMainForm(User user)
        {
            CurrentUser = user;
            InitializeComponent();
            ApplyTheme();
            SetupMenu();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new Panel();
            this.panelHeader = new Panel();
            this.panelContent = new Panel();
            this.labelWelcome = new Label();
            this.labelRole = new Label();
            this.pictureBoxAvatar = new PictureBox();
            this.buttonLogout = new Button();

            this.SuspendLayout();
            this.Text = "Управление здоровьем студентов ПолесГУ";
            this.Size = new System.Drawing.Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ThemeColors.BackgroundColor;

            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Size = new System.Drawing.Size(250, 700);
            this.panelSidebar.BackColor = Color.White;

            this.panelHeader.Location = new System.Drawing.Point(250, 0);
            this.panelHeader.Size = new System.Drawing.Size(950, 80);
            this.panelHeader.BackColor = Color.White;

            this.panelContent.Location = new System.Drawing.Point(250, 80);
            this.panelContent.Size = new System.Drawing.Size(950, 620);
            this.panelContent.BackColor = ThemeColors.BackgroundColor;

            this.pictureBoxAvatar.Location = new System.Drawing.Point(50, 30);
            this.pictureBoxAvatar.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxAvatar.Image = CreateAvatarImage();
            this.pictureBoxAvatar.SizeMode = PictureBoxSizeMode.Zoom;

            this.labelWelcome.Text = $"Добро пожаловать, {CurrentUser.Username}!";
            this.labelWelcome.Location = new System.Drawing.Point(120, 20);
            this.labelWelcome.Size = new System.Drawing.Size(400, 30);
            this.labelWelcome.Font = Fonts.HeaderFont;
            this.labelWelcome.ForeColor = ThemeColors.TextColor;

            this.labelRole.Text = $"Роль: {CurrentUser.Role}";
            this.labelRole.Location = new System.Drawing.Point(120, 50);
            this.labelRole.Size = new System.Drawing.Size(400, 20);
            this.labelRole.Font = Fonts.NormalFont;
            this.labelRole.ForeColor = ThemeColors.TextColor;

            this.buttonLogout.Text = "Выйти";
            this.buttonLogout.Location = new System.Drawing.Point(800, 25);
            this.buttonLogout.Size = new System.Drawing.Size(100, 30);
            this.buttonLogout.Font = Fonts.NormalFont;
            this.buttonLogout.FlatStyle = FlatStyle.Flat;
            this.buttonLogout.Click += (s, e) => { Application.Exit(); };
            StyleButton(buttonLogout, ThemeColors.WarningColor);

            this.panelHeader.Controls.AddRange(new Control[] {
                this.pictureBoxAvatar, this.labelWelcome, this.labelRole, this.buttonLogout
            });

            this.Controls.AddRange(new Control[] {
                this.panelSidebar, this.panelHeader, this.panelContent
            });

            this.ResumeLayout(false);
        }

        private void ApplyTheme()
        {
            panelSidebar.Paint += (sender, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panelSidebar.ClientRectangle,
                    ThemeColors.PrimaryGradient[0],
                    ThemeColors.PrimaryGradient[1],
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelSidebar.ClientRectangle);
                }
            };
        }

        private void SetupMenu()
        {
            string[][] menuItems = CurrentUser.Role switch
            {
                "Admin" => new[] {
                    new[] { "📊", "Дашборд" },
                    new[] { "👥", "Управление студентами" },
                    new[] { "🏥", "Медицинские данные" },
                    new[] { "💪", "Физподготовка" },
                    new[] { "📈", "Отчеты" },
                    new[] { "💾", "Бэкапы" },
                    new[] { "❌", "Выход" }
                },
                "Doctor" => new[] {
                    new[] { "📊", "Дашборд" },
                    new[] { "🏥", "Медицинские данные" },
                    new[] { "💪", "Физподготовка" },
                    new[] { "📈", "Отчеты" },
                    new[] { "💾", "Бэкапы" },
                    new[] { "❌", "Выход" }
                },
                "Student" => new[] {
                    new[] { "📊", "Дашборд" },
                    new[] { "👤", "Мои данные" },
                    new[] { "💪", "Моя физподготовка" },
                    new[] { "❌", "Выход" }
                },
                _ => new[] { new[] { "❌", "Выход" } }
            };

            menuButtons = new Button[menuItems.Length];

            for (int i = 0; i < menuItems.Length; i++)
            {
                menuButtons[i] = new Button
                {
                    Text = $"  {menuItems[i][0]}  {menuItems[i][1]}",
                    Location = new Point(25, 120 + i * 60),
                    Size = new Size(200, 50),
                    Font = Fonts.HeaderFont,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Tag = menuItems[i][1]
                };

                menuButtons[i].FlatAppearance.BorderSize = 0;
                menuButtons[i].FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
                menuButtons[i].Cursor = Cursors.Hand;
                menuButtons[i].Click += MenuButton_Click;

                panelSidebar.Controls.Add(menuButtons[i]);
            }
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            string menuItem = button.Tag.ToString();

            foreach (var btn in menuButtons)
            {
                btn.BackColor = Color.Transparent;
                btn.Font = Fonts.HeaderFont;
            }

            button.BackColor = Color.FromArgb(80, 255, 255, 255);
            button.Font = new Font(Fonts.HeaderFont, FontStyle.Bold);

            switch (menuItem)
            {
                case "Дашборд":
                    ShowDashboard();
                    break;
                case "Управление студентами":
                    ShowFormInPanel(new StudentsForm());
                    break;
                case "Медицинские данные":
                    ShowFormInPanel(new HealthRecordsForm());
                    break;
                case "Физподготовка":
                case "Моя физподготовка":
                    ShowFormInPanel(new FitnessRecordsForm());
                    break;
                case "Мои данные":
                    ShowFormInPanel(new StudentViewForm(CurrentUser));
                    break;
                case "Отчеты":
                    ShowFormInPanel(new ReportsForm());
                    break;
                case "Бэкапы":
                    ShowFormInPanel(new BackupForm());
                    break;
                case "Выход":
                    Application.Exit();
                    break;
            }
        }

        private void ShowDashboard()
        {
            panelContent.Controls.Clear();

            var dashboardPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = ThemeColors.BackgroundColor
            };

            var labelTitle = new Label
            {
                Text = CurrentUser.Role == "Student" ? "👋 Мой профиль" : "📊 Обзор системы",
                Location = new Point(20, 20),
                Size = new Size(400, 40),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeColors.TextColor
            };

            dashboardPanel.Controls.Add(labelTitle);

            if (CurrentUser.Role == "Student")
            {
                ShowStudentDashboard(dashboardPanel);
            }
            else
            {
                ShowAdminDoctorDashboard(dashboardPanel);
            }

            panelContent.Controls.Add(dashboardPanel);
        }

        private void ShowStudentDashboard(Panel dashboardPanel)
        {
            using (var context = new Data.AppDbContext())
            {
                var student = context.Students
                    .Include(s => s.HealthRecords)
                    .Include(s => s.FitnessRecords)
                    .FirstOrDefault(s => s.StudentId == CurrentUser.StudentId);

                if (student != null)
                {
                    int yPos = 80;

                    var studentInfo = new[]
                    {
                        $"ФИО: {student.LastName} {student.FirstName}",
                        $"Группа: {student.GroupName}",
                        $"Факультет: {student.Faculty}",
                        $"Дата рождения: {student.DateOfBirth:dd.MM.yyyy}",
                        $"Возраст: {DateTime.Now.Year - student.DateOfBirth.Year} лет"
                    };

                    var studentCard = CreateDynamicInfoCard("👤 Личная информация", studentInfo, new Point(20, yPos));
                    dashboardPanel.Controls.Add(studentCard);
                    yPos += studentCard.Height + 20;

                    var records = student.HealthRecords.OrderByDescending(hr => hr.RecordDate).ToList();
                    var latestRecord = records.FirstOrDefault();

                    if (latestRecord != null)
                    {
                        var medicalInfo = new[]
                        {
                            $"Последний осмотр: {latestRecord.RecordDate:dd.MM.yyyy}",
                            $"Рост: {latestRecord.Height} см",
                            $"Вес: {latestRecord.Weight} кг",
                            $"Давление: {latestRecord.BloodPressureSystolic}/{latestRecord.BloodPressureDiastolic}",
                            $"Пульс: {latestRecord.HeartRate} уд/мин",
                            $"Группа здоровья: {latestRecord.HealthGroup ?? "Не указана"}"
                        };

                        var medicalCard = CreateDynamicInfoCard("🏥 Медицинские показатели", medicalInfo, new Point(20, yPos));
                        dashboardPanel.Controls.Add(medicalCard);
                        yPos += medicalCard.Height + 20;

                        if (latestRecord.Height > 0 && latestRecord.Weight > 0)
                        {
                            double heightInMeters = (double)latestRecord.Height / 100;
                            double bmi = Math.Round((double)latestRecord.Weight / (heightInMeters * heightInMeters), 2);
                            string bmiCategory = GetBMICategory(bmi);

                            var bmiInfo = new[]
                            {
                                $"ИМТ: {bmi}",
                                $"Категория: {bmiCategory}",
                                GetBMIRecommendation(bmi)
                            };

                            var bmiCard = CreateDynamicInfoCard("📊 Индекс массы тела", bmiInfo, new Point(20, yPos));
                            dashboardPanel.Controls.Add(bmiCard);
                            yPos += bmiCard.Height + 20;
                        }
                    }

                    var fitnessRecords = student.FitnessRecords.OrderByDescending(fr => fr.RecordDate).ToList();
                    var latestFitness = fitnessRecords.FirstOrDefault();

                    if (latestFitness != null)
                    {
                        var fitnessInfo = new List<string>
                        {
                            $"Последнее тестирование: {latestFitness.RecordDate:dd.MM.yyyy}",
                            $"Физкультурная группа: {latestFitness.FitnessGroup}"
                        };

                        if (latestFitness.Running100m.HasValue)
                            fitnessInfo.Add($"Бег 100м: {latestFitness.Running100m:F1} с");
                        if (latestFitness.PullUps.HasValue)
                            fitnessInfo.Add($"Подтягивания: {latestFitness.PullUps} раз");
                        if (latestFitness.PushUps.HasValue)
                            fitnessInfo.Add($"Отжимания: {latestFitness.PushUps} раз");
                        if (latestFitness.LongJump.HasValue)
                            fitnessInfo.Add($"Прыжок в длину: {latestFitness.LongJump:F2} м");

                        var fitnessCard = CreateDynamicInfoCard("💪 Физподготовка", fitnessInfo.ToArray(), new Point(20, yPos));
                        dashboardPanel.Controls.Add(fitnessCard);
                        yPos += fitnessCard.Height + 20;
                    }
                }
            }
        }

        private void ShowAdminDoctorDashboard(Panel dashboardPanel)
        {
            using (var context = new Data.AppDbContext())
            {
                var studentCount = context.Students.Count();
                var recordCount = context.HealthRecords.Count();
                var fitnessCount = context.FitnessRecords.Count();
                var userCount = context.Users.Count();

                int yPos = 80;

                var statsPanel = new Panel
                {
                    Location = new Point(20, yPos),
                    Size = new Size(900, 150),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                var stats = new[]
                {
                    new { Icon = "👥", Text = "Студентов", Value = studentCount, Color = ThemeColors.PrimaryColor },
                    new { Icon = "🏥", Text = "Мед. записей", Value = recordCount, Color = ThemeColors.AccentColor },
                    new { Icon = "💪", Text = "Физ. записей", Value = fitnessCount, Color = Color.FromArgb(155, 89, 182) },
                    new { Icon = "👤", Text = "Пользователей", Value = userCount, Color = ThemeColors.SecondaryColor }
                };

                for (int i = 0; i < stats.Length; i++)
                {
                    var statPanel = CreateStatCard(stats[i].Icon, stats[i].Text, stats[i].Value.ToString(), stats[i].Color, 20 + i * 220, 20);
                    statsPanel.Controls.Add(statPanel);
                }

                dashboardPanel.Controls.Add(statsPanel);
                yPos += 180;

                var actionsLabel = new Label
                {
                    Text = "🚀 Быстрые действия",
                    Location = new Point(20, yPos),
                    Size = new Size(400, 30),
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = ThemeColors.TextColor
                };
                dashboardPanel.Controls.Add(actionsLabel);

                yPos += 40;
                var actionsPanel = new Panel
                {
                    Location = new Point(20, yPos),
                    Size = new Size(900, 100),
                    BackColor = Color.Transparent
                };

                string[][] quickActions = CurrentUser.Role == "Admin" ? new[] {
                    new[] { "➕ Добавить студента", nameof(ShowStudentsForm) },
                    new[] { "🏥 Ввести мед. данные", nameof(ShowHealthForm) },
                    new[] { "💪 Учет физподготовки", nameof(ShowFitnessForm) },
                    new[] { "📊 Создать отчет", nameof(ShowReportsForm) }
                } : new[] {
                    new[] { "🏥 Ввести мед. данные", nameof(ShowHealthForm) },
                    new[] { "💪 Учет физподготовки", nameof(ShowFitnessForm) },
                    new[] { "📊 Создать отчет", nameof(ShowReportsForm) }
                };

                for (int i = 0; i < quickActions.Length; i++)
                {
                    var actionButton = new Button
                    {
                        Text = quickActions[i][0],
                        Location = new Point(i * 220, 0),
                        Size = new Size(200, 40),
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        Tag = quickActions[i][1],
                        FlatStyle = FlatStyle.Flat
                    };
                    StyleButton(actionButton, ThemeColors.SecondaryColor);
                    actionButton.Click += (s, e) =>
                    {
                        var methodName = ((Button)s).Tag.ToString();
                        GetType().GetMethod(methodName).Invoke(this, null);
                    };
                    actionsPanel.Controls.Add(actionButton);
                }

                dashboardPanel.Controls.Add(actionsPanel);
            }
        }

        private Panel CreateDynamicInfoCard(string title, string[] lines, Point location)
        {
            int lineHeight = 25;
            int padding = 20;
            int titleHeight = 35;
            int cardHeight = titleHeight + (lines.Length * lineHeight) + padding;

            var card = new Panel
            {
                Location = location,
                Size = new Size(880, cardHeight),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var titleLabel = new Label
            {
                Text = title,
                Location = new Point(10, 10),
                Size = new Size(860, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeColors.PrimaryColor
            };
            card.Controls.Add(titleLabel);

            for (int i = 0; i < lines.Length; i++)
            {
                var lineLabel = new Label
                {
                    Text = lines[i],
                    Location = new Point(20, titleHeight + i * lineHeight),
                    Size = new Size(840, lineHeight - 5),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = ThemeColors.TextColor
                };
                card.Controls.Add(lineLabel);
            }

            return card;
        }

        private Panel CreateStatCard(string icon, string text, string value, Color color, int x, int y)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 110),
                BackColor = color
            };

            var iconLabel = new Label
            {
                Text = icon,
                Location = new Point(20, 20),
                Size = new Size(40, 40),
                Font = new Font("Segoe UI", 20),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var valueLabel = new Label
            {
                Text = value,
                Location = new Point(70, 20),
                Size = new Size(110, 40),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var textLabel = new Label
            {
                Text = text,
                Location = new Point(70, 60),
                Size = new Size(110, 30),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.AddRange(new Control[] { iconLabel, valueLabel, textLabel });
            return panel;
        }

        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5) return "Недостаточный вес";
            else if (bmi < 25) return "Нормальный вес";
            else if (bmi < 30) return "Избыточный вес";
            else return "Ожирение";
        }

        private string GetBMIRecommendation(double bmi)
        {
            if (bmi < 18.5) return "Рекомендация: Увеличить калорийность питания";
            else if (bmi < 25) return "Рекомендация: Поддерживать текущий вес";
            else return "Рекомендация: Консультация врача по питанию";
        }

        public void ShowStudentsForm() => ShowFormInPanel(new StudentsForm());
        public void ShowHealthForm() => ShowFormInPanel(new HealthRecordsForm());
        public void ShowFitnessForm() => ShowFormInPanel(new FitnessRecordsForm());
        public void ShowReportsForm() => ShowFormInPanel(new ReportsForm());
        public void ShowMyDataForm() => ShowFormInPanel(new StudentViewForm(CurrentUser));

        private void ShowFormInPanel(Form form)
        {
            panelContent.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.BackColor = ThemeColors.BackgroundColor;

            panelContent.Controls.Add(form);
            form.Show();
        }

        private void StyleButton(Button button, Color backColor)
        {
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor);
            button.Cursor = Cursors.Hand;
        }

        private Image CreateAvatarImage()
        {
            Bitmap bmp = new Bitmap(60, 60);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (var brush = new SolidBrush(ThemeColors.PrimaryColor))
                    g.FillEllipse(brush, 0, 0, 60, 60);

                using (var brush = new SolidBrush(Color.White))
                {
                    string initials = GetUserInitials();
                    var font = new Font("Segoe UI", 14, FontStyle.Bold);
                    var size = g.MeasureString(initials, font);
                    g.DrawString(initials, font, brush,
                        (60 - size.Width) / 2, (60 - size.Height) / 2);
                }
            }
            return bmp;
        }

        private string GetUserInitials()
        {
            if (CurrentUser.Username.Length >= 2)
                return CurrentUser.Username.Substring(0, 2).ToUpper();
            return "US";
        }
    }
}
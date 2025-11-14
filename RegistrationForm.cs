using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using PolesSUHealthManager.Themes;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class RegistrationForm : Form
    {
        private Panel panelMain;
        private TextBoxWithBorder textBoxFirstName;
        private TextBoxWithBorder textBoxLastName;
        private TextBoxWithBorder textBoxGroup;
        private TextBoxWithBorder textBoxFaculty;
        private DateTimePicker dateTimePickerBirth;
        private TextBoxWithBorder textBoxUsername;
        private TextBoxWithBorder textBoxPassword;
        private TextBoxWithBorder textBoxConfirmPassword;
        private Button buttonRegister;
        private Button buttonCancel;
        private Label labelTitle;

        public RegistrationForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void InitializeComponent()
        {
            this.panelMain = new Panel();
            this.textBoxFirstName = new TextBoxWithBorder();
            this.textBoxLastName = new TextBoxWithBorder();
            this.textBoxGroup = new TextBoxWithBorder();
            this.textBoxFaculty = new TextBoxWithBorder();
            this.dateTimePickerBirth = new DateTimePicker();
            this.textBoxUsername = new TextBoxWithBorder();
            this.textBoxPassword = new TextBoxWithBorder();
            this.textBoxConfirmPassword = new TextBoxWithBorder();
            this.buttonRegister = new Button();
            this.buttonCancel = new Button();
            this.labelTitle = new Label();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Регистрация студента";
            this.Size = new System.Drawing.Size(500, 600);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeColors.BackgroundColor;

            // Главная панель
            this.panelMain.Location = new System.Drawing.Point(10, 10);
            this.panelMain.Size = new System.Drawing.Size(480, 580);
            this.panelMain.BackColor = Color.White;

            // Заголовок
            this.labelTitle.Text = "Регистрация студента";
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Size = new System.Drawing.Size(440, 30);
            this.labelTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            this.labelTitle.ForeColor = ThemeColors.PrimaryColor;
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            int yPos = 70;
            int labelWidth = 150;
            int controlWidth = 250;

            // Поля для студента
            AddLabelAndControl("Имя*:", ref yPos, textBoxFirstName, labelWidth, controlWidth);
            AddLabelAndControl("Фамилия*:", ref yPos, textBoxLastName, labelWidth, controlWidth);
            AddLabelAndControl("Группа*:", ref yPos, textBoxGroup, labelWidth, controlWidth);
            AddLabelAndControl("Факультет:", ref yPos, textBoxFaculty, labelWidth, controlWidth);

            // Дата рождения
            var labelBirth = new Label { Text = "Дата рождения*:", Location = new Point(20, yPos), Size = new Size(labelWidth, 25) };
            dateTimePickerBirth.Location = new Point(180, yPos);
            dateTimePickerBirth.Size = new Size(controlWidth, 25);
            dateTimePickerBirth.Format = DateTimePickerFormat.Short;
            dateTimePickerBirth.MaxDate = DateTime.Now.AddYears(-16);
            dateTimePickerBirth.MinDate = DateTime.Now.AddYears(-30);
            dateTimePickerBirth.Value = DateTime.Now.AddYears(-18);
            panelMain.Controls.Add(labelBirth);
            panelMain.Controls.Add(dateTimePickerBirth);
            yPos += 40;

            // Логин и пароль
            AddLabelAndControl("Логин*:", ref yPos, textBoxUsername, labelWidth, controlWidth);
            AddLabelAndControl("Пароль*:", ref yPos, textBoxPassword, labelWidth, controlWidth);
            textBoxPassword.PasswordChar = '●';
            AddLabelAndControl("Подтвердите пароль*:", ref yPos, textBoxConfirmPassword, labelWidth, controlWidth);
            textBoxConfirmPassword.PasswordChar = '●';

            yPos += 40;

            // Кнопки
            this.buttonRegister.Text = "Зарегистрироваться";
            this.buttonRegister.Location = new System.Drawing.Point(100, yPos);
            this.buttonRegister.Size = new System.Drawing.Size(150, 40);
            this.buttonRegister.Click += new EventHandler(this.buttonRegister_Click);

            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(260, yPos);
            this.buttonCancel.Size = new System.Drawing.Size(100, 40);
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            panelMain.Controls.AddRange(new Control[] {
                labelTitle, buttonRegister, buttonCancel
            });

            this.Controls.Add(panelMain);
            this.ResumeLayout(false);
        }

        private void AddLabelAndControl(string labelText, ref int yPos, Control control, int labelWidth, int controlWidth)
        {
            var label = new Label
            {
                Text = labelText,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeColors.TextColor
            };
            control.Location = new Point(180, yPos);
            control.Size = new Size(controlWidth, 25);
            control.Font = new Font("Segoe UI", 9);

            panelMain.Controls.Add(label);
            panelMain.Controls.Add(control);
            yPos += 40;
        }

        private void ApplyTheme()
        {
            StyleButton(buttonRegister, ThemeColors.AccentColor);
            StyleButton(buttonCancel, ThemeColors.BorderColor);
        }

        private void StyleButton(Button button, Color backColor)
        {
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                using (var context = new AppDbContext())
                {
                    // Проверяем, нет ли уже такого логина
                    if (context.Users.Any(u => u.Username == textBoxUsername.Text.Trim()))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Создаем студента
                    var student = new Student
                    {
                        FirstName = textBoxFirstName.Text.Trim(),
                        LastName = textBoxLastName.Text.Trim(),
                        GroupName = textBoxGroup.Text.Trim(),
                        Faculty = textBoxFaculty.Text.Trim(),
                        DateOfBirth = dateTimePickerBirth.Value
                    };

                    context.Students.Add(student);
                    context.SaveChanges();

                    // Создаем пользователя
                    var user = new User
                    {
                        Username = textBoxUsername.Text.Trim(),
                        PasswordHash = textBoxPassword.Text, // В реальном приложении нужно хешировать!
                        Role = "Student",
                        StudentId = student.StudentId
                    };

                    context.Users.Add(user);
                    context.SaveChanges();

                    MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти в систему.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                string.IsNullOrWhiteSpace(textBoxLastName.Text) ||
                string.IsNullOrWhiteSpace(textBoxGroup.Text) ||
                string.IsNullOrWhiteSpace(textBoxUsername.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (отмечены *)", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (textBoxPassword.Text != textBoxConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Text = "";
                textBoxConfirmPassword.Text = "";
                textBoxPassword.Focus();
                return false;
            }

            if (textBoxPassword.Text.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPassword.Focus();
                return false;
            }

            return true;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
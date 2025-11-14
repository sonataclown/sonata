using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using PolesSUHealthManager.Themes;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class LoginForm : Form
    {
        private Panel panelMain;
        private Panel panelHeader;
        private Label labelTitle;
        private Label labelSubtitle;
        private TextBoxWithBorder textBoxLogin;
        private TextBoxWithBorder textBoxPassword;
        private Button buttonLogin;
        private Button buttonCancel;
        private Button buttonRegister;
        private Label labelLogin;
        private Label labelPassword;
        private PictureBox pictureBoxIcon;

        public User? LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void InitializeComponent()
        {
            this.panelMain = new Panel();
            this.panelHeader = new Panel();
            this.labelTitle = new Label();
            this.labelSubtitle = new Label();
            this.textBoxLogin = new TextBoxWithBorder();
            this.textBoxPassword = new TextBoxWithBorder();
            this.buttonLogin = new Button();
            this.buttonCancel = new Button();
            this.buttonRegister = new Button();
            this.labelLogin = new Label();
            this.labelPassword = new Label();
            this.pictureBoxIcon = new PictureBox();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Авторизация - ПолесГУ";
            this.Size = new System.Drawing.Size(450, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeColors.BackgroundColor;

            // Главная панель
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Size = new System.Drawing.Size(450, 550);
            this.panelMain.BackColor = Color.White;

            // Верхняя панель с градиентом
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(450, 150);

            // Иконка
            this.pictureBoxIcon.Location = new System.Drawing.Point(175, 30);
            this.pictureBoxIcon.Size = new System.Drawing.Size(100, 100);
            this.pictureBoxIcon.BackColor = Color.Transparent;
            this.pictureBoxIcon.Image = CreateIconImage();
            this.pictureBoxIcon.SizeMode = PictureBoxSizeMode.Zoom;

            // Заголовок
            this.labelTitle.Text = "ПолесГУ";
            this.labelTitle.Location = new System.Drawing.Point(0, 160);
            this.labelTitle.Size = new System.Drawing.Size(450, 30);
            this.labelTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            this.labelTitle.ForeColor = ThemeColors.TextColor;
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Подзаголовок
            this.labelSubtitle.Text = "Управление здоровьем студентов";
            this.labelSubtitle.Location = new System.Drawing.Point(0, 190);
            this.labelSubtitle.Size = new System.Drawing.Size(450, 20);
            this.labelSubtitle.Font = new Font("Segoe UI", 10);
            this.labelSubtitle.ForeColor = ThemeColors.TextColor;
            this.labelSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // Поле логина
            this.labelLogin.Text = "Логин:";
            this.labelLogin.Location = new System.Drawing.Point(50, 230);
            this.labelLogin.Size = new System.Drawing.Size(350, 20);
            this.labelLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.labelLogin.ForeColor = ThemeColors.TextColor;

            this.textBoxLogin.Location = new System.Drawing.Point(50, 255);
            this.textBoxLogin.Size = new System.Drawing.Size(350, 35);
            this.textBoxLogin.Font = new Font("Segoe UI", 10);
            this.textBoxLogin.BorderColor = ThemeColors.BorderColor;

            // Поле пароля
            this.labelPassword.Text = "Пароль:";
            this.labelPassword.Location = new System.Drawing.Point(50, 300);
            this.labelPassword.Size = new System.Drawing.Size(350, 20);
            this.labelPassword.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.labelPassword.ForeColor = ThemeColors.TextColor;

            this.textBoxPassword.Location = new System.Drawing.Point(50, 325);
            this.textBoxPassword.Size = new System.Drawing.Size(350, 35);
            this.textBoxPassword.Font = new Font("Segoe UI", 10);
            this.textBoxPassword.PasswordChar = '●';
            this.textBoxPassword.BorderColor = ThemeColors.BorderColor;

            // Кнопка входа
            this.buttonLogin.Text = "Войти";
            this.buttonLogin.Location = new System.Drawing.Point(50, 380);
            this.buttonLogin.Size = new System.Drawing.Size(150, 40);
            this.buttonLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.buttonLogin.FlatStyle = FlatStyle.Flat;
            this.buttonLogin.Click += new EventHandler(this.buttonLogin_Click);

            // Кнопка отмены
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(250, 380);
            this.buttonCancel.Size = new System.Drawing.Size(150, 40);
            this.buttonCancel.Font = new Font("Segoe UI", 10);
            this.buttonCancel.FlatStyle = FlatStyle.Flat;
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // Кнопка регистрации
            this.buttonRegister.Text = "Регистрация студента";
            this.buttonRegister.Location = new System.Drawing.Point(100, 440);
            this.buttonRegister.Size = new System.Drawing.Size(250, 35);
            this.buttonRegister.Font = new Font("Segoe UI", 9);
            this.buttonRegister.FlatStyle = FlatStyle.Flat;
            this.buttonRegister.Click += new EventHandler(this.buttonRegister_Click);

            // Добавляем элементы
            this.panelHeader.Controls.Add(this.pictureBoxIcon);
            this.panelMain.Controls.AddRange(new Control[] {
                this.panelHeader,
                this.labelTitle,
                this.labelSubtitle,
                this.labelLogin,
                this.textBoxLogin,
                this.labelPassword,
                this.textBoxPassword,
                this.buttonLogin,
                this.buttonCancel,
                this.buttonRegister
            });
            this.Controls.Add(this.panelMain);

            // Обработчики событий для Enter key
            this.textBoxPassword.KeyPress += new KeyPressEventHandler(this.textBoxPassword_KeyPress);

            this.ResumeLayout(false);
        }

        private void ApplyTheme()
        {
            // Градиент для верхней панели
            panelHeader.Paint += (sender, e) =>
            {
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    panelHeader.ClientRectangle,
                    ThemeColors.PrimaryGradient[0],
                    ThemeColors.PrimaryGradient[1],
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, panelHeader.ClientRectangle);
                }
            };

            // Стили для кнопок
            StyleButton(buttonLogin, ThemeColors.AccentColor);
            StyleButton(buttonCancel, ThemeColors.BorderColor);
            StyleButton(buttonRegister, ThemeColors.SecondaryColor);

            // Стили для текстовых полей
            textBoxLogin.BorderColor = ThemeColors.BorderColor;
            textBoxPassword.BorderColor = ThemeColors.BorderColor;

            // События для изменения цвета рамки при фокусе
            textBoxLogin.Enter += (s, e) => { textBoxLogin.BorderColor = ThemeColors.PrimaryColor; };
            textBoxLogin.Leave += (s, e) => { textBoxLogin.BorderColor = ThemeColors.BorderColor; };
            textBoxPassword.Enter += (s, e) => { textBoxPassword.BorderColor = ThemeColors.PrimaryColor; };
            textBoxPassword.Leave += (s, e) => { textBoxPassword.BorderColor = ThemeColors.BorderColor; };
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

        private Image CreateIconImage()
        {
            // Создаем простую иконку программно
            Bitmap bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                // Круглый фон
                using (var brush = new SolidBrush(ThemeColors.PrimaryColor))
                    g.FillEllipse(brush, 0, 0, 80, 80);

                // Медицинская иконка (крест)
                using (var pen = new Pen(Color.White, 4))
                {
                    g.DrawLine(pen, 40, 20, 40, 60); // Вертикальная линия
                    g.DrawLine(pen, 20, 40, 60, 40); // Горизонтальная линия
                }
            }
            return bmp;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            AuthenticateUser();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            var registrationForm = new RegistrationForm();
            if (registrationForm.ShowDialog() == DialogResult.OK)
            {
                // После успешной регистрации можно показать сообщение
                MessageBox.Show("Регистрация завершена! Теперь вы можете войти в систему.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBoxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                AuthenticateUser();
                e.Handled = true;
            }
        }

        private void AuthenticateUser()
        {
            string username = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            try
            {
                using (var context = new AppDbContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Username == username);

                    if (user != null && user.PasswordHash == password) // В реальном приложении нужно хеширование!
                    {
                        // Для студентов проверяем, что профиль студента существует
                        if (user.Role == "Student" && user.StudentId.HasValue)
                        {
                            var student = context.Students.Find(user.StudentId.Value);
                            if (student == null)
                            {
                                ShowError("Профиль студента не найден. Обратитесь к администратору.");
                                return;
                            }
                        }

                        LoggedInUser = user;
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        ShowError("Неверный логин или пароль");
                        textBoxPassword.Text = "";
                        textBoxPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка авторизации",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            textBoxLogin.Focus();
        }
    }

    // Класс TextBox с цветной рамкой
    public class TextBoxWithBorder : TextBox
    {
        private Color _borderColor = ThemeColors.BorderColor;

        public Color BorderColor
        {
            get { return _borderColor; }
            set
            {
                _borderColor = value;
                this.Invalidate();
            }
        }

        public TextBoxWithBorder()
        {
            this.BorderStyle = BorderStyle.FixedSingle;
            this.BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Рисуем кастомную рамку
            using (Pen pen = new Pen(BorderColor, 1))
            {
                e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}
using PolesSUHealthManager.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class StudentEditForm : Form
    {
        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
        private TextBox textBoxGroup;
        private TextBox textBoxFaculty;
        private DateTimePicker dateTimePickerBirth;
        private Button buttonOK;
        private Button buttonCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Panel panelMain;

        public Student Student { get; private set; }

        public StudentEditForm()
        {
            Student = new Student();
            InitializeComponent();
            ApplyTheme();
        }

        public StudentEditForm(Student student)
        {
            Student = student;
            InitializeComponent();
            ApplyTheme();
            LoadStudentData();
        }

        private void InitializeComponent()
        {
            this.panelMain = new Panel();
            this.textBoxFirstName = new TextBox();
            this.textBoxLastName = new TextBox();
            this.textBoxGroup = new TextBox();
            this.textBoxFaculty = new TextBox();
            this.dateTimePickerBirth = new DateTimePicker();
            this.buttonOK = new Button();
            this.buttonCancel = new Button();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Данные студента";
            this.Size = new System.Drawing.Size(450, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Главная панель
            this.panelMain.Location = new System.Drawing.Point(10, 10);
            this.panelMain.Size = new System.Drawing.Size(410, 340);
            this.panelMain.BackColor = Color.White;

            // Метка и поле для имени
            this.label1.Text = "Имя:";
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.label1.ForeColor = Color.FromArgb(52, 73, 94);

            this.textBoxFirstName.Location = new System.Drawing.Point(120, 20);
            this.textBoxFirstName.Size = new System.Drawing.Size(250, 25);
            this.textBoxFirstName.Font = new Font("Segoe UI", 9);
            this.textBoxFirstName.BorderStyle = BorderStyle.FixedSingle;

            // Метка и поле для фамилии
            this.label2.Text = "Фамилия:";
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.label2.ForeColor = Color.FromArgb(52, 73, 94);

            this.textBoxLastName.Location = new System.Drawing.Point(120, 60);
            this.textBoxLastName.Size = new System.Drawing.Size(250, 25);
            this.textBoxLastName.Font = new Font("Segoe UI", 9);
            this.textBoxLastName.BorderStyle = BorderStyle.FixedSingle;

            // Метка и поле для группы
            this.label3.Text = "Группа:";
            this.label3.Location = new System.Drawing.Point(20, 100);
            this.label3.Size = new System.Drawing.Size(100, 20);
            this.label3.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.label3.ForeColor = Color.FromArgb(52, 73, 94);

            this.textBoxGroup.Location = new System.Drawing.Point(120, 100);
            this.textBoxGroup.Size = new System.Drawing.Size(250, 25);
            this.textBoxGroup.Font = new Font("Segoe UI", 9);
            this.textBoxGroup.BorderStyle = BorderStyle.FixedSingle;

            // Метка и поле для факультета
            this.label4.Text = "Факультет:";
            this.label4.Location = new System.Drawing.Point(20, 140);
            this.label4.Size = new System.Drawing.Size(100, 20);
            this.label4.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.label4.ForeColor = Color.FromArgb(52, 73, 94);

            this.textBoxFaculty.Location = new System.Drawing.Point(120, 140);
            this.textBoxFaculty.Size = new System.Drawing.Size(250, 25);
            this.textBoxFaculty.Font = new Font("Segoe UI", 9);
            this.textBoxFaculty.BorderStyle = BorderStyle.FixedSingle;

            // Метка и поле для даты рождения
            this.label5.Text = "Дата рождения:";
            this.label5.Location = new System.Drawing.Point(20, 180);
            this.label5.Size = new System.Drawing.Size(100, 20);
            this.label5.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.label5.ForeColor = Color.FromArgb(52, 73, 94);

            this.dateTimePickerBirth.Location = new System.Drawing.Point(120, 180);
            this.dateTimePickerBirth.Size = new System.Drawing.Size(250, 25);
            this.dateTimePickerBirth.Font = new Font("Segoe UI", 9);
            this.dateTimePickerBirth.Format = DateTimePickerFormat.Short;
            this.dateTimePickerBirth.MaxDate = DateTime.Now.AddYears(-16);
            this.dateTimePickerBirth.MinDate = DateTime.Now.AddYears(-30);
            this.dateTimePickerBirth.Value = DateTime.Now.AddYears(-18);

            // Кнопка OK
            this.buttonOK.Text = "Сохранить";
            this.buttonOK.Location = new System.Drawing.Point(120, 230);
            this.buttonOK.Size = new System.Drawing.Size(100, 35);
            this.buttonOK.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonOK.FlatStyle = FlatStyle.Flat;
            this.buttonOK.Click += new EventHandler(this.buttonOK_Click);

            // Кнопка Отмена
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(230, 230);
            this.buttonCancel.Size = new System.Drawing.Size(100, 35);
            this.buttonCancel.Font = new Font("Segoe UI", 9);
            this.buttonCancel.FlatStyle = FlatStyle.Flat;
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // Добавляем элементы на панель
            this.panelMain.Controls.AddRange(new Control[] {
                this.label1, this.textBoxFirstName,
                this.label2, this.textBoxLastName,
                this.label3, this.textBoxGroup,
                this.label4, this.textBoxFaculty,
                this.label5, this.dateTimePickerBirth,
                this.buttonOK, this.buttonCancel
            });

            // Добавляем панель на форму
            this.Controls.Add(this.panelMain);

            this.ResumeLayout(false);
        }

        private void ApplyTheme()
        {
            // Стили для кнопок
            StyleButton(buttonOK, Color.FromArgb(46, 204, 113)); // Зеленая
            StyleButton(buttonCancel, Color.FromArgb(149, 165, 166)); // Серая

            // Стили для текстовых полей
            StyleTextBox(textBoxFirstName);
            StyleTextBox(textBoxLastName);
            StyleTextBox(textBoxGroup);
            StyleTextBox(textBoxFaculty);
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

        private void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = Color.White;
            textBox.Enter += (s, e) => {
                textBox.BackColor = Color.FromArgb(240, 248, 255);
                textBox.BorderStyle = BorderStyle.FixedSingle;
            };
            textBox.Leave += (s, e) => {
                textBox.BackColor = Color.White;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            };
        }

        private void LoadStudentData()
        {
            if (Student != null)
            {
                textBoxFirstName.Text = Student.FirstName ?? "";
                textBoxLastName.Text = Student.LastName ?? "";
                textBoxGroup.Text = Student.GroupName ?? "";
                textBoxFaculty.Text = Student.Faculty ?? "";

                if (Student.DateOfBirth != default(DateTime))
                    dateTimePickerBirth.Value = Student.DateOfBirth;
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text) ||
                string.IsNullOrWhiteSpace(textBoxLastName.Text))
            {
                MessageBox.Show("Имя и фамилия обязательны для заполнения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFirstName.Focus();
                return;
            }

            // Сохраняем данные в объект Student
            Student.FirstName = textBoxFirstName.Text.Trim();
            Student.LastName = textBoxLastName.Text.Trim();
            Student.GroupName = textBoxGroup.Text.Trim();
            Student.Faculty = textBoxFaculty.Text.Trim();
            Student.DateOfBirth = dateTimePickerBirth.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Добавляем обработчик загрузки формы для автоматического фокуса
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            textBoxFirstName.Focus();
        }
    }
}
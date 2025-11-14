using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class StudentViewForm : Form
    {
        private DataGridView dataGridViewMyRecords;
        private Label labelMyInfo;
        private Button buttonRefresh;
        private Button buttonShowBMI;
        private BindingSource bindingSourceMyRecords;

        private AppDbContext _context;
        private User _currentUser;

        public StudentViewForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
            _context = new AppDbContext();
            LoadMyData();
        }

        private void InitializeComponent()
        {
            this.dataGridViewMyRecords = new DataGridView();
            this.labelMyInfo = new Label();
            this.buttonRefresh = new Button();
            this.buttonShowBMI = new Button();
            this.bindingSourceMyRecords = new BindingSource();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Мои медицинские данные";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // Информация о студенте
            this.labelMyInfo.Location = new System.Drawing.Point(20, 20);
            this.labelMyInfo.Size = new System.Drawing.Size(740, 40);
            this.labelMyInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);

            // DataGridView для моих записей
            this.dataGridViewMyRecords.Location = new System.Drawing.Point(20, 70);
            this.dataGridViewMyRecords.Size = new System.Drawing.Size(740, 300);
            this.dataGridViewMyRecords.AutoGenerateColumns = false;
            this.dataGridViewMyRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMyRecords.ReadOnly = true;

            // Настраиваем колонки
            var columns = new[]
            {
                new DataGridViewTextBoxColumn { Name = "RecordDate", HeaderText = "Дата осмотра", DataPropertyName = "RecordDate", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Height", HeaderText = "Рост (см)", DataPropertyName = "Height", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Weight", HeaderText = "Вес (кг)", DataPropertyName = "Weight", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "BloodPressure", HeaderText = "Давление", DataPropertyName = "BloodPressure", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "HeartRate", HeaderText = "Пульс", DataPropertyName = "HeartRate", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "HealthGroup", HeaderText = "Группа здоровья", DataPropertyName = "HealthGroup", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "ChronicDiseases", HeaderText = "Заболевания", DataPropertyName = "ChronicDiseases", Width = 150 }
            };

            this.dataGridViewMyRecords.Columns.AddRange(columns);
            this.dataGridViewMyRecords.DataSource = bindingSourceMyRecords;

            // Кнопка "Показать ИМТ"
            this.buttonShowBMI.Text = "Показать ИМТ";
            this.buttonShowBMI.Location = new System.Drawing.Point(20, 390);
            this.buttonShowBMI.Size = new System.Drawing.Size(120, 30);
            this.buttonShowBMI.Click += new EventHandler(this.buttonShowBMI_Click);

            // Кнопка "Обновить"
            this.buttonRefresh.Text = "Обновить";
            this.buttonRefresh.Location = new System.Drawing.Point(150, 390);
            this.buttonRefresh.Size = new System.Drawing.Size(100, 30);
            this.buttonRefresh.Click += new EventHandler(this.buttonRefresh_Click);

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                this.labelMyInfo,
                this.dataGridViewMyRecords,
                this.buttonShowBMI,
                this.buttonRefresh
            });

            this.ResumeLayout(false);
        }

        private void LoadMyData()
        {
            try
            {
                if (_currentUser.StudentId.HasValue)
                {
                    var student = _context.Students.Find(_currentUser.StudentId.Value);
                    if (student != null)
                    {
                        labelMyInfo.Text = $"Студент: {student.LastName} {student.FirstName} | Группа: {student.GroupName} | Факультет: {student.Faculty}";

                        var records = _context.HealthRecords
                            .Where(hr => hr.StudentId == _currentUser.StudentId.Value)
                            .OrderByDescending(hr => hr.RecordDate)
                            .ToList();

                        bindingSourceMyRecords.DataSource = records;
                    }
                }
                else
                {
                    labelMyInfo.Text = "Профиль студента не найден";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonShowBMI_Click(object sender, EventArgs e)
        {
            if (dataGridViewMyRecords.CurrentRow?.DataBoundItem is HealthRecord record)
            {
                if (record.Height > 0 && record.Weight > 0)
                {
                    double heightInMeters = (double)record.Height / 100;
                    double bmi = Math.Round((double)record.Weight / (heightInMeters * heightInMeters), 2);
                    string bmiCategory = GetBMICategory(bmi);

                    string message = $"Дата осмотра: {record.RecordDate:dd.MM.yyyy}\n";
                    message += $"Рост: {record.Height} см\n";
                    message += $"Вес: {record.Weight} кг\n";
                    message += $"ИМТ: {bmi}\n";
                    message += $"Категория: {bmiCategory}\n\n";

                    // Рекомендации
                    if (bmi < 18.5)
                        message += "Рекомендация: Увеличить калорийность питания";
                    else if (bmi < 25)
                        message += "Рекомендация: Поддерживать текущий вес";
                    else
                        message += "Рекомендация: Консультация врача по питанию";

                    MessageBox.Show(message, "Индекс массы тела",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Недостаточно данных для расчета ИМТ", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для расчета ИМТ", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string GetBMICategory(double bmi)
        {
            if (bmi < 16) return "Выраженный дефицит массы тела";
            else if (bmi < 18.5) return "Недостаточная масса тела";
            else if (bmi < 25) return "Нормальная масса тела";
            else if (bmi < 30) return "Избыточная масса тела";
            else if (bmi < 35) return "Ожирение 1 степени";
            else if (bmi < 40) return "Ожирение 2 степени";
            else return "Ожирение 3 степени";
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadMyData();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
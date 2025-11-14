using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class HealthRecordsForm : Form
    {
        private DataGridView dataGridViewRecords;
        private Button buttonAdd;
        private Button buttonEdit;
        private Button buttonDelete;
        private Button buttonRefresh;
        private Button buttonCalculateBMI;
        private ComboBox comboBoxGroups;
        private ComboBox comboBoxStudents;
        private Label labelGroup;
        private Label labelStudent;
        private BindingSource bindingSourceRecords;
        private Panel panelFilters;

        private AppDbContext _context;

        public HealthRecordsForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadGroups();
            LoadRecords();
        }

        private void InitializeComponent()
        {
            this.dataGridViewRecords = new DataGridView();
            this.buttonAdd = new Button();
            this.buttonEdit = new Button();
            this.buttonDelete = new Button();
            this.buttonRefresh = new Button();
            this.buttonCalculateBMI = new Button();
            this.comboBoxGroups = new ComboBox();
            this.comboBoxStudents = new ComboBox();
            this.labelGroup = new Label();
            this.labelStudent = new Label();
            this.bindingSourceRecords = new BindingSource();
            this.panelFilters = new Panel();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Медицинские записи студентов";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;

            // Панель фильтров
            this.panelFilters.Location = new System.Drawing.Point(20, 20);
            this.panelFilters.Size = new System.Drawing.Size(950, 60);
            this.panelFilters.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelFilters.BorderStyle = BorderStyle.FixedSingle;

            // Выбор группы
            this.labelGroup.Text = "Группа:";
            this.labelGroup.Location = new System.Drawing.Point(20, 20);
            this.labelGroup.Size = new System.Drawing.Size(80, 20);
            this.labelGroup.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);

            this.comboBoxGroups.Location = new System.Drawing.Point(100, 20);
            this.comboBoxGroups.Size = new System.Drawing.Size(200, 25);
            this.comboBoxGroups.Font = new System.Drawing.Font("Segoe UI", 9);
            this.comboBoxGroups.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxGroups.SelectedIndexChanged += new EventHandler(this.comboBoxGroups_SelectedIndexChanged);

            // Выбор студента
            this.labelStudent.Text = "Студент:";
            this.labelStudent.Location = new System.Drawing.Point(320, 20);
            this.labelStudent.Size = new System.Drawing.Size(80, 20);
            this.labelStudent.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);

            this.comboBoxStudents.Location = new System.Drawing.Point(400, 20);
            this.comboBoxStudents.Size = new System.Drawing.Size(300, 25);
            this.comboBoxStudents.Font = new System.Drawing.Font("Segoe UI", 9);
            this.comboBoxStudents.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxStudents.SelectedIndexChanged += new EventHandler(this.comboBoxStudents_SelectedIndexChanged);

            // Добавляем элементы на панель фильтров
            this.panelFilters.Controls.AddRange(new Control[] {
                this.labelGroup, this.comboBoxGroups,
                this.labelStudent, this.comboBoxStudents
            });

            // DataGridView для медицинских записей
            this.dataGridViewRecords.Location = new System.Drawing.Point(20, 100);
            this.dataGridViewRecords.Size = new System.Drawing.Size(950, 350);
            this.dataGridViewRecords.AutoGenerateColumns = false;
            this.dataGridViewRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRecords.ReadOnly = true;
            this.dataGridViewRecords.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewRecords.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridViewRecords.Font = new System.Drawing.Font("Segoe UI", 9);

            // Настраиваем колонки
            var columns = new[]
            {
                new DataGridViewTextBoxColumn { Name = "RecordDate", HeaderText = "Дата записи", DataPropertyName = "RecordDate", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Height", HeaderText = "Рост (см)", DataPropertyName = "Height", Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Weight", HeaderText = "Вес (кг)", DataPropertyName = "Weight", Width = 90 },
                new DataGridViewTextBoxColumn { Name = "BloodPressure", HeaderText = "Давление", DataPropertyName = "BloodPressure", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "HeartRate", HeaderText = "Пульс", DataPropertyName = "HeartRate", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "HealthGroup", HeaderText = "Группа здоровья", DataPropertyName = "HealthGroup", Width = 130 },
                new DataGridViewTextBoxColumn { Name = "ChronicDiseases", HeaderText = "Хронические заболевания", DataPropertyName = "ChronicDiseases", Width = 200 },
                new DataGridViewTextBoxColumn { Name = "Notes", HeaderText = "Примечания", DataPropertyName = "Notes", Width = 150 }
            };

            this.dataGridViewRecords.Columns.AddRange(columns);
            this.dataGridViewRecords.DataSource = bindingSourceRecords;

            // Кнопка "Добавить запись"
            this.buttonAdd.Text = "➕ Добавить запись";
            this.buttonAdd.Location = new System.Drawing.Point(20, 470);
            this.buttonAdd.Size = new System.Drawing.Size(140, 35);
            this.buttonAdd.Font = new System.Drawing.Font("Segoe UI", 9);
            this.buttonAdd.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.buttonAdd.ForeColor = System.Drawing.Color.White;
            this.buttonAdd.FlatStyle = FlatStyle.Flat;
            this.buttonAdd.FlatAppearance.BorderSize = 0;
            this.buttonAdd.Click += new EventHandler(this.buttonAdd_Click);

            // Кнопка "Редактировать"
            this.buttonEdit.Text = "✏️ Редактировать";
            this.buttonEdit.Location = new System.Drawing.Point(170, 470);
            this.buttonEdit.Size = new System.Drawing.Size(140, 35);
            this.buttonEdit.Font = new System.Drawing.Font("Segoe UI", 9);
            this.buttonEdit.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.buttonEdit.ForeColor = System.Drawing.Color.White;
            this.buttonEdit.FlatStyle = FlatStyle.Flat;
            this.buttonEdit.FlatAppearance.BorderSize = 0;
            this.buttonEdit.Click += new EventHandler(this.buttonEdit_Click);

            // Кнопка "Удалить"
            this.buttonDelete.Text = "🗑️ Удалить";
            this.buttonDelete.Location = new System.Drawing.Point(320, 470);
            this.buttonDelete.Size = new System.Drawing.Size(120, 35);
            this.buttonDelete.Font = new System.Drawing.Font("Segoe UI", 9);
            this.buttonDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.buttonDelete.ForeColor = System.Drawing.Color.White;
            this.buttonDelete.FlatStyle = FlatStyle.Flat;
            this.buttonDelete.FlatAppearance.BorderSize = 0;
            this.buttonDelete.Click += new EventHandler(this.buttonDelete_Click);

            // Кнопка "Рассчитать ИМТ"
            this.buttonCalculateBMI.Text = "📊 Рассчитать ИМТ";
            this.buttonCalculateBMI.Location = new System.Drawing.Point(450, 470);
            this.buttonCalculateBMI.Size = new System.Drawing.Size(140, 35);
            this.buttonCalculateBMI.Font = new System.Drawing.Font("Segoe UI", 9);
            this.buttonCalculateBMI.BackColor = System.Drawing.Color.FromArgb(155, 89, 182);
            this.buttonCalculateBMI.ForeColor = System.Drawing.Color.White;
            this.buttonCalculateBMI.FlatStyle = FlatStyle.Flat;
            this.buttonCalculateBMI.FlatAppearance.BorderSize = 0;
            this.buttonCalculateBMI.Click += new EventHandler(this.buttonCalculateBMI_Click);

            // Кнопка "Обновить"
            this.buttonRefresh.Text = "🔄 Обновить";
            this.buttonRefresh.Location = new System.Drawing.Point(600, 470);
            this.buttonRefresh.Size = new System.Drawing.Size(120, 35);
            this.buttonRefresh.Font = new System.Drawing.Font("Segoe UI", 9);
            this.buttonRefresh.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.buttonRefresh.ForeColor = System.Drawing.Color.White;
            this.buttonRefresh.FlatStyle = FlatStyle.Flat;
            this.buttonRefresh.FlatAppearance.BorderSize = 0;
            this.buttonRefresh.Click += new EventHandler(this.buttonRefresh_Click);

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                this.panelFilters,
                this.dataGridViewRecords,
                this.buttonAdd, this.buttonEdit, this.buttonDelete,
                this.buttonCalculateBMI, this.buttonRefresh
            });

            // Настройка стилей кнопок
            SetupButtonStyles();

            this.ResumeLayout(false);
        }

        private void SetupButtonStyles()
        {
            // Общий стиль для всех кнопок
            foreach (Button button in new[] { buttonAdd, buttonEdit, buttonDelete, buttonCalculateBMI, buttonRefresh })
            {
                button.Cursor = Cursors.Hand;
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor);
                button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor);
            }
        }

        private void LoadGroups()
        {
            try
            {
                var groups = _context.Students
                    .Where(s => !string.IsNullOrEmpty(s.GroupName))
                    .Select(s => s.GroupName)
                    .Distinct()
                    .OrderBy(g => g)
                    .ToList();

                comboBoxGroups.Items.Clear();
                comboBoxGroups.Items.Add("Все группы");
                comboBoxGroups.Items.AddRange(groups.ToArray());

                if (comboBoxGroups.Items.Count > 0)
                    comboBoxGroups.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке групп: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents(string groupName = null)
        {
            try
            {
                IQueryable<Student> query = _context.Students;

                if (!string.IsNullOrEmpty(groupName) && groupName != "Все группы")
                {
                    query = query.Where(s => s.GroupName == groupName);
                }

                var students = query
                    .OrderBy(s => s.LastName)
                    .ThenBy(s => s.FirstName)
                    .ToList();

                comboBoxStudents.DisplayMember = "FullName";
                comboBoxStudents.ValueMember = "StudentId";
                comboBoxStudents.DataSource = students;

                if (students.Any())
                {
                    comboBoxStudents.Enabled = true;
                    buttonAdd.Enabled = true;
                }
                else
                {
                    comboBoxStudents.Enabled = false;
                    buttonAdd.Enabled = false;
                    bindingSourceRecords.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке студентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRecords()
        {
            try
            {
                if (comboBoxStudents.SelectedValue is int studentId)
                {
                    var records = _context.HealthRecords
                        .Where(r => r.StudentId == studentId)
                        .OrderByDescending(r => r.RecordDate)
                        .ToList();

                    bindingSourceRecords.DataSource = records;

                    // Обновляем статус кнопок
                    bool hasRecords = records.Any();
                    buttonEdit.Enabled = hasRecords;
                    buttonDelete.Enabled = hasRecords;
                    buttonCalculateBMI.Enabled = hasRecords;
                }
                else
                {
                    bindingSourceRecords.DataSource = null;
                    buttonEdit.Enabled = false;
                    buttonDelete.Enabled = false;
                    buttonCalculateBMI.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке записей: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBoxGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedGroup = comboBoxGroups.SelectedItem?.ToString();
            LoadStudents(selectedGroup);
        }

        private void comboBoxStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecords();

            // Показываем информацию о выбранном студенте
            if (comboBoxStudents.SelectedItem is Student student)
            {
                this.Text = $"Медицинские записи - {student.FullName} ({student.GroupName})";
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxStudents.SelectedItem is Student student)
            {
                var form = new HealthRecordEditForm(student);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _context.HealthRecords.Add(form.HealthRecord);
                        _context.SaveChanges();
                        LoadRecords();
                        MessageBox.Show("Медицинская запись успешно добавлена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        string errorMessage = $"Ошибка при добавлении записи: {ex.Message}";
                        if (ex.InnerException != null)
                        {
                            errorMessage += $"\nВнутренняя ошибка: {ex.InnerException.Message}";
                        }
                        MessageBox.Show(errorMessage, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите студента для добавления записи", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecords.CurrentRow?.DataBoundItem is HealthRecord record)
            {
                var student = _context.Students.Find(record.StudentId);
                if (student != null)
                {
                    var form = new HealthRecordEditForm(student, record);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            _context.SaveChanges();
                            LoadRecords();
                            MessageBox.Show("Запись обновлена!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при обновлении записи: {ex.Message}", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecords.CurrentRow?.DataBoundItem is HealthRecord record)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить запись от {record.RecordDate:dd.MM.yyyy}?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        _context.HealthRecords.Remove(record);
                        _context.SaveChanges();
                        LoadRecords();
                        MessageBox.Show("Запись успешно удалена!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении записи: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonCalculateBMI_Click(object sender, EventArgs e)
        {
            if (dataGridViewRecords.CurrentRow?.DataBoundItem is HealthRecord record)
            {
                if (record.Height > 0 && record.Weight > 0)
                {
                    double heightInMeters = (double)record.Height / 100;
                    double bmi = Math.Round((double)record.Weight / (heightInMeters * heightInMeters), 2);

                    string bmiCategory = GetBMICategory(bmi);
                    string studentName = comboBoxStudents.Text;

                    string message = $"Студент: {studentName}\n";
                    message += $"Дата осмотра: {record.RecordDate:dd.MM.yyyy}\n";
                    message += $"Рост: {record.Height} см\n";
                    message += $"Вес: {record.Weight} кг\n";
                    message += $"ИМТ: {bmi}\n";
                    message += $"Категория: {bmiCategory}\n\n";
                    message += GetBMIRecommendation(bmi);

                    MessageBox.Show(message, "Индекс массы тела",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Недостаточно данных для расчета ИМТ", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private string GetBMIRecommendation(double bmi)
        {
            if (bmi < 18.5) return "Рекомендация: Увеличить калорийность питания, консультация диетолога";
            else if (bmi < 25) return "Рекомендация: Поддерживать текущий вес, сбалансированное питание";
            else return "Рекомендация: Консультация врача по питанию, увеличение физической активности";
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadGroups();
            LoadRecords();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
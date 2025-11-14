using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class StudentsForm : Form
    {
        private DataGridView dataGridViewStudents;
        private Button buttonAdd;
        private Button buttonEdit;
        private Button buttonDelete;
        private Button buttonRefresh;
        private BindingSource bindingSourceStudents;
        private TextBox textBoxSearch;
        private ComboBox comboBoxFaculty;
        private ComboBox comboBoxGroup;
        private ComboBox comboBoxHealthGroup;

        private AppDbContext _context;
        private string currentSortColumn = "LastName";
        private System.ComponentModel.ListSortDirection currentSortDirection =
            System.ComponentModel.ListSortDirection.Ascending;

        public StudentsForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadStudents();
            LoadFilters();
            SetupDataGridViewSorting();
        }

        private void InitializeComponent()
        {
            this.dataGridViewStudents = new DataGridView();
            this.buttonAdd = new Button();
            this.buttonEdit = new Button();
            this.buttonDelete = new Button();
            this.buttonRefresh = new Button();
            this.bindingSourceStudents = new BindingSource();
            this.textBoxSearch = new TextBox();
            this.comboBoxFaculty = new ComboBox();
            this.comboBoxGroup = new ComboBox();
            this.comboBoxHealthGroup = new ComboBox();

            this.SuspendLayout();
            this.Text = "Управление студентами";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Панель поиска и фильтров
            var panelSearch = new Panel();
            panelSearch.Location = new System.Drawing.Point(20, 20);
            panelSearch.Size = new System.Drawing.Size(950, 80);
            panelSearch.BackColor = Color.FromArgb(245, 245, 245);
            panelSearch.BorderStyle = BorderStyle.FixedSingle;

            // Поиск по ФИО
            var labelSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            this.textBoxSearch.Location = new Point(80, 15);
            this.textBoxSearch.Size = new Size(200, 25);
            this.textBoxSearch.Font = new Font("Segoe UI", 9);
            this.textBoxSearch.TextChanged += (s, e) => FilterStudents();

            // Фильтр по факультету
            var labelFaculty = new Label
            {
                Text = "Факультет:",
                Location = new Point(300, 15),
                Size = new Size(70, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            this.comboBoxFaculty.Location = new Point(380, 15);
            this.comboBoxFaculty.Size = new Size(150, 25);
            this.comboBoxFaculty.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxFaculty.Font = new Font("Segoe UI", 9);
            this.comboBoxFaculty.SelectedIndexChanged += (s, e) => FilterStudents();

            // Фильтр по группе
            var labelGroup = new Label
            {
                Text = "Группа:",
                Location = new Point(550, 15),
                Size = new Size(50, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            this.comboBoxGroup.Location = new Point(610, 15);
            this.comboBoxGroup.Size = new Size(120, 25);
            this.comboBoxGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxGroup.Font = new Font("Segoe UI", 9);
            this.comboBoxGroup.SelectedIndexChanged += (s, e) => FilterStudents();

            // Кнопка сброса фильтров
            var buttonResetFilters = new Button
            {
                Text = "❌ Сбросить",
                Location = new Point(750, 15),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            buttonResetFilters.FlatAppearance.BorderSize = 0;
            buttonResetFilters.Click += (s, e) => ResetFilters();

            // Фильтр по группе здоровья
            var labelHealthGroup = new Label
            {
                Text = "Группа здоровья:",
                Location = new Point(20, 50),
                Size = new Size(110, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            this.comboBoxHealthGroup.Location = new Point(140, 50);
            this.comboBoxHealthGroup.Size = new Size(150, 25);
            this.comboBoxHealthGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxHealthGroup.Font = new Font("Segoe UI", 9);
            this.comboBoxHealthGroup.SelectedIndexChanged += (s, e) => FilterStudents();

            panelSearch.Controls.AddRange(new Control[] {
                labelSearch, this.textBoxSearch,
                labelFaculty, this.comboBoxFaculty,
                labelGroup, this.comboBoxGroup,
                labelHealthGroup, this.comboBoxHealthGroup,
                buttonResetFilters
            });

            // DataGridView
            this.dataGridViewStudents.Location = new System.Drawing.Point(20, 120);
            this.dataGridViewStudents.Size = new System.Drawing.Size(950, 350);
            this.dataGridViewStudents.AutoGenerateColumns = false;
            this.dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStudents.ReadOnly = true;
            this.dataGridViewStudents.BackgroundColor = Color.White;
            this.dataGridViewStudents.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridViewStudents.Font = new Font("Segoe UI", 9);
            this.dataGridViewStudents.RowHeadersVisible = false;

            var columns = new[]
            {
                new DataGridViewTextBoxColumn { Name = "StudentId", HeaderText = "ID", DataPropertyName = "StudentId", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "LastName", HeaderText = "Фамилия", DataPropertyName = "LastName", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "FirstName", HeaderText = "Имя", DataPropertyName = "FirstName", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "GroupName", HeaderText = "Группа", DataPropertyName = "GroupName", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Faculty", HeaderText = "Факультет", DataPropertyName = "Faculty", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "DateOfBirth", HeaderText = "Дата рождения", DataPropertyName = "DateOfBirth", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "Age", HeaderText = "Возраст", DataPropertyName = "Age", Width = 70 }
            };

            this.dataGridViewStudents.Columns.AddRange(columns);
            this.dataGridViewStudents.DataSource = bindingSourceStudents;

            // Стили заголовков
            dataGridViewStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridViewStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewStudents.EnableHeadersVisualStyles = false;

            // Кнопки
            this.buttonAdd.Text = "➕ Добавить";
            this.buttonAdd.Location = new System.Drawing.Point(20, 490);
            this.buttonAdd.Size = new System.Drawing.Size(120, 35);
            this.buttonAdd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonAdd.BackColor = Color.FromArgb(46, 204, 113);
            this.buttonAdd.ForeColor = Color.White;
            this.buttonAdd.FlatStyle = FlatStyle.Flat;
            this.buttonAdd.FlatAppearance.BorderSize = 0;
            this.buttonAdd.Click += new EventHandler(this.buttonAdd_Click);

            this.buttonEdit.Text = "✏️ Редактировать";
            this.buttonEdit.Location = new System.Drawing.Point(150, 490);
            this.buttonEdit.Size = new System.Drawing.Size(140, 35);
            this.buttonEdit.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonEdit.BackColor = Color.FromArgb(52, 152, 219);
            this.buttonEdit.ForeColor = Color.White;
            this.buttonEdit.FlatStyle = FlatStyle.Flat;
            this.buttonEdit.FlatAppearance.BorderSize = 0;
            this.buttonEdit.Click += new EventHandler(this.buttonEdit_Click);

            this.buttonDelete.Text = "🗑️ Удалить";
            this.buttonDelete.Location = new System.Drawing.Point(300, 490);
            this.buttonDelete.Size = new System.Drawing.Size(120, 35);
            this.buttonDelete.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonDelete.BackColor = Color.FromArgb(231, 76, 60);
            this.buttonDelete.ForeColor = Color.White;
            this.buttonDelete.FlatStyle = FlatStyle.Flat;
            this.buttonDelete.FlatAppearance.BorderSize = 0;
            this.buttonDelete.Click += new EventHandler(this.buttonDelete_Click);

            this.buttonRefresh.Text = "🔄 Обновить";
            this.buttonRefresh.Location = new System.Drawing.Point(430, 490);
            this.buttonRefresh.Size = new System.Drawing.Size(120, 35);
            this.buttonRefresh.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonRefresh.BackColor = Color.FromArgb(149, 165, 166);
            this.buttonRefresh.ForeColor = Color.White;
            this.buttonRefresh.FlatStyle = FlatStyle.Flat;
            this.buttonRefresh.FlatAppearance.BorderSize = 0;
            this.buttonRefresh.Click += new EventHandler(this.buttonRefresh_Click);

            this.Controls.AddRange(new Control[] {
                panelSearch,
                this.dataGridViewStudents,
                this.buttonAdd, this.buttonEdit, this.buttonDelete, this.buttonRefresh
            });

            SetupButtonStyles();
            this.ResumeLayout(false);
        }

        private void SetupButtonStyles()
        {
            foreach (Button button in new[] { buttonAdd, buttonEdit, buttonDelete, buttonRefresh })
            {
                button.Cursor = Cursors.Hand;
                button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor);
                button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor);
            }
        }

        private void SetupDataGridViewSorting()
        {
            dataGridViewStudents.ColumnHeaderMouseClick += (s, e) =>
            {
                string columnName = dataGridViewStudents.Columns[e.ColumnIndex].DataPropertyName;

                if (currentSortColumn == columnName)
                {
                    currentSortDirection = currentSortDirection ==
                        System.ComponentModel.ListSortDirection.Ascending ?
                        System.ComponentModel.ListSortDirection.Descending :
                        System.ComponentModel.ListSortDirection.Ascending;
                }
                else
                {
                    currentSortColumn = columnName;
                    currentSortDirection = System.ComponentModel.ListSortDirection.Ascending;
                }

                ApplySorting();
                UpdateSortIndicators();
            };
        }

        private void LoadStudents()
        {
            try
            {
                var students = _context.Students.ToList();
                bindingSourceStudents.DataSource = students.Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.GroupName,
                    s.Faculty,
                    s.DateOfBirth,
                    Age = DateTime.Now.Year - s.DateOfBirth.Year
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке студентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                // Факультеты
                var faculties = _context.Students
                    .Where(s => !string.IsNullOrEmpty(s.Faculty))
                    .Select(s => s.Faculty)
                    .Distinct()
                    .OrderBy(f => f)
                    .ToList();

                comboBoxFaculty.Items.Clear();
                comboBoxFaculty.Items.Add("Все факультеты");
                comboBoxFaculty.Items.AddRange(faculties.ToArray());

                // Группы
                var groups = _context.Students
                    .Where(s => !string.IsNullOrEmpty(s.GroupName))
                    .Select(s => s.GroupName)
                    .Distinct()
                    .OrderBy(g => g)
                    .ToList();

                comboBoxGroup.Items.Clear();
                comboBoxGroup.Items.Add("Все группы");
                comboBoxGroup.Items.AddRange(groups.ToArray());

                // Группы здоровья
                var healthGroups = _context.HealthRecords
                    .Where(h => !string.IsNullOrEmpty(h.HealthGroup))
                    .Select(h => h.HealthGroup)
                    .Distinct()
                    .OrderBy(h => h)
                    .ToList();

                comboBoxHealthGroup.Items.Clear();
                comboBoxHealthGroup.Items.Add("Все группы здоровья");
                comboBoxHealthGroup.Items.AddRange(healthGroups.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FilterStudents()
        {
            try
            {
                var searchText = textBoxSearch.Text.ToLower();
                var faculty = comboBoxFaculty.SelectedItem?.ToString();
                var group = comboBoxGroup.SelectedItem?.ToString();
                var healthGroup = comboBoxHealthGroup.SelectedItem?.ToString();

                var query = _context.Students.AsQueryable();

                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(s =>
                        s.LastName.ToLower().Contains(searchText) ||
                        s.FirstName.ToLower().Contains(searchText) ||
                        s.GroupName.ToLower().Contains(searchText));
                }

                if (!string.IsNullOrEmpty(faculty) && faculty != "Все факультеты")
                {
                    query = query.Where(s => s.Faculty == faculty);
                }

                if (!string.IsNullOrEmpty(group) && group != "Все группы")
                {
                    query = query.Where(s => s.GroupName == group);
                }

                if (!string.IsNullOrEmpty(healthGroup) && healthGroup != "Все группы здоровья")
                {
                    query = query.Where(s => s.HealthRecords.Any(h => h.HealthGroup == healthGroup));
                }

                var students = query.ToList();
                bindingSourceStudents.DataSource = students.Select(s => new
                {
                    s.StudentId,
                    s.FirstName,
                    s.LastName,
                    s.GroupName,
                    s.Faculty,
                    s.DateOfBirth,
                    Age = DateTime.Now.Year - s.DateOfBirth.Year
                }).ToList();

                ApplySorting();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplySorting()
        {
            var students = bindingSourceStudents.DataSource as System.Collections.IList;
            if (students == null || students.Count == 0) return;

            if (currentSortDirection == System.ComponentModel.ListSortDirection.Ascending)
            {
                bindingSourceStudents.DataSource = students.Cast<object>()
                    .OrderBy(s => GetPropertyValue(s, currentSortColumn))
                    .ToList();
            }
            else
            {
                bindingSourceStudents.DataSource = students.Cast<object>()
                    .OrderByDescending(s => GetPropertyValue(s, currentSortColumn))
                    .ToList();
            }
        }

        private object GetPropertyValue(object obj, string propertyName)
        {
            return obj.GetType().GetProperty(propertyName)?.GetValue(obj, null) ?? "";
        }

        private void UpdateSortIndicators()
        {
            foreach (DataGridViewColumn column in dataGridViewStudents.Columns)
            {
                column.HeaderText = column.HeaderText.Replace(" ▲", "").Replace(" ▼", "");
            }

            if (!string.IsNullOrEmpty(currentSortColumn))
            {
                var sortedColumn = dataGridViewStudents.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => c.DataPropertyName == currentSortColumn);

                if (sortedColumn != null)
                {
                    string sortIndicator = currentSortDirection ==
                        System.ComponentModel.ListSortDirection.Ascending ? " ▲" : " ▼";
                    sortedColumn.HeaderText = sortedColumn.HeaderText.Replace(" ▲", "").Replace(" ▼", "") + sortIndicator;
                }
            }
        }

        private void ResetFilters()
        {
            textBoxSearch.Text = "";
            comboBoxFaculty.SelectedIndex = -1;
            comboBoxGroup.SelectedIndex = -1;
            comboBoxHealthGroup.SelectedIndex = -1;
            LoadStudents();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var form = new StudentEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _context.Students.Add(form.Student);
                    _context.SaveChanges();
                    LoadStudents();
                    LoadFilters();
                    MessageBox.Show("Студент успешно добавлен! Студент должен самостоятельно зарегистрировать учетную запись.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении студента: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null)
            {
                MessageBox.Show("Выберите студента для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var studentId = (int)dataGridViewStudents.CurrentRow.Cells["StudentId"].Value;
            var student = _context.Students.Find(studentId);
            var form = new StudentEditForm(student);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _context.SaveChanges();
                    LoadStudents();
                    LoadFilters();
                    MessageBox.Show("Данные студента обновлены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении студента: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow == null)
            {
                MessageBox.Show("Выберите студента для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var studentId = (int)dataGridViewStudents.CurrentRow.Cells["StudentId"].Value;
            var student = _context.Students.Find(studentId);
            var result = MessageBox.Show($"Вы уверены, что хотите удалить студента {student.FirstName} {student.LastName}?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _context.Students.Remove(student);
                    _context.SaveChanges();
                    LoadStudents();
                    LoadFilters();
                    MessageBox.Show("Студент успешно удален!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении студента: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
            LoadFilters();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
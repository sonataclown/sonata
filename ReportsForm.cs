using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class ReportsForm : Form
    {
        private ComboBox comboBoxReportType;
        private Button buttonGenerate;
        private Button buttonExport;
        private DataGridView dataGridViewReport;
        private RichTextBox richTextBoxSummary;
        private Label labelReportType;
        private BindingSource bindingSourceReport;
        private CheckBox checkBoxSortAscending;
        private Label labelSortDirection;

        private AppDbContext _context;
        private string currentReportType;
        private string currentSortColumn;
        private ListSortDirection currentSortDirection = ListSortDirection.Ascending;

        public ReportsForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            SetupDataGridView();
        }

        private void InitializeComponent()
        {
            this.comboBoxReportType = new ComboBox();
            this.buttonGenerate = new Button();
            this.buttonExport = new Button();
            this.dataGridViewReport = new DataGridView();
            this.richTextBoxSummary = new RichTextBox();
            this.labelReportType = new Label();
            this.bindingSourceReport = new BindingSource();
            this.checkBoxSortAscending = new CheckBox();
            this.labelSortDirection = new Label();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Генерация отчетов";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Выбор типа отчета
            this.labelReportType.Text = "Тип отчета:";
            this.labelReportType.Location = new System.Drawing.Point(20, 20);
            this.labelReportType.Size = new System.Drawing.Size(100, 20);
            this.labelReportType.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.labelReportType.ForeColor = Color.FromArgb(52, 73, 94);

            this.comboBoxReportType.Location = new System.Drawing.Point(120, 20);
            this.comboBoxReportType.Size = new System.Drawing.Size(250, 20);
            this.comboBoxReportType.Font = new Font("Segoe UI", 9);
            this.comboBoxReportType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Заполняем типы отчетов
            this.comboBoxReportType.Items.AddRange(new string[] {
                "Общий отчет по студентам",
                "Медицинские группы здоровья",
                "Анализ ИМТ студентов",
                "Студенты с хроническими заболеваниями",
                "Динамика показателей по группам"
            });
            this.comboBoxReportType.SelectedIndex = 0;

            // Направление сортировки
            this.labelSortDirection.Text = "Сортировка:";
            this.labelSortDirection.Location = new System.Drawing.Point(400, 20);
            this.labelSortDirection.Size = new System.Drawing.Size(70, 20);
            this.labelSortDirection.Font = new Font("Segoe UI", 9);
            this.labelSortDirection.ForeColor = Color.FromArgb(52, 73, 94);

            this.checkBoxSortAscending.Text = "По возрастанию";
            this.checkBoxSortAscending.Location = new System.Drawing.Point(480, 20);
            this.checkBoxSortAscending.Size = new System.Drawing.Size(120, 20);
            this.checkBoxSortAscending.Checked = true;
            this.checkBoxSortAscending.CheckedChanged += (s, e) => {
                currentSortDirection = checkBoxSortAscending.Checked ?
                    ListSortDirection.Ascending : ListSortDirection.Descending;
                ApplySorting();
            };

            // Кнопка генерации
            this.buttonGenerate.Text = "Сгенерировать отчет";
            this.buttonGenerate.Location = new System.Drawing.Point(620, 18);
            this.buttonGenerate.Size = new System.Drawing.Size(150, 25);
            this.buttonGenerate.Font = new Font("Segoe UI", 9);
            this.buttonGenerate.FlatStyle = FlatStyle.Flat;
            this.buttonGenerate.BackColor = Color.FromArgb(41, 128, 185);
            this.buttonGenerate.ForeColor = Color.White;
            this.buttonGenerate.FlatAppearance.BorderSize = 0;
            this.buttonGenerate.Click += new EventHandler(this.buttonGenerate_Click);

            // Кнопка экспорта
            this.buttonExport.Text = "Экспорт в CSV";
            this.buttonExport.Location = new System.Drawing.Point(780, 18);
            this.buttonExport.Size = new System.Drawing.Size(120, 25);
            this.buttonExport.Font = new Font("Segoe UI", 9);
            this.buttonExport.FlatStyle = FlatStyle.Flat;
            this.buttonExport.BackColor = Color.FromArgb(46, 204, 113);
            this.buttonExport.ForeColor = Color.White;
            this.buttonExport.FlatAppearance.BorderSize = 0;
            this.buttonExport.Click += new EventHandler(this.buttonExport_Click);

            // DataGridView для отчета
            this.dataGridViewReport.Location = new System.Drawing.Point(20, 60);
            this.dataGridViewReport.Size = new System.Drawing.Size(940, 300);
            this.dataGridViewReport.AutoGenerateColumns = false;
            this.dataGridViewReport.ReadOnly = true;
            this.dataGridViewReport.BackgroundColor = Color.White;
            this.dataGridViewReport.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridViewReport.Font = new Font("Segoe UI", 9);
            this.dataGridViewReport.DataSource = bindingSourceReport;

            // RichTextBox для сводки
            this.richTextBoxSummary.Location = new System.Drawing.Point(20, 380);
            this.richTextBoxSummary.Size = new System.Drawing.Size(940, 250);
            this.richTextBoxSummary.ReadOnly = true;
            this.richTextBoxSummary.BackColor = Color.White;
            this.richTextBoxSummary.Font = new Font("Consolas", 10);
            this.richTextBoxSummary.BorderStyle = BorderStyle.FixedSingle;

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                this.labelReportType, this.comboBoxReportType,
                this.labelSortDirection, this.checkBoxSortAscending,
                this.buttonGenerate, this.buttonExport,
                this.dataGridViewReport, this.richTextBoxSummary
            });

            this.ResumeLayout(false);
        }

        private void SetupDataGridView()
        {
            // Настраиваем внешний вид DataGridView
            dataGridViewReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            dataGridViewReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewReport.EnableHeadersVisualStyles = false;

            dataGridViewReport.RowHeadersVisible = false;
            dataGridViewReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewReport.MultiSelect = false;

            // Обработчик клика по заголовкам для сортировки
            dataGridViewReport.ColumnHeaderMouseClick += DataGridViewReport_ColumnHeaderMouseClick;
        }

        private void DataGridViewReport_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && bindingSourceReport.DataSource != null)
            {
                string columnName = dataGridViewReport.Columns[e.ColumnIndex].DataPropertyName;

                if (currentSortColumn == columnName)
                {
                    // Меняем направление сортировки если кликнули на ту же колонку
                    currentSortDirection = currentSortDirection == ListSortDirection.Ascending ?
                        ListSortDirection.Descending : ListSortDirection.Ascending;
                    checkBoxSortAscending.Checked = currentSortDirection == ListSortDirection.Ascending;
                }
                else
                {
                    // Новая колонка для сортировки
                    currentSortColumn = columnName;
                    currentSortDirection = ListSortDirection.Ascending;
                    checkBoxSortAscending.Checked = true;
                }

                ApplySorting();
                UpdateColumnHeadersAppearance();
            }
        }

        private void ApplySorting()
        {
            if (bindingSourceReport.DataSource != null && !string.IsNullOrEmpty(currentSortColumn))
            {
                var data = bindingSourceReport.DataSource as System.Collections.IList;
                if (data != null && data.Count > 0)
                {
                    var firstItem = data[0];
                    var property = firstItem.GetType().GetProperty(currentSortColumn);

                    if (property != null)
                    {
                        if (currentSortDirection == ListSortDirection.Ascending)
                        {
                            bindingSourceReport.DataSource = data.Cast<object>()
                                .OrderBy(x => property.GetValue(x) ?? "")
                                .ToList();
                        }
                        else
                        {
                            bindingSourceReport.DataSource = data.Cast<object>()
                                .OrderByDescending(x => property.GetValue(x) ?? "")
                                .ToList();
                        }
                    }
                }
            }
        }

        private void UpdateColumnHeadersAppearance()
        {
            foreach (DataGridViewColumn column in dataGridViewReport.Columns)
            {
                column.HeaderCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            }

            if (!string.IsNullOrEmpty(currentSortColumn))
            {
                var sortedColumn = dataGridViewReport.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => c.DataPropertyName == currentSortColumn);

                if (sortedColumn != null)
                {
                    sortedColumn.HeaderCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    string sortIndicator = currentSortDirection == ListSortDirection.Ascending ? " ▲" : " ▼";
                    sortedColumn.HeaderText = sortedColumn.HeaderText.Replace(" ▲", "").Replace(" ▼", "") + sortIndicator;
                }
            }
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (comboBoxReportType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип отчета", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                currentReportType = comboBoxReportType.SelectedItem.ToString();
                currentSortColumn = null; // Сбрасываем сортировку при новом отчете
                GenerateReport(currentReportType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчета: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateReport(string reportType)
        {
            dataGridViewReport.Columns.Clear();

            switch (reportType)
            {
                case "Общий отчет по студентам":
                    GenerateStudentsReport();
                    break;
                case "Медицинские группы здоровья":
                    GenerateHealthGroupsReport();
                    break;
                case "Анализ ИМТ студентов":
                    GenerateBMIReport();
                    break;
                case "Студенты с хроническими заболеваниями":
                    GenerateChronicDiseasesReport();
                    break;
                case "Динамика показателей по группам":
                    GenerateGroupStatisticsReport();
                    break;
            }

            UpdateColumnHeadersAppearance();
        }

        private void GenerateStudentsReport()
        {
            var reportData = _context.Students
                .Select(s => new
                {
                    s.StudentId,
                    Фамилия = s.LastName,
                    Имя = s.FirstName,
                    Группа = s.GroupName,
                    Факультет = s.Faculty,
                    Возраст = DateTime.Now.Year - s.DateOfBirth.Year,
                    ДатаРождения = s.DateOfBirth,
                    ПоследнийОсмотр = s.HealthRecords.OrderByDescending(hr => hr.RecordDate)
                                        .Select(hr => hr.RecordDate)
                                        .FirstOrDefault()
                })
                .ToList();

            bindingSourceReport.DataSource = reportData;

            // Настраиваем колонки
            dataGridViewReport.Columns.Clear();
            dataGridViewReport.AutoGenerateColumns = false;

            var columns = new[]
            {
                new DataGridViewTextBoxColumn { Name = "StudentId", HeaderText = "ID", DataPropertyName = "StudentId", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "LastName", HeaderText = "Фамилия", DataPropertyName = "Фамилия", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "FirstName", HeaderText = "Имя", DataPropertyName = "Имя", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "GroupName", HeaderText = "Группа", DataPropertyName = "Группа", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Faculty", HeaderText = "Факультет", DataPropertyName = "Факультет", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Age", HeaderText = "Возраст", DataPropertyName = "Возраст", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "DateOfBirth", HeaderText = "Дата рождения", DataPropertyName = "ДатаРождения", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "LastCheckup", HeaderText = "Последний осмотр", DataPropertyName = "ПоследнийОсмотр", Width = 120 }
            };

            dataGridViewReport.Columns.AddRange(columns);

            string summary = $"ОБЩИЙ ОТЧЕТ ПО СТУДЕНТАМ\n";
            summary += $"========================\n";
            summary += $"Всего студентов: {reportData.Count}\n";
            summary += $"Количество групп: {reportData.Select(s => s.Группа).Distinct().Count()}\n";
            summary += $"Количество факультетов: {reportData.Select(s => s.Факультет).Distinct().Count()}\n";
            summary += $"Средний возраст: {reportData.Average(s => s.Возраст):F1} лет\n";
            summary += $"\n💡 Подсказка: Нажмите на заголовок колонки для сортировки";

            richTextBoxSummary.Text = summary;
        }

        private void GenerateHealthGroupsReport()
        {
            var reportData = _context.HealthRecords
                .GroupBy(hr => hr.HealthGroup)
                .Select(g => new
                {
                    ГруппаЗдоровья = g.Key ?? "Не указана",
                    КоличествоСтудентов = g.Select(hr => hr.StudentId).Distinct().Count(),
                    Процент = (_context.Students.Count() > 0) ?
                             (g.Select(hr => hr.StudentId).Distinct().Count() * 100.0 / _context.Students.Count()) : 0
                })
                .OrderBy(g => g.ГруппаЗдоровья)
                .ToList();

            bindingSourceReport.DataSource = reportData;
            dataGridViewReport.AutoGenerateColumns = true;

            string summary = $"ОТЧЕТ ПО ГРУППАМ ЗДОРОВЬЯ\n";
            summary += $"========================\n";
            foreach (var item in reportData)
            {
                summary += $"{item.ГруппаЗдоровья}: {item.КоличествоСтудентов} студентов ({item.Процент:F1}%)\n";
            }
            summary += $"\n💡 Подсказка: Нажмите на заголовок колонки для сортировки";

            richTextBoxSummary.Text = summary;
        }

        private void GenerateBMIReport()
        {
            var reportData = _context.HealthRecords
                .Where(hr => hr.Height > 0 && hr.Weight > 0)
                .Select(hr => new
                {
                    Фамилия = hr.Student.LastName,
                    Имя = hr.Student.FirstName,
                    Группа = hr.Student.GroupName,
                    Рост = hr.Height,
                    Вес = hr.Weight,
                    ИМТ = Math.Round((double)hr.Weight / ((double)hr.Height / 100 * (double)hr.Height / 100), 2),
                    Категория = GetBMICategory((double)hr.Weight / ((double)hr.Height / 100 * (double)hr.Height / 100))
                })
                .ToList();

            bindingSourceReport.DataSource = reportData;
            dataGridViewReport.AutoGenerateColumns = true;

            string summary = $"АНАЛИЗ ИНДЕКСА МАССЫ ТЕЛА\n";
            summary += $"========================\n";
            if (reportData.Any())
            {
                summary += $"Всего записей: {reportData.Count}\n";
                summary += $"Средний ИМТ: {reportData.Average(r => r.ИМТ):F2}\n";
                summary += $"Минимальный ИМТ: {reportData.Min(r => r.ИМТ):F2}\n";
                summary += $"Максимальный ИМТ: {reportData.Max(r => r.ИМТ):F2}\n\n";

                var categories = reportData.GroupBy(r => r.Категория)
                    .Select(g => new { Категория = g.Key, Количество = g.Count() })
                    .OrderBy(g => g.Категория);

                foreach (var cat in categories)
                {
                    summary += $"{cat.Категория}: {cat.Количество} студентов ({(cat.Количество * 100.0 / reportData.Count):F1}%)\n";
                }
            }
            else
            {
                summary += "Нет данных для анализа ИМТ";
            }
            summary += $"\n💡 Подсказка: Нажмите на заголовок колонки для сортировки";

            richTextBoxSummary.Text = summary;
        }

        private void GenerateChronicDiseasesReport()
        {
            var reportData = _context.HealthRecords
                .Where(hr => !string.IsNullOrEmpty(hr.ChronicDiseases))
                .Select(hr => new
                {
                    Фамилия = hr.Student.LastName,
                    Имя = hr.Student.FirstName,
                    Группа = hr.Student.GroupName,
                    Заболевания = hr.ChronicDiseases,
                    ГруппаЗдоровья = hr.HealthGroup,
                    ДатаОсмотра = hr.RecordDate
                })
                .ToList();

            bindingSourceReport.DataSource = reportData;
            dataGridViewReport.AutoGenerateColumns = true;

            string summary = $"СТУДЕНТЫ С ХРОНИЧЕСКИМИ ЗАБОЛЕВАНИЯМИ\n";
            summary += $"================================\n";
            summary += $"Всего студентов с заболеваниями: {reportData.Select(r => r.Фамилия + r.Имя).Distinct().Count()}\n";

            if (reportData.Any())
            {
                var diseases = reportData
                    .SelectMany(r => r.Заболевания.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    .Select(d => d.Trim())
                    .Where(d => !string.IsNullOrEmpty(d))
                    .GroupBy(d => d)
                    .Select(g => new { Заболевание = g.Key, Количество = g.Count() })
                    .OrderByDescending(g => g.Количество);

                summary += "\nРаспространенные заболевания:\n";
                foreach (var disease in diseases.Take(10))
                {
                    summary += $"- {disease.Заболевание}: {disease.Количество}\n";
                }
            }
            summary += $"\n💡 Подсказка: Нажмите на заголовок колонки для сортировки";

            richTextBoxSummary.Text = summary;
        }

        private void GenerateGroupStatisticsReport()
        {
            var reportData = _context.Students
                .GroupBy(s => s.GroupName)
                .Select(g => new
                {
                    Группа = g.Key,
                    КоличествоСтудентов = g.Count(),
                    СреднийВозраст = g.Average(s => DateTime.Now.Year - s.DateOfBirth.Year),
                    МедицинскихЗаписей = g.SelectMany(s => s.HealthRecords).Count(),
                    СреднийПульс = g.SelectMany(s => s.HealthRecords).Average(hr => (double?)hr.HeartRate) ?? 0,
                    СреднееДавление = g.SelectMany(s => s.HealthRecords)
                                    .Average(hr => (double?)(hr.BloodPressureSystolic + hr.BloodPressureDiastolic) / 2) ?? 0
                })
                .ToList();

            bindingSourceReport.DataSource = reportData;
            dataGridViewReport.AutoGenerateColumns = true;

            string summary = $"СТАТИСТИКА ПО ГРУППАМ\n";
            summary += $"===================\n";
            foreach (var group in reportData)
            {
                summary += $"{group.Группа}:\n";
                summary += $"  Студентов: {group.КоличествоСтудентов}\n";
                summary += $"  Средний возраст: {group.СреднийВозраст:F1} лет\n";
                summary += $"  Мед. записей: {group.МедицинскихЗаписей}\n";
                summary += $"  Средний пульс: {group.СреднийПульс:F1}\n";
                summary += $"  Среднее давление: {group.СреднееДавление:F1}\n\n";
            }
            summary += $"\n💡 Подсказка: Нажмите на заголовок колонки для сортировки";

            richTextBoxSummary.Text = summary;
        }

        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5) return "Недостаточный вес";
            else if (bmi < 25) return "Нормальный вес";
            else if (bmi < 30) return "Избыточный вес";
            else return "Ожирение";
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (bindingSourceReport.DataSource == null)
            {
                MessageBox.Show("Сначала сгенерируйте отчет", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV files (*.csv)|*.csv";
                    sfd.Title = "Экспорт отчета";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ExportToCsv(bindingSourceReport.DataSource, sfd.FileName);
                        MessageBox.Show("Отчет успешно экспортирован!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(object dataSource, string filePath)
        {
            if (dataSource is System.Collections.IEnumerable enumerable)
            {
                using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
                {
                    bool firstRow = true;
                    foreach (var item in enumerable)
                    {
                        var properties = item.GetType().GetProperties();

                        if (firstRow)
                        {
                            writer.WriteLine(string.Join(";", properties.Select(p => p.Name)));
                            firstRow = false;
                        }

                        writer.WriteLine(string.Join(";", properties.Select(p =>
                        {
                            var value = p.GetValue(item);
                            return value?.ToString() ?? "";
                        })));
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
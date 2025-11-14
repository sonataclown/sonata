using Microsoft.EntityFrameworkCore;
using PolesSUHealthManager.Data;
using PolesSUHealthManager.Services;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class BackupForm : Form
    {
        private Button buttonExportJson;
        private Button buttonExportCsv;
        private Button buttonExportFitness;
        private Button buttonImport;
        private Button buttonCreateBackup;
        private Button buttonRestore;
        private ListBox listBoxBackups;
        private Label labelBackups;
        private Label labelInfo;
        private TextBox textBoxBackupDir;

        public BackupForm()
        {
            InitializeComponent();
            LoadBackupList();
        }

        private void InitializeComponent()
        {
            this.buttonExportJson = new Button();
            this.buttonExportCsv = new Button();
            this.buttonExportFitness = new Button();
            this.buttonImport = new Button();
            this.buttonCreateBackup = new Button();
            this.buttonRestore = new Button();
            this.listBoxBackups = new ListBox();
            this.labelBackups = new Label();
            this.labelInfo = new Label();
            this.textBoxBackupDir = new TextBox();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Управление бэкапами и экспортом";
            this.Size = new System.Drawing.Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Информация
            this.labelInfo.Text = "Экспорт данных и управление резервными копиями";
            this.labelInfo.Location = new System.Drawing.Point(20, 20);
            this.labelInfo.Size = new System.Drawing.Size(400, 25);
            this.labelInfo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.labelInfo.ForeColor = Color.FromArgb(52, 73, 94);

            // Директория бэкапов
            var labelDir = new Label { Text = "Директория бэкапов:", Location = new Point(20, 50), Size = new Size(120, 20) };
            textBoxBackupDir.Location = new Point(150, 50);
            textBoxBackupDir.Size = new Size(300, 25);
            textBoxBackupDir.Text = Path.Combine(Application.StartupPath, "Backups");
            textBoxBackupDir.ReadOnly = true;

            // Кнопка экспорта в JSON
            buttonExportJson.Text = "📊 Экспорт в JSON";
            buttonExportJson.Location = new System.Drawing.Point(20, 90);
            buttonExportJson.Size = new System.Drawing.Size(150, 35);
            buttonExportJson.Font = new Font("Segoe UI", 9);
            buttonExportJson.Click += ButtonExportJson_Click;

            // Кнопка экспорта в CSV
            buttonExportCsv.Text = "📋 Экспорт в CSV";
            buttonExportCsv.Location = new System.Drawing.Point(180, 90);
            buttonExportCsv.Size = new System.Drawing.Size(150, 35);
            buttonExportCsv.Font = new Font("Segoe UI", 9);
            buttonExportCsv.Click += ButtonExportCsv_Click;

            // Кнопка экспорта физподготовки
            buttonExportFitness.Text = "💪 Экспорт физподготовки";
            buttonExportFitness.Location = new System.Drawing.Point(340, 90);
            buttonExportFitness.Size = new System.Drawing.Size(180, 35);
            buttonExportFitness.Font = new Font("Segoe UI", 9);
            buttonExportFitness.Click += ButtonExportFitness_Click;

            // Кнопка создания бэкапа
            buttonCreateBackup.Text = "💾 Создать бэкап";
            buttonCreateBackup.Location = new System.Drawing.Point(20, 135);
            buttonCreateBackup.Size = new System.Drawing.Size(150, 35);
            buttonCreateBackup.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            buttonCreateBackup.Click += ButtonCreateBackup_Click;

            // Кнопка импорта
            buttonImport.Text = "📥 Импорт данных";
            buttonImport.Location = new System.Drawing.Point(180, 135);
            buttonImport.Size = new System.Drawing.Size(150, 35);
            buttonImport.Font = new Font("Segoe UI", 9);
            buttonImport.Click += ButtonImport_Click;

            // Кнопка восстановления
            buttonRestore.Text = "🔄 Восстановить";
            buttonRestore.Location = new System.Drawing.Point(340, 135);
            buttonRestore.Size = new System.Drawing.Size(150, 35);
            buttonRestore.Font = new Font("Segoe UI", 9);
            buttonRestore.Click += ButtonRestore_Click;

            // Список бэкапов
            labelBackups.Text = "Доступные бэкапы:";
            labelBackups.Location = new System.Drawing.Point(20, 185);
            labelBackups.Size = new System.Drawing.Size(200, 20);
            labelBackups.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            listBoxBackups.Location = new System.Drawing.Point(20, 210);
            listBoxBackups.Size = new System.Drawing.Size(550, 200);
            listBoxBackups.Font = new Font("Consolas", 9);

            this.Controls.AddRange(new Control[] {
                labelInfo, labelDir, textBoxBackupDir,
                buttonExportJson, buttonExportCsv, buttonExportFitness,
                buttonCreateBackup, buttonImport, buttonRestore,
                labelBackups, listBoxBackups
            });

            // Стили кнопок
            StyleButton(buttonExportJson, Color.FromArgb(52, 152, 219));
            StyleButton(buttonExportCsv, Color.FromArgb(46, 204, 113));
            StyleButton(buttonExportFitness, Color.FromArgb(155, 89, 182));
            StyleButton(buttonCreateBackup, Color.FromArgb(241, 196, 15));
            StyleButton(buttonImport, Color.FromArgb(230, 126, 34));
            StyleButton(buttonRestore, Color.FromArgb(149, 165, 166));

            this.ResumeLayout(false);
        }

        private void StyleButton(Button button, Color backColor)
        {
            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor);
        }

        private void ButtonExportJson_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JSON files (*.json)|*.json";
                saveDialog.FileName = $"students_export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                saveDialog.Title = "Экспорт данных в JSON";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var students = context.Students
                                .Include(s => s.HealthRecords)
                                .Include(s => s.FitnessRecords)
                                .ToList();

                            DataExportService.ExportToJson(students, saveDialog.FileName);
                            MessageBox.Show($"Данные успешно экспортированы!\nФайл: {Path.GetFileName(saveDialog.FileName)}", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonExportCsv_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = $"students_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                saveDialog.Title = "Экспорт данных в CSV";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var students = context.Students
                                .Include(s => s.HealthRecords)
                                .Include(s => s.FitnessRecords)
                                .ToList();

                            DataExportService.ExportToCsv(students, saveDialog.FileName);
                            MessageBox.Show($"Данные успешно экспортированы!\nФайл: {Path.GetFileName(saveDialog.FileName)}", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonExportFitness_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = $"fitness_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                saveDialog.Title = "Экспорт данных физподготовки";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var records = context.FitnessRecords
                                .Include(fr => fr.Student)
                                .ToList();

                            DataExportService.ExportFitnessData(records, saveDialog.FileName);
                            MessageBox.Show($"Данные физподготовки успешно экспортированы!\nФайл: {Path.GetFileName(saveDialog.FileName)}", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonCreateBackup_Click(object sender, EventArgs e)
        {
            try
            {
                string backupDir = textBoxBackupDir.Text;
                DataExportService.CreateBackup(backupDir);
                LoadBackupList();
                MessageBox.Show("Резервная копия успешно создана!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании бэкапа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonImport_Click(object sender, EventArgs e)
        {
            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "JSON files (*.json)|*.json|CSV files (*.csv)|*.csv";
                openDialog.Title = "Импорт данных из файла";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (DataExportService.ImportFromJson(openDialog.FileName, out string errorMessage))
                        {
                            MessageBox.Show("Данные успешно импортированы!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show(errorMessage, "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при импорте: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ButtonRestore_Click(object sender, EventArgs e)
        {
            if (listBoxBackups.SelectedItem == null)
            {
                MessageBox.Show("Выберите бэкап для восстановления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Восстановление данных перезапишет текущую базу. Продолжить?",
                "Подтверждение восстановления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show("Функция восстановления находится в разработке", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadBackupList()
        {
            listBoxBackups.Items.Clear();

            var backupDir = textBoxBackupDir.Text;
            if (Directory.Exists(backupDir))
            {
                var files = Directory.GetFiles(backupDir, "*.json")
                    .Concat(Directory.GetFiles(backupDir, "*.csv"))
                    .OrderByDescending(f => File.GetCreationTime(f));

                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    string displayText = $"{fileInfo.Name} ({fileInfo.Length / 1024} KB) - {fileInfo.CreationTime:dd.MM.yyyy HH:mm}";
                    listBoxBackups.Items.Add(displayText);
                }
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Создаем директорию бэкапов при первом открытии
            if (!Directory.Exists(textBoxBackupDir.Text))
            {
                Directory.CreateDirectory(textBoxBackupDir.Text);
            }
        }
    }
}
using PolesSUHealthManager.Models;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class FitnessRecordEditForm : Form
    {
        private TextBox textBoxStudent;
        private DateTimePicker dateTimePickerRecord;
        private NumericUpDown numericRunning100m;
        private NumericUpDown numericPullUps;
        private NumericUpDown numericPushUps;
        private NumericUpDown numericSquats;
        private NumericUpDown numericLongJump;
        private NumericUpDown numericSwimming100m;
        private NumericUpDown numericRunning1000m;
        private ComboBox comboBoxFitnessGroup;
        private TextBox textBoxNotes;
        private Button buttonOK;
        private Button buttonCancel;
        private Button buttonCalculateNorms;

        public FitnessRecord FitnessRecord { get; private set; }

        public FitnessRecordEditForm(Student student)
        {
            FitnessRecord = new FitnessRecord
            {
                StudentId = student.StudentId,
                RecordDate = DateTime.Now,
                FitnessGroup = "Основная"
            };
            InitializeComponent();
            textBoxStudent.Text = student.FullName;
        }

        public FitnessRecordEditForm(Student student, FitnessRecord record)
        {
            FitnessRecord = record;
            InitializeComponent();
            textBoxStudent.Text = student.FullName;
            LoadRecordData();
        }

        private void InitializeComponent()
        {
            this.textBoxStudent = new TextBox();
            this.dateTimePickerRecord = new DateTimePicker();
            this.numericRunning100m = new NumericUpDown();
            this.numericPullUps = new NumericUpDown();
            this.numericPushUps = new NumericUpDown();
            this.numericSquats = new NumericUpDown();
            this.numericLongJump = new NumericUpDown();
            this.numericSwimming100m = new NumericUpDown();
            this.numericRunning1000m = new NumericUpDown();
            this.comboBoxFitnessGroup = new ComboBox();
            this.textBoxNotes = new TextBox();
            this.buttonOK = new Button();
            this.buttonCancel = new Button();
            this.buttonCalculateNorms = new Button();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Данные физподготовки";
            this.Size = new System.Drawing.Size(500, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            int yPos = 20;
            int labelWidth = 150;
            int controlWidth = 200;

            // Студент (только для просмотра)
            AddLabelAndControl("Студент:", ref yPos, textBoxStudent, labelWidth, controlWidth, true);
            yPos += 10;

            // Дата записи
            AddLabelAndControl("Дата тестирования:", ref yPos, dateTimePickerRecord, labelWidth, controlWidth);

            // Группа физподготовки
            var labelFitnessGroup = new Label { Text = "Физкультурная группа:", Location = new Point(20, yPos), Size = new Size(labelWidth, 25) };
            comboBoxFitnessGroup.Location = new Point(180, yPos);
            comboBoxFitnessGroup.Size = new Size(controlWidth, 25);
            comboBoxFitnessGroup.Items.AddRange(new[] { "Основная", "Подготовительная", "Специальная" });
            comboBoxFitnessGroup.SelectedIndex = 0;
            this.Controls.Add(labelFitnessGroup);
            this.Controls.Add(comboBoxFitnessGroup);
            yPos += 40;

            // Разделитель
            var separator1 = new Label { Text = "Нормативы:", Location = new Point(20, yPos), Size = new Size(200, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(41, 128, 185) };
            this.Controls.Add(separator1);
            yPos += 30;

            // Бег 100м
            AddNumericControl("Бег 100м (секунды):", ref yPos, numericRunning100m, 9, 25, 0.1m, 2);

            // Подтягивания
            AddNumericControl("Подтягивания (раз):", ref yPos, numericPullUps, 0, 50, 1, 0);

            // Отжимания
            AddNumericControl("Отжимания (раз):", ref yPos, numericPushUps, 0, 100, 1, 0);

            // Приседания
            AddNumericControl("Приседания (раз):", ref yPos, numericSquats, 0, 200, 1, 0);

            // Прыжок в длину
            AddNumericControl("Прыжок в длину (метры):", ref yPos, numericLongJump, 1, 5, 0.01m, 2);

            // Плавание 100м
            AddNumericControl("Плавание 100м (секунды):", ref yPos, numericSwimming100m, 30, 300, 0.1m, 1);

            // Бег 1000м
            AddNumericControl("Бег 1000м (секунды):", ref yPos, numericRunning1000m, 120, 600, 1, 0);

            yPos += 10;

            // Примечания
            var labelNotes = new Label { Text = "Примечания:", Location = new Point(20, yPos), Size = new Size(labelWidth, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            textBoxNotes.Location = new Point(180, yPos);
            textBoxNotes.Size = new Size(controlWidth, 60);
            textBoxNotes.Multiline = true;
            textBoxNotes.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(labelNotes);
            this.Controls.Add(textBoxNotes);
            yPos += 70;

            // Кнопка расчета нормативов
            this.buttonCalculateNorms.Text = "📊 Рассчитать нормативы";
            this.buttonCalculateNorms.Location = new System.Drawing.Point(20, yPos);
            this.buttonCalculateNorms.Size = new System.Drawing.Size(180, 30);
            this.buttonCalculateNorms.Font = new Font("Segoe UI", 9);
            this.buttonCalculateNorms.BackColor = Color.FromArgb(155, 89, 182);
            this.buttonCalculateNorms.ForeColor = Color.White;
            this.buttonCalculateNorms.FlatStyle = FlatStyle.Flat;
            this.buttonCalculateNorms.FlatAppearance.BorderSize = 0;
            this.buttonCalculateNorms.Click += new EventHandler(this.buttonCalculateNorms_Click);

            // Кнопки OK и Отмена
            this.buttonOK.Text = "Сохранить";
            this.buttonOK.Location = new System.Drawing.Point(220, yPos);
            this.buttonOK.Size = new System.Drawing.Size(100, 30);
            this.buttonOK.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            this.buttonOK.BackColor = Color.FromArgb(46, 204, 113);
            this.buttonOK.ForeColor = Color.White;
            this.buttonOK.FlatStyle = FlatStyle.Flat;
            this.buttonOK.FlatAppearance.BorderSize = 0;
            this.buttonOK.Click += new EventHandler(this.buttonOK_Click);

            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(330, yPos);
            this.buttonCancel.Size = new System.Drawing.Size(100, 30);
            this.buttonCancel.Font = new Font("Segoe UI", 9);
            this.buttonCancel.BackColor = Color.FromArgb(149, 165, 166);
            this.buttonCancel.ForeColor = Color.White;
            this.buttonCancel.FlatStyle = FlatStyle.Flat;
            this.buttonCancel.FlatAppearance.BorderSize = 0;
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // Стили кнопок
            StyleButton(buttonCalculateNorms);
            StyleButton(buttonOK);
            StyleButton(buttonCancel);

            this.ResumeLayout(false);
        }

        private void AddLabelAndControl(string labelText, ref int yPos, Control control, int labelWidth, int controlWidth, bool readOnly = false)
        {
            var label = new Label
            {
                Text = labelText,
                Location = new Point(20, yPos),
                Size = new Size(labelWidth, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            control.Location = new Point(180, yPos);
            control.Size = new Size(controlWidth, 25);
            control.Font = new Font("Segoe UI", 9);

            if (readOnly && control is TextBox textBox)
            {
                textBox.ReadOnly = true;
                textBox.BackColor = Color.FromArgb(240, 240, 240);
            }

            this.Controls.Add(label);
            this.Controls.Add(control);
            yPos += 40;
        }

        private void AddNumericControl(string labelText, ref int yPos, NumericUpDown numeric, decimal min, decimal max, decimal increment, int decimalPlaces)
        {
            var label = new Label
            {
                Text = labelText,
                Location = new Point(20, yPos),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            numeric.Location = new Point(180, yPos);
            numeric.Size = new Size(100, 25);
            numeric.Minimum = min;
            numeric.Maximum = max;
            numeric.Increment = increment;
            numeric.DecimalPlaces = decimalPlaces;
            numeric.Font = new Font("Segoe UI", 9);

            this.Controls.Add(label);
            this.Controls.Add(numeric);
            yPos += 35;
        }

        private void StyleButton(Button button)
        {
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor);
        }

        private void LoadRecordData()
        {
            dateTimePickerRecord.Value = FitnessRecord.RecordDate;
            numericRunning100m.Value = FitnessRecord.Running100m ?? 0;
            numericPullUps.Value = FitnessRecord.PullUps ?? 0;
            numericPushUps.Value = FitnessRecord.PushUps ?? 0;
            numericSquats.Value = FitnessRecord.Squats ?? 0;
            numericLongJump.Value = FitnessRecord.LongJump ?? 0;
            numericSwimming100m.Value = FitnessRecord.Swimming100m ?? 0;
            numericRunning1000m.Value = FitnessRecord.Running1000m ?? 0;
            comboBoxFitnessGroup.Text = FitnessRecord.FitnessGroup ?? "Основная";
            textBoxNotes.Text = FitnessRecord.Notes ?? "";
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            // Сохраняем данные
            FitnessRecord.RecordDate = dateTimePickerRecord.Value;
            FitnessRecord.Running100m = numericRunning100m.Value > 0 ? numericRunning100m.Value : (decimal?)null;
            FitnessRecord.PullUps = numericPullUps.Value > 0 ? (int)numericPullUps.Value : (int?)null;
            FitnessRecord.PushUps = numericPushUps.Value > 0 ? (int)numericPushUps.Value : (int?)null;
            FitnessRecord.Squats = numericSquats.Value > 0 ? (int)numericSquats.Value : (int?)null;
            FitnessRecord.LongJump = numericLongJump.Value > 0 ? numericLongJump.Value : (decimal?)null;
            FitnessRecord.Swimming100m = numericSwimming100m.Value > 0 ? numericSwimming100m.Value : (decimal?)null;
            FitnessRecord.Running1000m = numericRunning1000m.Value > 0 ? numericRunning1000m.Value : (decimal?)null;
            FitnessRecord.FitnessGroup = comboBoxFitnessGroup.Text;
            FitnessRecord.Notes = textBoxNotes.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCalculateNorms_Click(object sender, EventArgs e)
        {
            string message = "Нормативы ГТО (примерные):\n\n";
            message += "Бег 100м:\n";
            message += "  ♂ Золото: 13.5с, Серебро: 14.0с, Бронза: 14.6с\n";
            message += "  ♀ Золото: 16.0с, Серебро: 17.0с, Бронза: 17.5с\n\n";

            message += "Подтягивания:\n";
            message += "  ♂ Золото: 12 раз, Серебро: 10 раз, Бронза: 8 раз\n\n";

            message += "Прыжок в длину:\n";
            message += "  ♂ Золото: 4.30м, Серебро: 4.10м, Бронза: 3.80м\n";
            message += "  ♀ Золото: 3.50м, Серебро: 3.30м, Бронза: 3.10м\n\n";

            message += "Бег 1000м:\n";
            message += "  ♂ Золото: 3:30, Серебро: 3:50, Бронза: 4:10\n";
            message += "  ♀ Золото: 4:30, Серебро: 4:50, Бронза: 5:10";

            MessageBox.Show(message, "Нормативы ГТО", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
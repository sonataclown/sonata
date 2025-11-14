using PolesSUHealthManager.Models;
using System;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class HealthRecordEditForm : Form
    {
        private TextBox textBoxStudent;
        private DateTimePicker dateTimePickerRecord;
        private NumericUpDown numericHeight;
        private NumericUpDown numericWeight;
        private NumericUpDown numericSystolic;
        private NumericUpDown numericDiastolic;
        private NumericUpDown numericHeartRate;
        private TextBox textBoxChronicDiseases;
        private TextBox textBoxHealthGroup;
        private TextBox textBoxNotes;
        private Button buttonOK;
        private Button buttonCancel;
        private Button buttonCalculateBMI;
        private Label labelStudent, labelDate, labelHeight, labelWeight, labelPressure, labelHeartRate, labelChronic, labelHealthGroup, labelNotes;

        public HealthRecord HealthRecord { get; private set; }

        public HealthRecordEditForm(Student student)
        {
            HealthRecord = new HealthRecord
            {
                StudentId = student.StudentId,
                RecordDate = DateTime.Now
            };
            InitializeComponent();
            textBoxStudent.Text = student.FullName;
        }

        public HealthRecordEditForm(Student student, HealthRecord record)
        {
            HealthRecord = record;
            InitializeComponent();
            textBoxStudent.Text = student.FullName;
            LoadRecordData();
        }

        private void InitializeComponent()
        {
            // Создаем все контролы
            this.textBoxStudent = new TextBox();
            this.dateTimePickerRecord = new DateTimePicker();
            this.numericHeight = new NumericUpDown();
            this.numericWeight = new NumericUpDown();
            this.numericSystolic = new NumericUpDown();
            this.numericDiastolic = new NumericUpDown();
            this.numericHeartRate = new NumericUpDown();
            this.textBoxChronicDiseases = new TextBox();
            this.textBoxHealthGroup = new TextBox();
            this.textBoxNotes = new TextBox();
            this.buttonOK = new Button();
            this.buttonCancel = new Button();
            this.buttonCalculateBMI = new Button();

            // Создаем метки
            this.labelStudent = new Label(); this.labelStudent.Text = "Студент:";
            this.labelDate = new Label(); this.labelDate.Text = "Дата записи:";
            this.labelHeight = new Label(); this.labelHeight.Text = "Рост (см):";
            this.labelWeight = new Label(); this.labelWeight.Text = "Вес (кг):";
            this.labelPressure = new Label(); this.labelPressure.Text = "Давление:";
            this.labelHeartRate = new Label(); this.labelHeartRate.Text = "Пульс:";
            this.labelChronic = new Label(); this.labelChronic.Text = "Хронические заболевания:";
            this.labelHealthGroup = new Label(); this.labelHealthGroup.Text = "Группа здоровья:";
            this.labelNotes = new Label(); this.labelNotes.Text = "Примечания:";

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Медицинская запись";
            this.Size = new System.Drawing.Size(500, 550);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            // Расположение элементов (Y координаты)
            int y = 20;
            int labelWidth = 150;
            int controlWidth = 200;
            int height = 20;
            int spacing = 30;

            // Студент (только для просмотра)
            SetControlPosition(labelStudent, 20, y, labelWidth, height);
            SetControlPosition(textBoxStudent, 180, y, controlWidth, height);
            textBoxStudent.ReadOnly = true;
            y += spacing;

            // Дата записи
            SetControlPosition(labelDate, 20, y, labelWidth, height);
            SetControlPosition(dateTimePickerRecord, 180, y, controlWidth, height);
            y += spacing;

            // Рост и вес в одной строке
            SetControlPosition(labelHeight, 20, y, 80, height);
            SetControlPosition(numericHeight, 100, y, 80, height);
            numericHeight.Minimum = 100; numericHeight.Maximum = 250; numericHeight.Value = 170;

            SetControlPosition(labelWeight, 200, y, 80, height);
            SetControlPosition(numericWeight, 280, y, 80, height);
            numericWeight.Minimum = 30; numericWeight.Maximum = 200; numericWeight.Value = 70;
            y += spacing;

            // Давление в одной строке
            SetControlPosition(labelPressure, 20, y, labelWidth, height);
            SetControlPosition(numericSystolic, 180, y, 60, height);
            numericSystolic.Minimum = 60; numericSystolic.Maximum = 200; numericSystolic.Value = 120;

            Label labelSlash = new Label(); labelSlash.Text = "/"; labelSlash.Location = new System.Drawing.Point(245, y); labelSlash.Size = new System.Drawing.Size(10, height);
            this.Controls.Add(labelSlash);

            SetControlPosition(numericDiastolic, 255, y, 60, height);
            numericDiastolic.Minimum = 40; numericDiastolic.Maximum = 120; numericDiastolic.Value = 80;
            y += spacing;

            // Пульс
            SetControlPosition(labelHeartRate, 20, y, labelWidth, height);
            SetControlPosition(numericHeartRate, 180, y, 80, height);
            numericHeartRate.Minimum = 40; numericHeartRate.Maximum = 200; numericHeartRate.Value = 70;
            y += spacing;

            // Группа здоровья
            SetControlPosition(labelHealthGroup, 20, y, labelWidth, height);
            SetControlPosition(textBoxHealthGroup, 180, y, controlWidth, height);
            y += spacing;

            // Хронические заболевания
            SetControlPosition(labelChronic, 20, y, labelWidth, height);
            SetControlPosition(textBoxChronicDiseases, 180, y, controlWidth, 60);
            textBoxChronicDiseases.Multiline = true;
            y += 70;

            // Примечания
            SetControlPosition(labelNotes, 20, y, labelWidth, height);
            SetControlPosition(textBoxNotes, 180, y, controlWidth, 60);
            textBoxNotes.Multiline = true;
            y += 70;

            // Кнопка расчета ИМТ
            this.buttonCalculateBMI.Text = "Рассчитать ИМТ";
            this.buttonCalculateBMI.Location = new System.Drawing.Point(20, y);
            this.buttonCalculateBMI.Size = new System.Drawing.Size(120, 30);
            this.buttonCalculateBMI.Click += new EventHandler(this.buttonCalculateBMI_Click);

            // Кнопки OK и Отмена
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(180, y);
            this.buttonOK.Size = new System.Drawing.Size(80, 30);
            this.buttonOK.Click += new EventHandler(this.buttonOK_Click);

            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.Location = new System.Drawing.Point(270, y);
            this.buttonCancel.Size = new System.Drawing.Size(80, 30);
            this.buttonCancel.Click += new EventHandler(this.buttonCancel_Click);

            // Добавляем все элементы на форму
            AddAllControls();

            this.ResumeLayout(false);
        }

        private void SetControlPosition(Control control, int x, int y, int width, int height)
        {
            control.Location = new System.Drawing.Point(x, y);
            control.Size = new System.Drawing.Size(width, height);
        }

        private void AddAllControls()
        {
            this.Controls.AddRange(new Control[] {
                labelStudent, textBoxStudent,
                labelDate, dateTimePickerRecord,
                labelHeight, numericHeight,
                labelWeight, numericWeight,
                labelPressure, numericSystolic, numericDiastolic,
                labelHeartRate, numericHeartRate,
                labelHealthGroup, textBoxHealthGroup,
                labelChronic, textBoxChronicDiseases,
                labelNotes, textBoxNotes,
                buttonCalculateBMI, buttonOK, buttonCancel
            });
        }

        private void LoadRecordData()
        {
            dateTimePickerRecord.Value = HealthRecord.RecordDate;
            numericHeight.Value = HealthRecord.Height;
            numericWeight.Value = HealthRecord.Weight;
            numericSystolic.Value = HealthRecord.BloodPressureSystolic;
            numericDiastolic.Value = HealthRecord.BloodPressureDiastolic;
            numericHeartRate.Value = HealthRecord.HeartRate;
            textBoxHealthGroup.Text = HealthRecord.HealthGroup;
            textBoxChronicDiseases.Text = HealthRecord.ChronicDiseases;
            textBoxNotes.Text = HealthRecord.Notes;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            // Сохраняем данные
            HealthRecord.RecordDate = dateTimePickerRecord.Value;
            HealthRecord.Height = numericHeight.Value;
            HealthRecord.Weight = numericWeight.Value;
            HealthRecord.BloodPressureSystolic = (int)numericSystolic.Value;
            HealthRecord.BloodPressureDiastolic = (int)numericDiastolic.Value;
            HealthRecord.HeartRate = (int)numericHeartRate.Value;
            HealthRecord.HealthGroup = textBoxHealthGroup.Text;
            HealthRecord.ChronicDiseases = textBoxChronicDiseases.Text;
            HealthRecord.Notes = textBoxNotes.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void buttonCalculateBMI_Click(object sender, EventArgs e)
        {
            if (numericHeight.Value > 0 && numericWeight.Value > 0)
            {
                double heightInMeters = (double)numericHeight.Value / 100;
                double bmi = Math.Round((double)numericWeight.Value / (heightInMeters * heightInMeters), 2);

                string bmiCategory = GetBMICategory(bmi);

                MessageBox.Show($"Индекс массы тела: {bmi}\nКатегория: {bmiCategory}", "Результат ИМТ",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Введите рост и вес для расчета ИМТ", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string GetBMICategory(double bmi)
        {
            if (bmi < 18.5) return "Недостаточный вес";
            else if (bmi < 25) return "Нормальный вес";
            else if (bmi < 30) return "Избыточный вес";
            else return "Ожирение";
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
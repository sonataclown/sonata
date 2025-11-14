using System;
using System.Drawing;
using System.Windows.Forms;

namespace PolesSUHealthManager.Forms
{
    public partial class AboutForm : Form
    {
        private Label labelTitle;
        private Label labelDescription;
        private Label labelVersion;
        private Label labelDeveloper;
        private Label labelUniversity;
        private Button buttonOK;

        public AboutForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.labelTitle = new Label();
            this.labelDescription = new Label();
            this.labelVersion = new Label();
            this.labelDeveloper = new Label();
            this.labelUniversity = new Label();
            this.buttonOK = new Button();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "О программе";
            this.Size = new System.Drawing.Size(500, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            // Заголовок
            this.labelTitle.Text = "Управление показателями здоровья студентов";
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Size = new System.Drawing.Size(440, 25);
            this.labelTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            this.labelTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Университет
            this.labelUniversity.Text = "Полесский государственный университет";
            this.labelUniversity.Location = new System.Drawing.Point(20, 50);
            this.labelUniversity.Size = new System.Drawing.Size(440, 20);
            this.labelUniversity.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular);
            this.labelUniversity.TextAlign = ContentAlignment.MiddleCenter;

            // Описание
            this.labelDescription.Text = "Программное средство для учета и анализа медицинских показателей студентов университета. Система позволяет вести базу данных студентов, отслеживать их медицинские показатели, генерировать отчеты и анализировать данные о здоровье.";
            this.labelDescription.Location = new System.Drawing.Point(20, 90);
            this.labelDescription.Size = new System.Drawing.Size(440, 80);
            this.labelDescription.TextAlign = ContentAlignment.MiddleLeft;

            // Версия
            this.labelVersion.Text = "Версия: 1.0.0";
            this.labelVersion.Location = new System.Drawing.Point(20, 190);
            this.labelVersion.Size = new System.Drawing.Size(440, 20);
            this.labelVersion.TextAlign = ContentAlignment.MiddleLeft;
            this.labelVersion.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            // Разработчик
            this.labelDeveloper.Text = "Разработчик: [Ваше имя]";
            this.labelDeveloper.Location = new System.Drawing.Point(20, 220);
            this.labelDeveloper.Size = new System.Drawing.Size(440, 20);
            this.labelDeveloper.TextAlign = ContentAlignment.MiddleLeft;
            this.labelDeveloper.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            // Год
            Label labelYear = new Label();
            labelYear.Text = "2024";
            labelYear.Location = new System.Drawing.Point(20, 250);
            labelYear.Size = new System.Drawing.Size(440, 20);
            labelYear.TextAlign = ContentAlignment.MiddleLeft;
            labelYear.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular);

            // Кнопка OK
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(200, 280);
            this.buttonOK.Size = new System.Drawing.Size(80, 30);
            this.buttonOK.Click += new EventHandler(this.buttonOK_Click);

            this.Controls.AddRange(new Control[] {
                this.labelTitle,
                this.labelUniversity,
                this.labelDescription,
                this.labelVersion,
                this.labelDeveloper,
                labelYear,
                this.buttonOK
            });

            this.ResumeLayout(false);
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
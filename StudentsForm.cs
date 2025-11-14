using PolesSUHealthManager.Data;
using PolesSUHealthManager.Models;
using System;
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

        private AppDbContext _context;

        public StudentsForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadStudents();
        }

        private void InitializeComponent()
        {
            this.dataGridViewStudents = new DataGridView();
            this.buttonAdd = new Button();
            this.buttonEdit = new Button();
            this.buttonDelete = new Button();
            this.buttonRefresh = new Button();
            this.bindingSourceStudents = new BindingSource();

            // Настройка формы
            this.SuspendLayout();
            this.Text = "Управление студентами";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            // DataGridView для отображения студентов
            this.dataGridViewStudents.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewStudents.Size = new System.Drawing.Size(740, 350);
            this.dataGridViewStudents.AutoGenerateColumns = false;
            this.dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewStudents.ReadOnly = true;

            // Настраиваем колонки
            var columns = new[]
            {
                new DataGridViewTextBoxColumn { Name = "StudentId", HeaderText = "ID", DataPropertyName = "StudentId", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "FirstName", HeaderText = "Имя", DataPropertyName = "FirstName", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "LastName", HeaderText = "Фамилия", DataPropertyName = "LastName", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "GroupName", HeaderText = "Группа", DataPropertyName = "GroupName", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Faculty", HeaderText = "Факультет", DataPropertyName = "Faculty", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "DateOfBirth", HeaderText = "Дата рождения", DataPropertyName = "DateOfBirth", Width = 120 }
            };

            this.dataGridViewStudents.Columns.AddRange(columns);
            this.dataGridViewStudents.DataSource = bindingSourceStudents;

            // Кнопка "Добавить"
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.Location = new System.Drawing.Point(20, 390);
            this.buttonAdd.Size = new System.Drawing.Size(100, 30);
            this.buttonAdd.Click += new EventHandler(this.buttonAdd_Click);

            // Кнопка "Редактировать"
            this.buttonEdit.Text = "Редактировать";
            this.buttonEdit.Location = new System.Drawing.Point(130, 390);
            this.buttonEdit.Size = new System.Drawing.Size(100, 30);
            this.buttonEdit.Click += new EventHandler(this.buttonEdit_Click);

            // Кнопка "Удалить"
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.Location = new System.Drawing.Point(240, 390);
            this.buttonDelete.Size = new System.Drawing.Size(100, 30);
            this.buttonDelete.Click += new EventHandler(this.buttonDelete_Click);

            // Кнопка "Обновить"
            this.buttonRefresh.Text = "Обновить";
            this.buttonRefresh.Location = new System.Drawing.Point(350, 390);
            this.buttonRefresh.Size = new System.Drawing.Size(100, 30);
            this.buttonRefresh.Click += new EventHandler(this.buttonRefresh_Click);

            // Добавляем элементы на форму
            this.Controls.AddRange(new Control[] {
                this.dataGridViewStudents,
                this.buttonAdd,
                this.buttonEdit,
                this.buttonDelete,
                this.buttonRefresh
            });

            this.ResumeLayout(false);
        }

        private void LoadStudents()
        {
            try
            {
                var students = _context.Students.ToList();
                bindingSourceStudents.DataSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке студентов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                    MessageBox.Show("Студент успешно добавлен!", "Успех",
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

            var student = (Student)dataGridViewStudents.CurrentRow.DataBoundItem;
            var form = new StudentEditForm(student);
            if (form.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _context.SaveChanges();
                    LoadStudents();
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

            var student = (Student)dataGridViewStudents.CurrentRow.DataBoundItem;
            var result = MessageBox.Show($"Вы уверены, что хотите удалить студента {student.FirstName} {student.LastName}?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _context.Students.Remove(student);
                    _context.SaveChanges();
                    LoadStudents();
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
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
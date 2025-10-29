namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxPosition;
        private System.Windows.Forms.TextBox textBoxDepartment;
        private System.Windows.Forms.TextBox textBoxSalary;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelPosition;
        private System.Windows.Forms.Label labelDepartment;
        private System.Windows.Forms.Label labelSalary;
        private System.Windows.Forms.Label labelHireDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxPosition = new System.Windows.Forms.TextBox();
            this.textBoxDepartment = new System.Windows.Forms.TextBox();
            this.textBoxSalary = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.labelPosition = new System.Windows.Forms.Label();
            this.labelDepartment = new System.Windows.Forms.Label();
            this.labelSalary = new System.Windows.Forms.Label();
            this.labelHireDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // dataGridView1
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Size = new System.Drawing.Size(600, 200);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);

            // labelName
            this.labelName.Text = "ФИО:";
            this.labelName.Location = new System.Drawing.Point(12, 220);
            this.labelName.Size = new System.Drawing.Size(100, 20);

            // textBoxName
            this.textBoxName.Location = new System.Drawing.Point(120, 220);
            this.textBoxName.Size = new System.Drawing.Size(200, 22);

            // labelPosition
            this.labelPosition.Text = "Должность:";
            this.labelPosition.Location = new System.Drawing.Point(12, 250);
            this.labelPosition.Size = new System.Drawing.Size(100, 20);

            // textBoxPosition
            this.textBoxPosition.Location = new System.Drawing.Point(120, 250);
            this.textBoxPosition.Size = new System.Drawing.Size(200, 22);

            // labelDepartment
            this.labelDepartment.Text = "Отдел:";
            this.labelDepartment.Location = new System.Drawing.Point(12, 280);
            this.labelDepartment.Size = new System.Drawing.Size(100, 20);

            // textBoxDepartment
            this.textBoxDepartment.Location = new System.Drawing.Point(120, 280);
            this.textBoxDepartment.Size = new System.Drawing.Size(200, 22);

            // labelSalary
            this.labelSalary.Text = "Оклад:";
            this.labelSalary.Location = new System.Drawing.Point(12, 310);
            this.labelSalary.Size = new System.Drawing.Size(100, 20);

            // textBoxSalary
            this.textBoxSalary.Location = new System.Drawing.Point(120, 310);
            this.textBoxSalary.Size = new System.Drawing.Size(200, 22);

            // labelHireDate
            this.labelHireDate.Text = "Дата приема:";
            this.labelHireDate.Location = new System.Drawing.Point(12, 340);
            this.labelHireDate.Size = new System.Drawing.Size(100, 20);

            // dateTimePicker1
            this.dateTimePicker1.Location = new System.Drawing.Point(120, 340);
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);

            // btnAdd
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Location = new System.Drawing.Point(12, 380);
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.Location = new System.Drawing.Point(108, 380);
            this.btnEdit.Size = new System.Drawing.Size(100, 30);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Location = new System.Drawing.Point(214, 380);
            this.btnDelete.Size = new System.Drawing.Size(90, 30);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(640, 430);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelPosition);
            this.Controls.Add(this.textBoxPosition);
            this.Controls.Add(this.labelDepartment);
            this.Controls.Add(this.textBoxDepartment);
            this.Controls.Add(this.labelSalary);
            this.Controls.Add(this.textBoxSalary);
            this.Controls.Add(this.labelHireDate);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Name = "Form1";
            this.Text = "Учет сотрудников";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

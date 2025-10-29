using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string dbPath = "employees.db";
        private string connectionString => $"Data Source={dbPath};Version=3;";

        public Form1()
        {
            InitializeComponent();
            CreateDatabaseIfNotExists();
            LoadEmployees();
        }

        private void CreateDatabaseIfNotExists()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        CREATE TABLE Employees (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            FullName TEXT NOT NULL,
                            Position TEXT NOT NULL,
                            Department TEXT NOT NULL,
                            Salary REAL NOT NULL,
                            HireDate TEXT NOT NULL
                        );";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void LoadEmployees()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                SQLiteDataAdapter adapter = new SQLiteDataAdapter("SELECT * FROM Employees", conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;

                // Перевод заголовков столбцов
                if (dataGridView1.Columns.Contains("FullName"))
                    dataGridView1.Columns["FullName"].HeaderText = "ФИО";
                if (dataGridView1.Columns.Contains("Position"))
                    dataGridView1.Columns["Position"].HeaderText = "Должность";
                if (dataGridView1.Columns.Contains("Department"))
                    dataGridView1.Columns["Department"].HeaderText = "Отдел";
                if (dataGridView1.Columns.Contains("Salary"))
                    dataGridView1.Columns["Salary"].HeaderText = "Оклад";
                if (dataGridView1.Columns.Contains("HireDate"))
                    dataGridView1.Columns["HireDate"].HeaderText = "Дата приема";
            }
        }

        private void AddEmployee()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("INSERT INTO Employees (FullName, Position, Department, Salary, HireDate) VALUES (@name, @pos, @dept, @salary, @date)", conn))
                {
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@pos", textBoxPosition.Text);
                    cmd.Parameters.AddWithValue("@dept", textBoxDepartment.Text);
                    cmd.Parameters.AddWithValue("@salary", Convert.ToDouble(textBoxSalary.Text));
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }
            }
            LoadEmployees();
        }

        private void UpdateEmployee()
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("UPDATE Employees SET FullName=@name, Position=@pos, Department=@dept, Salary=@salary, HireDate=@date WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text);
                    cmd.Parameters.AddWithValue("@pos", textBoxPosition.Text);
                    cmd.Parameters.AddWithValue("@dept", textBoxDepartment.Text);
                    cmd.Parameters.AddWithValue("@salary", Convert.ToDouble(textBoxSalary.Text));
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadEmployees();
        }

        private void DeleteEmployee()
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                using (SQLiteCommand cmd = new SQLiteCommand("DELETE FROM Employees WHERE Id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadEmployees();
        }

        private void btnAdd_Click(object sender, EventArgs e) => AddEmployee();
        private void btnEdit_Click(object sender, EventArgs e) => UpdateEmployee();
        private void btnDelete_Click(object sender, EventArgs e) => DeleteEmployee();

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            textBoxName.Text = dataGridView1.CurrentRow.Cells["FullName"].Value?.ToString();
            textBoxPosition.Text = dataGridView1.CurrentRow.Cells["Position"].Value?.ToString();
            textBoxDepartment.Text = dataGridView1.CurrentRow.Cells["Department"].Value?.ToString();
            textBoxSalary.Text = dataGridView1.CurrentRow.Cells["Salary"].Value?.ToString();

            string dateText = dataGridView1.CurrentRow.Cells["HireDate"].Value?.ToString();
            DateTime parsedDate;
            if (DateTime.TryParse(dateText, out parsedDate))
            {
                dateTimePicker1.Value = parsedDate;
            }
            else
            {
                dateTimePicker1.Value = DateTime.Today;
            }
        }
    }
}

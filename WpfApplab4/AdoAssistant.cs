using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows;

namespace WpfApplab4
{
    public class AdoAssistant
    {
        private string dbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "students.db");

        private string ConnectionString =>
            $"Data Source={dbPath};Version=3;";

        public AdoAssistant()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
                SQLiteConnection.CreateFile(dbPath);

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Students (
                        RecordBookNumber TEXT PRIMARY KEY,
                        FullName TEXT,
                        GroupName TEXT,
                        Address TEXT
                    );
                    INSERT OR IGNORE INTO Students VALUES ('001', 'Іваненко Іван Іванович', 'КН-14', 'Київ, вул. Хрещатик 1');
                    INSERT OR IGNORE INTO Students VALUES ('002', 'Петренко Петро Петрович', 'КН-14', 'Львів, вул. Франка 5');
                    INSERT OR IGNORE INTO Students VALUES ('003', 'Сидоренко Олена Василівна', 'КН-24', 'Харків, вул. Сумська 10');
                ";
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable TableLoad()
        {
            var dt = new DataTable();
            try
            {
                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "SELECT RecordBookNumber, FullName, GroupName, Address FROM Students";
                    var adapter = new SQLiteDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення до БД: " + ex.Message);
            }
            return dt;
        }

        public void AddStudent(string recordBook, string fullName, string group, string address)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "INSERT INTO Students VALUES (@r, @f, @g, @a)";
                cmd.Parameters.AddWithValue("@r", recordBook);
                cmd.Parameters.AddWithValue("@f", fullName);
                cmd.Parameters.AddWithValue("@g", group);
                cmd.Parameters.AddWithValue("@a", address);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStudent(string recordBook, string fullName, string group, string address)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE Students SET FullName=@f, GroupName=@g, Address=@a WHERE RecordBookNumber=@r";
                cmd.Parameters.AddWithValue("@r", recordBook);
                cmd.Parameters.AddWithValue("@f", fullName);
                cmd.Parameters.AddWithValue("@g", group);
                cmd.Parameters.AddWithValue("@a", address);
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(string recordBook)
        {
            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                var cmd = connection.CreateCommand();
                cmd.CommandText = "DELETE FROM Students WHERE RecordBookNumber=@r";
                cmd.Parameters.AddWithValue("@r", recordBook);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
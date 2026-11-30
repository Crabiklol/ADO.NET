using System.Data;
using Dapper;
using System.Data.SQLite;

using var connection = new SQLiteConnection("Data Source= database.db");

connection.Execute(@"
    CREATE TABLE IF NOT EXIST Studentds (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        Name TEXT NOT NULL,
        Age INTEGER NOT NULL
    );
");

var students = new[]
{
    new { Name = "Алексей Смирнов", Age = 20 },
    new { Name = "Мария Иванова", Age = 19 },
    new { Name = "Дмитрий Петров", Age = 22 },
    new { Name = "Екатерина Сидорова", Age = 21 }
};

string insertCommand = " INSERT INTO Students(Name, Age) VALUES (@Name,@age);";

int rowsAffected = connection.Execute(insertCommand, students);

string updateCommand = "UPDATE Student SET age = @Age WHERE Id = @Id;";
connection.Execute(updateCommand, new { age = 21, Id = 1});

string deleteCommand = " DELETE FROM Students WHERE Id = @Id;";
connection.Execute(deleteCommand, new { Id =  1 });

string selectCommand = "SELECT * FROM Student;";
var studentsList = connection.Query<Student>(selectCommand).ToList();

string selectStudentCommand = " SELECT * FROM Students WHERE Id = @Id;";

var student = connection.QueryFirstOrDefault<Student>(selectStudentCommand,new {Id = 1 });


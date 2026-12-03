using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;


public class Car
{
    public int Id { get; set; }
    public required string Make { get; set; }  
    public required string Model { get; set; } 
    public int Year { get; set; }              
    public decimal Price { get; set; }        

    
    public override string ToString()
    {
        return $"[ID: {Id}] {Make} {Model} ({Year} г.) — {Price:C}";
    }
}


public class CarRepository
{
    private readonly string _connectionString;

    public CarRepository(string connectionString)
    {
        _connectionString = connectionString;
        InitializeDatabase();
    }

    
    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = @"
            CREATE TABLE IF NOT EXISTS Cars (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Make TEXT NOT NULL,
                Model TEXT NOT NULL,
                Year INTEGER NOT NULL,
                Price REAL NOT NULL
            );";
        using var command = new SqliteCommand(query, connection);
        command.ExecuteNonQuery();
    }

    
    public void Add(Car car)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "INSERT INTO Cars (Make, Model, Year, Price) VALUES (@Make, @Model, @Year, @Price);";
        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Make", car.Make);
        command.Parameters.AddWithValue("@Model", car.Model);
        command.Parameters.AddWithValue("@Year", car.Year);
        command.Parameters.AddWithValue("@Price", car.Price);
        command.ExecuteNonQuery();
    }

    
    public List<Car> GetAll()
    {
        var cars = new List<Car>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "SELECT Id, Make, Model, Year, Price FROM Cars;";
        using var command = new SqliteCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            cars.Add(new Car
            {
                Id = reader.GetInt32(0),
                Make = reader.GetString(1),
                Model = reader.GetString(2),
                Year = reader.GetInt32(3),
                Price = reader.GetDecimal(4)
            });
        }
        return cars;
    }

    
    public void Update(Car car)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "UPDATE Cars SET Make = @Make, Model = @Model, Year = @Year, Price = @Price WHERE Id = @Id;";
        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Make", car.Make);
        command.Parameters.AddWithValue("@Model", car.Model);
        command.Parameters.AddWithValue("@Year", car.Year);
        command.Parameters.AddWithValue("@Price", car.Price);
        command.Parameters.AddWithValue("@Id", car.Id);
        command.ExecuteNonQuery();
    }

    
    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string query = "DELETE FROM Cars WHERE Id = @Id;";
        using var command = new SqliteCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.ExecuteNonQuery();
    }
}


class Program
{
    static void Main()
    {
        
        string connectionString = "Data Source=cars.db";
        var repository = new CarRepository(connectionString);

        Console.WriteLine("=== 1. Инициализация БД и добавление 3-х автомобилей ===");
        repository.Add(new Car { Make = "Toyota", Model = "Camry", Year = 2020, Price = 2_500_000 });
        repository.Add(new Car { Make = "BMW", Model = "X5", Year = 2021, Price = 5_500_000 });
        repository.Add(new Car { Make = "Lada", Model = "Vesta", Year = 2019, Price = 900_000 });

        Console.WriteLine("\n=== 2. Вывод списка всех автомобилей ===");
        PrintCars(repository.GetAll());

        Console.WriteLine("\n=== 3. Изменение цены и модели у одного из авто (ID = 1) ===");
        var carToUpdate = repository.GetAll().Find(c => c.Id == 1);
        if (carToUpdate != null)
        {
            carToUpdate.Model = "Camry Hybrid";
            carToUpdate.Price = 2_800_000;
            repository.Update(carToUpdate);
            Console.WriteLine("Автомобиль успешно обновлен.");
        }

        Console.WriteLine("\n=== 4. Удаление одного автомобиля (ID = 2) ===");
        repository.Delete(2);
        Console.WriteLine("Автомобиль успешно удален.");

        Console.WriteLine("\n=== 5. Вывод нового списка автомобилей ===");
        PrintCars(repository.GetAll());
    }

    
    static void PrintCars(List<Car> cars)
    {
        if (cars.Count == 0)
        {
            Console.WriteLine("Список автомобилей пуст.");
            return;
        }
        foreach (var car in cars)
        {
            Console.WriteLine(car.ToString());
        }
    }
}

using System;
using System.Data;
using Microsoft.Data.SqlClient; 

namespace StoreInventory
{
    class Program
    {
        
        static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=StoreDB;Trusted_Connection=True;";

        static void Main(string[] args)
        {
            
            DataSet storeDataSet = new DataSet("StoreDB");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
               
                string catQuery = "SELECT Id, Name FROM Categories";
                SqlDataAdapter catAdapter = new SqlDataAdapter(catQuery, connection);
                catAdapter.Fill(storeDataSet, "Categories");

               
                string prodQuery = "SELECT Id, Title, Price, CategoryId FROM Products";
                SqlDataAdapter prodAdapter = new SqlDataAdapter(prodQuery, connection);
                prodAdapter.Fill(storeDataSet, "Products");

                
                storeDataSet.Tables["Categories"].PrimaryKey = new DataColumn[] { storeDataSet.Tables["Categories"].Columns["Id"] };
                storeDataSet.Tables["Products"].PrimaryKey = new DataColumn[] { storeDataSet.Tables["Products"].Columns["Id"] };

               
                DataColumn parentColumn = storeDataSet.Tables["Categories"].Columns["Id"];
                DataColumn childColumn = storeDataSet.Tables["Products"].Columns["CategoryId"];
                DataRelation relation = new DataRelation("CategoryProducts", parentColumn, childColumn);

                
                storeDataSet.Relations.Add(relation);

                
                Console.WriteLine("--- 3. Работа с данными в памяти ---");

               
                DataRow newRow = storeDataSet.Tables["Products"].NewRow();
                newRow["Title"] = "Планшет";
                newRow["Price"] = 25000.00m;
                newRow["CategoryId"] = 1; 
                storeDataSet.Tables["Products"].Rows.Add(newRow);
                Console.WriteLine($"[Добавление] Товар 'Планшет'. RowState: {newRow.RowState}"); 

                
                DataRow editRow = storeDataSet.Tables["Products"].Rows.Find(1);
                if (editRow != null)
                {
                    editRow["Price"] = 52000.00m;
                    Console.WriteLine($"[Редактирование] Товар Id=1. RowState: {editRow.RowState}"); 
                }

                
                DataRow deleteRow = storeDataSet.Tables["Products"].Rows.Find(4);
                if (deleteRow != null)
                {
                    deleteRow.Delete();
                    Console.WriteLine($"[Удаление] Товар Id=4. RowState: {deleteRow.RowState}");
                }

               
                DataView dv = new DataView(storeDataSet.Tables["Products"]);
                dv.RowFilter = "Price > 1000";
                Console.WriteLine("\n--- Товары дороже 1000 руб. (DataView) ---");
                foreach (DataRowView rowView in dv)
                {
                    Console.WriteLine($"Id: {rowView["Id"]}, Название: {rowView["Title"]}, Цена: {rowView["Price"]}");
                }


                object totalSum = storeDataSet.Tables["Products"].Compute("SUM(Price)", "");
                Console.WriteLine($"\nОбщая стоимость товаров на складе: {totalSum} руб.");


                Console.WriteLine("\n--- 4. Синхронизация с БД ---");

      
                SqlCommandBuilder builder = new SqlCommandBuilder(prodAdapter);

             
                prodAdapter.InsertCommand = builder.GetInsertCommand();
                prodAdapter.UpdateCommand = builder.GetUpdateCommand();
                prodAdapter.DeleteCommand = builder.GetDeleteCommand();

                int rowsAffected = prodAdapter.Update(storeDataSet, "Products");
                Console.WriteLine($"Синхронизировано строк в БД: {rowsAffected}");

                Console.WriteLine($"[Проверка] RowState добавленного товара после Update: {newRow.RowState}");
                Console.WriteLine($"[Проверка] RowState измененного товара после Update: {editRow.RowState}");
                Console.WriteLine($"[Проверка] RowState удаленного товара после Update: {deleteRow.RowState}"); 
            }

            Console.WriteLine("\nГотово! Проверьте данные в СУБД через SELECT * FROM Products.");
            Console.ReadLine();
        }
    }
}

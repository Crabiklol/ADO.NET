using System.Data;
using System.Data.Common;
using System.Data.SQLite;

var db = new DataSet("Library");

var authorTable = new DataTable("Authors");

var authorId = new DataColumn("Id", typeof(int))
{
    AutoIncrement = true,
    AutoIncrementSeed = 1,
    AutoIncrementStep = 1
};
authorTable.Columns.Add(authorId);
authorTable.PrimaryKey = [authorTable.Columns["ID"]!];

var authorName = new DataColumn("Name", typeof(string))
{
    AllowDBNull = false,
    MaxLength = 99
};
authorTable.Columns.Add(authorName);
authorTable.Columns.Add("Country", typeof(string));

authorTable.Rows.Add(null, "Александр Пушкин", "Россия");
authorTable.Rows.Add(null, "Сунь Цзы", "Китай");

var bookTable = new DataTable();
var bookId = new DataColumn("Id", typeof(int))
{
    AutoIncrement = true,
    AutoIncrementSeed = 1,
    AutoIncrementStep = 1
};
bookTable.Columns.Add(bookId);
bookTable.PrimaryKey = [bookTable.Columns["Id"]!];

var bookTitle = new DataColumn("Title", typeof(string))
{
    AllowDBNull = false
};
bookTable.Columns.Add(bookTitle);

bookTable.Columns.Add("Year", typeof(int));
bookTable.Columns.Add("AuthorId", typeof(int));

bookTable.Rows.Add(null, "Капитанская дочка", 1836);
bookTable.Rows.Add(null, "Искуство войны", 514);

db.Tables.Add(authorTable);
db.Tables.Add(bookTable);


using var connectiom = new SQLiteConnection("Data Source=library.db;");
connectiom.Open();
var authorAdapter = new SQLiteDataAdapter("SELECT Id,Name, Country FROM Authors",connection);
authorAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
using var authorBuilder = new SQLiteCommandBuilder(authorAdapter);

authorAdapter.Update(authorTable);

authorAdapter.Fill(db, "Authors");

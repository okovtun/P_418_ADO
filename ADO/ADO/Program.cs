using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//ADO.NET
//ADO - ActiveX Data Objects
using System.Data.SqlClient;

namespace ADO
{
	class Program
	{
#if STATIC
		static SqlConnection connection; 
#endif
		static void Main(string[] args)
		{
			string connection_string = "Data Source=DESKTOP-QHG18FL\\SQLEXPRESS;Initial Catalog=P_418_ADO_Movies;Integrated Security=True;Connect Timeout=3;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
			Connector connector = new Connector(connection_string);
			connector.Insert
				(
				"Movies",
				"movie_id,title,release_date,director",
				$"{connector.GetNextPrimaryKey("Movies")},N'Titanic',N'1997-11-01',1"
				);
			connector.Select("*", "Directors");
			connector.Select("title,release_date,first_name,last_name", "Movies,Directors", "director=director_id");

			Console.WriteLine("\n==========================================================\n");
			Connector academy_connector = new Connector("Data Source=DESKTOP-QHG18FL\\SQLEXPRESS;Initial Catalog=P_418_Import;Integrated Security=True;Connect Timeout=3;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");
			academy_connector.Select("*", "Directions");
			academy_connector.Select("*", "Disciplines");
#if STATIC
			connection = new SqlConnection(connection_string);
			Console.WriteLine(connection_string);

			Console.WriteLine(GetPrimaryKeyColumnName("Directors"));
			Console.WriteLine(GetPrimaryKeyColumnName("Movies"));
			Console.WriteLine(GetLastPrimaryKey("Directors"));
			Console.WriteLine(GetLastPrimaryKey("Movies"));
			Console.WriteLine(GetNextPrimaryKey("Directors"));
			Console.WriteLine(GetNextPrimaryKey("Movies"));
			//Insert($"INSERT Movies(movie_id,title,release_date,director) VALUES ({GetNextPrimaryKey("Movies")},N'Avatar',N'2009-12-10',1)");
			Insert("Movies", $"movie_id,title,release_date,director", $"{GetNextPrimaryKey("movies")},N'Aliens',N'1986-07-18',1");
			//Insert("Movies", $"movie_id,title,release_date,director", $"{GetNextPrimaryKey("movies")},N'Avatar',N'2009-12-10',1");

			Select("SELECT * FROM Directors");
			Console.WriteLine($"Количество режиссеров: {Scalar("SELECT COUNT(*) FROM Directors")}");

			Select("SELECT * FROM Movies");
			Console.WriteLine($"Количество режиссеров: {Scalar("SELECT COUNT(*) FROM Movies")}");

			//Console.WriteLine("======================================================================");
			//Select("title,first_name,last_name", "Movies,Directors", "director=director_id");
			//Console.WriteLine("----------------------------------------------------------------------");
			//Select("SELECT title, first_name, last_name FROM Movies JOIN Directors ON (director=director_id)");
			//Console.WriteLine("======================================================================");

#endif
#if ALL_IN_MAIN
			string cmd = "SELECT * FROM Directors";
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();

			SqlDataReader reader = command.ExecuteReader();
			for (int i = 0; i < reader.FieldCount; i++)
				Console.Write($"{reader.GetName(i)}\t");
			Console.WriteLine();
			while (reader.Read())
			{
				//Console.WriteLine($"{reader[0]} {reader[1]} {reader[2]}");
				for (int i = 0; i < reader.FieldCount; i++)
					Console.Write($"{reader[i]}\t\t");
				Console.WriteLine();
			}
			reader.Close();
			command.CommandText = "SELECT COUNT(*) FROM Directors";
			int directors_count = (int)command.ExecuteScalar();
			Console.WriteLine($"Количество режиссеров: {directors_count}");
			Console.WriteLine();

			command.CommandText =
"SELECT title,release_date,first_name,last_name FROM Movies JOIN Directors ON (director=director_id)";
			reader = command.ExecuteReader();
			for (int i = 0; i < reader.FieldCount; i++) Console.Write($"{reader.GetName(i)}\t\t");
			Console.WriteLine();
			while (reader.Read())
			{
				//Console.WriteLine($"{reader[0]} {reader[1]} {reader[2]} {reader[3]} {reader[4]} {reader[5]} {reader[6]}");
				for (int i = 0; i < reader.FieldCount; i++) Console.Write($"{reader[i]}\t");
				Console.WriteLine();
			}
			reader.Close();
			command.CommandText = "SELECT COUNT(*) FROM Movies";
			int movies_count = (int)command.ExecuteScalar();
			Console.WriteLine($"Количество фильмов: {movies_count}");
			connection.Close(); 
#endif

		}
#if STATIC
		public static void Insert(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();
			command.ExecuteNonQuery();
			connection.Close();
		}
		public static void Insert(string table, string columns, string values)
		{
			string[] split_columns = columns.Split(',');
			string[] split_values = values.Split(',');
			if (split_columns.Length != split_values.Length) return;
			string condition = "";
			for (int i = 1; i < split_values.Length; i++)
			{
				condition += $"{split_columns[i]}={split_values[i]}";
				if (i != split_values.Length - 1) condition += " AND ";
			}
			if (Scalar($"SELECT {GetPrimaryKeyColumnName(table)} FROM {table} WHERE {condition} ") == null)
				Insert($"INSERT {table}({columns}) VALUES ({values})");
		}
		public static void Select(string columns, string tables, string condition = "")
		{
			string cmd = $"SELECT {columns} FROM {tables}";
			if (condition != "") cmd += $" WHERE {condition}";
			Select(cmd);
		}
		public static void Select(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();
			SqlDataReader reader = command.ExecuteReader();

			for (int i = 0; i < reader.FieldCount; i++) Console.Write($"{reader.GetName(i)}\t\t");
			Console.WriteLine();
			while (reader.Read())
			{
				//Console.WriteLine($"{reader[0]} {reader[1]} {reader[2]} {reader[3]} {reader[4]} {reader[5]} {reader[6]}");
				for (int i = 0; i < reader.FieldCount; i++) Console.Write($"{reader[i]}\t");
				Console.WriteLine();
			}

			reader.Close();
			connection.Close();
		}
		public static object Scalar(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();
			object scalar_value = command.ExecuteScalar();
			connection.Close();
			return scalar_value;
		}
		public static string GetPrimaryKeyColumnName(string table)
		{
			//RAW string - сохраняет все пробелыи переносы, нужна для точного форматирования.
			string cmd =
$@"
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE
WHERE CONSTRAINT_NAME = 
(
	SELECT	CONSTRAINT_NAME
	FROM	INFORMATION_SCHEMA.TABLE_CONSTRAINTS
	WHERE	TABLE_NAME = N'{table}'
	AND		CONSTRAINT_TYPE = N'PRIMARY KEY'
)
";
			return Scalar(cmd).ToString();
		}
		public static int GetLastPrimaryKey(string table)
		{
			return (int)Scalar($"SELECT MAX({GetPrimaryKeyColumnName(table)}) FROM {table}");
		}
		public static int GetNextPrimaryKey(string table)
		{
			return GetLastPrimaryKey(table) + 1;
		} 
#endif
	}
}

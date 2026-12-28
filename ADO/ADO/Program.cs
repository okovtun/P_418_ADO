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
		static SqlConnection connection;
		static void Main(string[] args)
		{
			string connection_string = "Data Source=DESKTOP-QHG18FL\\SQLEXPRESS;Initial Catalog=P_418_ADO_Movies;Integrated Security=True;Connect Timeout=3;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
			connection = new SqlConnection(connection_string);
			Console.WriteLine(connection_string);

			Select("SELECT * FROM Directors");
			Console.WriteLine($"Количество режиссеров: {Scalar("SELECT COUNT(*) FROM Directors")}");

			Select("SELECT * FROM Movies");
			Console.WriteLine($"Количество режиссеров: {Scalar("SELECT COUNT(*) FROM Movies")}");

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
		public static void Select(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd,connection);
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
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace ADO
{
	class Connector
	{
		SqlConnection connection;
		string connection_string;
		public Connector(string connection_string)
		{
			this.connection_string = connection_string;
			connection = new SqlConnection(connection_string);
			Console.WriteLine(this.connection_string);
		}
		public void Insert(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();
			command.ExecuteNonQuery();
			connection.Close();
		}
		public void Insert(string table, string columns, string values)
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
		public void Select(string columns, string tables, string condition = "")
		{
			string cmd = $"SELECT {columns} FROM {tables}";
			if (condition != "") cmd += $" WHERE {condition}";
			Select(cmd);
		}
		public void Select(string cmd)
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
		public object Scalar(string cmd)
		{
			SqlCommand command = new SqlCommand(cmd, connection);
			connection.Open();
			object scalar_value = command.ExecuteScalar();
			connection.Close();
			return scalar_value;
		}
		public string GetPrimaryKeyColumnName(string table)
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
		public int GetLastPrimaryKey(string table)
		{
			return (int)Scalar($"SELECT MAX({GetPrimaryKeyColumnName(table)}) FROM {table}");
		}
		public int GetNextPrimaryKey(string table)
		{
			return GetLastPrimaryKey(table) + 1;
		}
	}
}

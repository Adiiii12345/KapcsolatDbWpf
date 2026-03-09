using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KapcsolatDbWpf
{
	public class Db
	{
		public const string ConnectionString =
			"Server=localhost;Port=3306;Database=kapcsolatdb;User ID=root;Password=;";

		public static List<Contact> LoadAllContacts()
		{
			List<Contact> result = new List<Contact>();

			string sql = "SELECT id, name, email, phone, city, note FROM contacts";
			var connection = new MySqlConnection(ConnectionString);
			connection.Open();
			Console.WriteLine("A konneckio megvan");
			var cmd = new MySqlCommand(sql, connection);

			var reader = cmd.ExecuteReader();


			while (reader.Read())
			{
				int id = reader.GetInt32("id");
				string name = reader.GetString("name");
				string email = reader.GetString("email");
				string? phone = null;
				if (!reader.IsDBNull(reader.GetOrdinal("phone")))
				{
					phone = reader.GetString("phone");
				}
				string city = reader.GetString("city");
				string? note = null;
				if (!reader.IsDBNull(reader.GetOrdinal("note")))
				{
					note = reader.GetString("note");
				}
				result.Add(new Contact(id, name, email, phone, city, note));
			}

			return result;
		}

		public static bool DeleteContact(int id)
		{
			try
			{
				var conn = new MySqlConnection(ConnectionString);
				conn.Open();
				var cmd = new MySqlCommand("DELETE FROM contacts WHERE id=@id", conn);
				cmd.Parameters.AddWithValue("id", id);
				return cmd.ExecuteNonQuery() > 0;
			}
			catch { return false; }
		}
	}
}
	

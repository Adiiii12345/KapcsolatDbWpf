using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KapcsolatDbWpf
{
	public class Statisztika
	{

		public List<Contact> Contacts = new List<Contact>();
		public Statisztika()
		{
			try
			{
				Contacts = Db.LoadAllContacts();
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Adatbázis hiba van {ex.Message}");
			}

			ElsoFeladat();
			MasodikFeladat();
			HarmadikFeladat();
			NegyedikFeladat();
			OtodikFeladat();

		}

		public void ElsoFeladat()
		{
			Console.WriteLine($"Kapcsolat tartók száma: {Contacts.Count}");
		}


		public void MasodikFeladat()
		{
			int notelo = 0;
			for (int i = 0; i < Contacts.Count; i++)
			{
				if (Contacts[i].Phone == null)
				{
					notelo++;
				}
			}
			Console.WriteLine($"Telefonszám nélküliek száma:{notelo}");
		}

		public void HarmadikFeladat()
		{
			Console.WriteLine("Budapesti Kapcsolattartók:");
			for (int i = 0; i < Contacts.Count; i++)
			{
				if (Contacts[i].City == "Budapest")
				{
					Console.WriteLine(Contacts[i].Name);
				}
			}
		}

		public void NegyedikFeladat()
		{
			Console.WriteLine("Leghosszabb kapcsolattartó neve:");
			Contact longestName = Contacts[0];
			for (int i = 0; i < Contacts.Count; i++)
			{
				longestName = Contacts[i];
			}
			Console.WriteLine($"Leghisszabb nevű kapcsolattartó:{longestName.Name}");
		}


		public void OtodikFeladat()
		{
			Console.WriteLine("Adj meg egy várost");
			string city = Console.ReadLine() ?? "";
			int cityCount = 0;
			for(int i = 0;i < Contacts.Count; i++)
			{
				if (Contacts[i].City.Equals(city))
				{
					cityCount++;
				}
			}
			Console.WriteLine($"Ebben a városban {city} :   { cityCount}");


		}
	}
}

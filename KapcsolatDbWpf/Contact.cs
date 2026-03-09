using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KapcsolatDbWpf
{
	public class Contact
	{
		public Contact(int id, string name, string email, string? phone, string city, string? note)
		{
			Id = id;
			Name = name;
			Email = email;
			Phone = phone;
			City = city;
			Note = note;
		}

		public int Id { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public string? Phone { get; set; }
		public string City { get; set; }
		public string? Note { get; set; }


	}
}

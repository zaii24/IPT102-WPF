using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainMajani.Models
{
	public class RoomModel
	{
		public int RoomId { get; set; }
		public int RoomNumber { get; set; }
		public string? RoomType { get; set; }
		public int Capacity { get; set; }

		// Parameterless constructor for Dapper materialization
		public RoomModel()
		{
		}

		// Constructor with int parameters
		public RoomModel(int roomID, int roomNumber, string? roomType, int capacity)
		{
			RoomId = roomID;
			RoomNumber = roomNumber;
			RoomType = roomType;
			Capacity = capacity;
		}
	}
}

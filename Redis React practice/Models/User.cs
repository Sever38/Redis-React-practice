using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Redis_React_practice.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Redis_React_practice.Models
{
	
	public class User
	{
		
		public int Id { get; set; } 
		public string Name { get; set; } = string.Empty;
		//[DataType(DataType.Date)]
		public string Age { get; set; }

	}
	
}

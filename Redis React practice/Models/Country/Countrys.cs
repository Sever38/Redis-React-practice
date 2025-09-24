using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Redis_React_practice.Models.Socks;

namespace Redis_React_practice.Models.Country
{
	public class Countrys
	{
		public int Id { get; set; }
		public string Name { get; set; }
		[ValidateNever]
		public ICollection<Sock> Socks { get;} = new List<Sock>(); 


	}
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Redis_React_practice.Models.Socks
{
	public class ColorSock
	{
		public int Id { get; set; }
		public string ColorName { get; set; }
		[ValidateNever]
		public ICollection<Sock> Socks { get; } = new List<Sock>();
	}
}

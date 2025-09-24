using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Redis_React_practice.Models.Socks
{
	public class SizeSocks
	{
		public int	Id { get; set; }
		public int Size { get; set; }
		[ValidateNever]
		public ICollection<Sock> Socks { get; } = new List<Sock>();
	}
}

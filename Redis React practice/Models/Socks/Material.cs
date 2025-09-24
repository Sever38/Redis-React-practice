using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Redis_React_practice.Models.Socks
{
	public class Material
	{
		public int Id { get; set; }
		public string MaterialName { get; set; }
		[ValidateNever]
		public ICollection<Sock> Socks { get; } = new List<Sock>();
	}
}

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Redis_React_practice.Models.Country;
using System.ComponentModel.DataAnnotations.Schema;

namespace Redis_React_practice.Models.Socks
{
	public class Sock
	{
		
		public int Id {  get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public double Price { get; set; }		
		public int CountrysId { get; set; }
		[ValidateNever]
		[ForeignKey(nameof(CountrysId))]
		public Countrys Countrys { get; set; }		
		public int SizeSocksId { get; set; }
		[ValidateNever]
		[ForeignKey(nameof(SizeSocksId))]
		public SizeSocks SizeSocks { get; set; }		
		public int MaterialId { get; set; }
		[ValidateNever]
		[ForeignKey(nameof(MaterialId))]
		public Material Material { get; set; }		
		public int ColorSockId { get; set; }
		[ValidateNever]
		[ForeignKey(nameof(ColorSockId))]
		public ColorSock ColorSock { get; set; }

	}
}

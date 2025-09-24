using Microsoft.EntityFrameworkCore;
using Redis_React_practice.Models;
using Redis_React_practice.Models.Country;
using Redis_React_practice.Models.Socks;

namespace Redis_React_practice
{	
		public class ApplicationContext : DbContext
		{
		public DbSet<User> User { get; set; }
		public DbSet<Countrys> Countrys { get; set; }
		public DbSet<ColorSock> ColorSock { get; set; }
		public DbSet<Material> Material { get; set; }
		public DbSet<SizeSocks> SizeSocks { get; set; }
		public DbSet<Sock> Socks { get; set; }
		public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) 
		{
			
			//Database.EnsureDeleted();
			//Database.EnsureCreated();
		}
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Sock>()
				.HasOne(p => p.Countrys)
				.WithMany(p => p.Socks)
				.HasForeignKey(p => p.CountrysId)
				.OnDelete(DeleteBehavior.Cascade);
			modelBuilder.Entity<Sock>()
				.HasOne(p => p.ColorSock)
				.WithMany(p => p.Socks)
				.HasForeignKey(p => p.ColorSockId)
				.OnDelete(DeleteBehavior.Cascade);
			modelBuilder.Entity<Sock>()
				.HasOne(p => p.Material)
				.WithMany(p => p.Socks)
				.HasForeignKey(p => p.MaterialId)
				.OnDelete(DeleteBehavior.Cascade);
			modelBuilder.Entity<Sock>()
				.HasOne(p => p.SizeSocks)
				.WithMany(p => p.Socks)
				.HasForeignKey(p => p.SizeSocksId)
				.OnDelete(DeleteBehavior.Cascade);
			modelBuilder.Entity<User>().HasData(
				new User { Id = 1, Name = "Tom", Age = "11/12/2000" },
				new User { Id = 2, Name = "Alice", Age = "01/06/2008" },
				new User { Id = 3, Name = "Mark", Age = "10/12/2010" }
				);
			modelBuilder.Entity<Countrys>().HasData(
				new Countrys { Id = 1, Name = "China" },
				new Countrys { Id = 2, Name = "Uzbekistan" }
				);
			modelBuilder.Entity<ColorSock>().HasData(
				new ColorSock { Id = 1, ColorName = "Black" },
				new ColorSock { Id = 2, ColorName = "White" }
				);
			modelBuilder.Entity<Material>().HasData(
				new Material { Id = 1, MaterialName = "Cotton" },
				new Material { Id = 2, MaterialName = "Synthetics" }
			);
			modelBuilder.Entity<SizeSocks>().HasData(
			new SizeSocks { Id = 1, Size = 40 },
			new SizeSocks { Id = 2, Size = 41 }
			);
			base.OnModelCreating(modelBuilder);
			modelBuilder.SeedSocks();

		//	modelBuilder.Entity<Sock>().HasData(
		//new Sock { Id = 1, Name = "Нойк", CountrysId = 1, ColorSockId = 1, MaterialId = 1, Description = "Вай хороший носок слушай, но один", SizeSocksId = 1, Price = 30 },
		//new Sock { Id = 2, Name = "Адибос", CountrysId = 2, ColorSockId = 2, MaterialId = 2, Description = "Это не хорошие носки, но их два", SizeSocksId = 2,  Price = 10 }
		//);

		}
	}
	}

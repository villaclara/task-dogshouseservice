using DoggoService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DoggoService.API.DB;

public class ApplicationDbContext : DbContext
{
	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

	public DbSet<Dog> Dogs { get; set; } = null!;

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Using Fluent Api to create a database schema.
		modelBuilder.Entity<Dog>(builder =>
		{
			builder.HasKey(x => x.Name);

			builder.Property(x => x.Name)
				.HasColumnName("name")
				.HasMaxLength(100)
				.IsRequired();

			builder.Property(x => x.Color)
				.HasColumnName("color")
				.HasMaxLength(100)
				.IsRequired();

			builder.Property(x => x.TailLength)
				.HasColumnName("tail_length")
				.IsRequired();

			builder.Property(x => x.Weight)
				.HasColumnName("weight")
				.IsRequired();
		});
	}
}

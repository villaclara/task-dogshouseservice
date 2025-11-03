using DoggoService.API.Models;

namespace DoggoService.API.DB;

public static class SeedData
{
	public static async Task Seed(ApplicationDbContext ctx)
	{
		await ctx.Database.EnsureDeletedAsync();
		await ctx.Database.EnsureCreatedAsync();

		var dogs = new List<Dog>
		{
			new()
			{
				Name = "Neo",
				Color = "red&amber",
				TailLength = 22,
				Weight = 32
			},
			new()
			{
				Name = "Jessy",
				Color = "black&white",
				TailLength = 7,
				Weight = 14
			},
			new()
			{
				Name = "Buddy",
				Color = "golden",
				TailLength = 18,
				Weight = 28
			},
			new()
			{
				Name = "Luna",
				Color = "white&cream",
				TailLength = 12,
				Weight = 20
			},
			new()
			{
				Name = "Rocky",
				Color = "brown",
				TailLength = 15,
				Weight = 25
			},
			new()
			{
				Name = "Bella",
				Color = "black&tan",
				TailLength = 10,
				Weight = 19
			},
			new()
			{
				Name = "Max",
				Color = "grey",
				TailLength = 13,
				Weight = 23
			},
			new()
			{
				Name = "Daisy",
				Color = "white&brown",
				TailLength = 9,
				Weight = 16
			}
		};

		await ctx.AddRangeAsync(dogs);
		await ctx.SaveChangesAsync();
	}
}

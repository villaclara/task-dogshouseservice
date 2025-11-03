using DoggoService.API.DB;
using DoggoService.API.Models;
using DoggoService.API.Services;
using Microsoft.EntityFrameworkCore;

namespace DoggoService.Tests;

public static class TestSetup
{
	// Get ready to use IDogsService with db (in memory db) sedeed.
	public static IDogsService CreateServiceWithData_inmemorydb()
	{
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;

		var context = new ApplicationDbContext(options);
		context.Database.EnsureCreated();

		context.Dogs.AddRange(GetDogsList());
		context.SaveChanges();

		return new DogsService(context);
	}

	// Get ready to use IDogService with db (sql server local db) seeded.
	// Is used to check if DogService actually throws the DbUpdateException.
	public static IDogsService CreateServiceWithData_sqlserverLocaldb()
	{
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=TestDogsDb;Trusted_Connection=True;")
			.Options;

		var context = new ApplicationDbContext(options);
		context.Database.EnsureDeleted();
		context.Database.EnsureCreated();

		context.Dogs.AddRange(GetDogsList());
		context.SaveChanges();

		return new DogsService(context);
	}

	// Get list of Dogs.
	public static IEnumerable<Dog> GetDogsList() =>
		[
			new() { Name = "Neo", Color = "red&amber", TailLength = 22, Weight = 32 },
			new() { Name = "Jessy", Color = "black&white", TailLength = 7, Weight = 14 },
			new() { Name = "Buddy", Color = "golden", TailLength = 18, Weight = 28 },
			new() { Name = "Luna", Color = "white&cream", TailLength = 12, Weight = 20 },
			new() { Name = "Rocky", Color = "brown", TailLength = 15, Weight = 25 },
			new() { Name = "Bella", Color = "black&tan", TailLength = 10, Weight = 19 },
			new() { Name = "Max", Color = "grey", TailLength = 13, Weight = 23 },
			new() { Name = "Daisy", Color = "white&brown", TailLength = 9, Weight = 16 }
		];
}

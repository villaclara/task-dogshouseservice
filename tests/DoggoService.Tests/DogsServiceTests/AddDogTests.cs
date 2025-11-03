using System.Data;
using DoggoService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DoggoService.Tests.DogsServiceTests;

public class AddDogTests
{
	[Fact]
	public async Task AddAsync_ShouldAddDog_WhenNameIsUnique()
	{
		// Arrange
		var dogsInDb = TestSetup.GetDogsList().Count();
		var service = TestSetup.CreateServiceWithData_inmemorydb();
		var dog = new Dog { Name = "Rex", Color = "Brown", TailLength = 5, Weight = 10 };

		// Act
		var result = await service.AddAsync(dog);

		// Assert
		Assert.NotNull(result);
		Assert.Equal("Rex", result.Name);
	}

	[Fact]
	public async Task AddAsync_ShouldThrowDuplicateNameException_WhenNameExists()
	{
		// Arrange
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		var newDog = new Dog { Name = "max", Color = "White", TailLength = 4, Weight = 12 }; // case-insensitive

		// Act & Assert
		var ex = await Assert.ThrowsAsync<DuplicateNameException>(() => service.AddAsync(newDog));
		Assert.Contains("already in use", ex.Message);
	}

	[Fact]
	public async Task AddAsync_ShouldRethrowDbUpdateException_WhenSaveFails()
	{
		// Arrange
		var service = TestSetup.CreateServiceWithData_sqlserverLocaldb();
		var dog = new Dog
		{
			Name = "Bolt1111",
			Color = new string('x', 200),
			TailLength = 11,
			Weight = 10
		};

		// Act & Assert
		await Assert.ThrowsAsync<DbUpdateException>(() => service.AddAsync(dog));
	}
}

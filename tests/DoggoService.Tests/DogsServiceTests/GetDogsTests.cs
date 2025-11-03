namespace DoggoService.Tests.DogsServiceTests;

public class GetDogsTests
{
	[Fact]
	public async Task GetAllAsync_ShouldReturnAll_WhenNoPagingOrSorting()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList();
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(null, null, null, null);

		// Assert
		Assert.Equal(dogs.Count(), result.Count());
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnAll_WhenOneOfPagingAbsent()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList();
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(1, null, null, null);

		// Assert
		Assert.Equal(dogs.Count(), result.Count());
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnAll_WhenOneOfSortingAbsent()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList();
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(null, null, "Weight", null);

		// Assert
		Assert.Equal(dogs.Count(), result.Count());
	}

	[Fact]
	public async Task GetAllAsync_ShouldSortAscending_ByGivenProperty()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList().OrderBy(x => x.Weight);
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(null, null, "weight", false);

		// Assert
		var ordered = result.ToList();
		Assert.Equal(dogs.Select(x => x.Name), ordered.Select(d => d.Name));
	}

	[Fact]
	public async Task GetAllAsync_ShouldSortDescending_ByGivenProperty()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList().OrderByDescending(x => x.Weight);
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(null, null, "Weight", true);

		// Assert
		var ordered = result.ToList();
		Assert.Equal(dogs.Select(x => x.Name), ordered.Select(d => d.Name));
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnPagedResultsWithSortingByGivenProperty()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList().OrderByDescending(x => x.Name).ToArray();
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(pageNumber: 2, pageSize: 2, sortingAttribute: "Name", isSortingDesc: true);

		// Assert
		var list = result.ToList();
		Assert.Equal(2, list.Count);
		Assert.Equal([dogs[2].Name, dogs[3].Name], list.Select(d => d.Name));
	}

	[Fact]
	public async Task GetAllAsync_ShouldReturnPagedResults()
	{
		// Arrange
		var dogs = TestSetup.GetDogsList().ToArray();
		var service = TestSetup.CreateServiceWithData_inmemorydb();

		// Act
		var result = await service.GetAllAsync(pageNumber: 2, pageSize: 2, null, null);

		// Assert
		var list = result.ToList();
		Assert.Equal(2, list.Count);
		Assert.Equal([dogs[2].Name, dogs[3].Name], list.Select(d => d.Name));
	}
}

using DoggoService.API.Models;

namespace DoggoService.API.Services;

/// <summary>
/// Contracts for a service that manages <see cref="Dog"/> entitites.
/// </summary>
public interface IDogsService
{
	/// <summary>
	/// Retrieves a collection of <see cref="Dog"/> objects.
	/// </summary>
	/// <remarks>
	/// The collection can be sorted and paginated.
	/// </remarks>
	/// <param name="pageNumber"> The page number to retrieve (1-based index). May be null. 
	/// To take effect the value to <paramref name="pageSize"/> should be provided too. </param>
	/// <param name="pageSize"> The number of records per page. May be null. 
	/// To take effect the value to <paramref name="pageNumber"/> should be provided too. </param>
	/// <param name="sortingAttribute"> The name of the property to sort by (e.g., "Name", "Age"). May be null. 
	/// To take effect the value to <paramref name="isSortingDesc"/> should be provided too. </param>
	/// <param name="isSortingDesc"> A flag indicating whether the sorting should be in descending order. 
	/// To take effect the value to <paramref name="sortingAttribute"/> should be provided too. </param>
	/// <returns>
	/// A task representing the asynchronous operation. 
	/// The task result contains an <see cref="IEnumerable{T}"/> of <see cref="Dog"/> objects.
	/// </returns>
	Task<IEnumerable<Dog>> GetAllAsync(int? pageNumber, int? pageSize, string? sortingAttribute, bool? isSortingDesc);

	/// <summary>
	/// Adds a new <see cref="Dog"/> to the data store.
	/// </summary>
	/// <param name="dog"> The <see cref="Dog"/> object to add. </param>
	/// <returns>
	/// A task representing the asynchronous operation. 
	/// The task result contains the added <see cref="Dog"/> object.
	/// </returns>
	Task<Dog> AddAsync(Dog dog);
}

using System.Data;
using DoggoService.API.DB;
using DoggoService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DoggoService.API.Services;

/// <summary>
/// Implementation of IDogsService. See <see cref="IDogsService"/> for more details.
/// </summary>
/// <remarks>Injecting and calling EFCore db context inside methods. 
/// Not using DogRepository inside as the EFCore is the some sort of repository pattern itself.</remarks>
public class DogsService : IDogsService
{
	private readonly ApplicationDbContext _ctx;
	private readonly ILogger<DogsService>? _logger;

	public DogsService(ApplicationDbContext ctx, ILogger<DogsService>? logger = null)
	{
		_ctx = ctx;
		_logger = logger;
	}

	/// <inheritdoc/>
	public async Task<IEnumerable<Dog>> GetAllAsync(int? pageNumber, int? pageSize, string? sortingAttribute, bool? isSortingDesc)
	{
		var query = _ctx.Dogs.AsQueryable();

		// Filtering based on attribute and order provided.
		// It only will take effect if BOTH attribute name and sorting order are not nulls.
		var desc = isSortingDesc ?? false;
		query = sortingAttribute?.ToLowerInvariant() switch
		{
			"name" => desc ? query.OrderByDescending(d => d.Name)
						   : query.OrderBy(d => d.Name),

			"color" => desc ? query.OrderByDescending(d => d.Color)
							: query.OrderBy(d => d.Color),

			"taillength" or "tail_length" => desc ? query.OrderByDescending(d => d.TailLength)
										   : query.OrderBy(d => d.TailLength),

			"weight" => desc ? query.OrderByDescending(d => d.Weight)
							 : query.OrderBy(d => d.Weight),

			_ => query
		};

		// Simple pagination 
		// Using pageNumber and pageSize numbers.
		if (pageNumber.HasValue && pageSize.HasValue)
		{
			query = query
				.Skip((pageNumber.Value - 1) * pageSize.Value)
				.Take(pageSize.Value);
		}

		return await query.ToListAsync();
	}

	/// <inheritdoc/>
	public async Task<Dog> AddAsync(Dog dog)
	{
		// Check if the dog already exists with that name.
		if (await _ctx.Dogs.AnyAsync(x => x.Name.ToLower() == dog.Name.ToLower()))
		{
			throw new DuplicateNameException($"Dog name '{dog.Name}' already in use.");
		}

		try
		{
			var added = await _ctx.AddAsync(dog);
			await _ctx.SaveChangesAsync();
			_logger?.LogInformation("New Dog was added into db - {dog}", dog.Name);
			return added.Entity;
		}
		catch (DbUpdateException ex)
		{
			_logger?.LogWarning("Db Update Exception when adding dog - {ex}", ex.Message);
			throw;
		}
	}
}

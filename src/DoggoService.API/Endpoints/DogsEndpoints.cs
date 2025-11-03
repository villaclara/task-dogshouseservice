using System.Data;
using DoggoService.API.Models;
using DoggoService.API.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DoggoService.API.Endpoints;

/// <summary>
/// Represents mapping and handlers for endpoints related to dog.
/// </summary>
public static class DogsEndpoints
{
	/// <summary>
	/// Extension method that maps the dog endpoints to handler methods.
	/// </summary>
	public static RouteGroupBuilder MapDogEndpoints(this RouteGroupBuilder builder)
	{
		builder.MapGet("/dogs", GetAllDogs);
		builder.MapPost("/dog", AddDog);

		return builder;
	}

	// GET /dogs
	[ProducesResponseType(StatusCodes.Status200OK)]
	private static async Task<Ok<IEnumerable<DogDto>>> GetAllDogs(
		[FromQuery] int? pageNumber,
		[FromQuery] int? pageSize,
		[FromQuery] string? attribute,
		[FromQuery] string? order,
		[FromServices] IDogsService service)
	{
		bool? isSortingDesc = order?.Equals("desc", StringComparison.CurrentCultureIgnoreCase);
		var dogs = await service.GetAllAsync(pageNumber, pageSize, attribute, isSortingDesc);

		var dtos = dogs.Select(x => new DogDto(x));
		return TypedResults.Ok(dtos);
	}

	// POST /dog
	[ProducesResponseType(StatusCodes.Status201Created)]
	[ProducesResponseType(StatusCodes.Status400BadRequest)]
	private static async Task<IResult> AddDog(
		[FromBody] DogDto dogDto,
		[FromServices] IDogsService service,
		[FromServices] IValidator<DogDto> validator)
	{
		var validationResult = await validator.ValidateAsync(dogDto);
		if (!validationResult.IsValid)
		{
			return TypedResults.BadRequest(new
			{
				message = "Body validation failed.",
				errors = validationResult.Errors.Select(x => x.ErrorMessage),
			});
		}

		var dog = new Dog
		{
			Name = dogDto.Name,
			Color = dogDto.Color,
			TailLength = dogDto.TailLength,
			Weight = dogDto.Weight,
		};

		try
		{
			var created = await service.AddAsync(dog);
			return TypedResults.Created();
		}
		catch (DuplicateNameException ex)
		{
			return TypedResults.BadRequest(new
			{
				message = "Duplicate Name Exception",
				error = ex.Message,
			});
		}
		/* Other Exceptions like DbUpdateException that can be thrown by Service
		 * are handled by Exception Middleware and returns Internal server error.
		 */
	}
}

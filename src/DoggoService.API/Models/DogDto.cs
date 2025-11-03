using System.Text.Json.Serialization;

namespace DoggoService.API.Models;

/// <summary>
/// Represents a dog Data Transfer Object model for API I/O.
/// </summary>
public class DogDto
{
	/// <summary>
	/// Initializes new instance of class with empty values.
	/// </summary>
	public DogDto() { }

	/// <summary>
	/// Initializes new instance of class with mapping properties from <see cref="Dog"/> object.
	/// </summary>
	/// <param name="dog"></param>
	public DogDto(Dog dog) =>
		(Name, Color, TailLength, Weight) = (dog.Name, dog.Color, dog.TailLength, dog.Weight);

	/// <summary>
	/// Gets or sets dog's name.
	/// </summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = null!;

	/// <summary>
	/// Gets or sets dog's color.
	/// </summary>
	[JsonPropertyName("color")]
	public string Color { get; set; } = null!;

	/// <summary>
	/// Gets or sets dog's tail length.
	/// </summary>
	/// <remarks>Must be >= 1.</remarks>
	[JsonPropertyName("tail_length")]
	public int TailLength { get; set; }

	/// <summary>
	/// Gets or sets dog's weight.
	/// </summary>
	/// <remarks>Must be >= 1.</remarks>
	[JsonPropertyName("weight")]
	public int Weight { get; set; }
}

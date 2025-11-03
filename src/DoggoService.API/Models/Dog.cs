namespace DoggoService.API.Models;

/// <summary>
/// Model for database Entity.
/// </summary>
public class Dog
{
	public string Name { get; set; } = null!;

	public string Color { get; set; } = null!;

	public int TailLength { get; set; }

	public int Weight { get; set; }
}

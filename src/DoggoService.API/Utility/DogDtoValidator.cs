using DoggoService.API.Models;
using FluentValidation;

namespace DoggoService.API.Utility;

public class DogDtoValidator : AbstractValidator<DogDto>
{
	public DogDtoValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty()
			.Must(name => !int.TryParse(name, out _))
			.WithMessage("Name must be a non-numeric string.");

		RuleFor(x => x.Color)
			.NotEmpty()
			.Must(color => !int.TryParse(color, out _))
			.WithMessage("Color must be a non-numeric string.");

		RuleFor(x => x.TailLength).GreaterThanOrEqualTo(1);
		RuleFor(x => x.Weight).GreaterThan(1);
	}
}

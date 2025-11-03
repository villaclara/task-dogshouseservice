using DoggoService.API.Models;
using DoggoService.API.Utility;
using FluentValidation.TestHelper;

namespace DoggoService.Tests.ValidatorTests;

public class DogDtoValidatoTests
{
	private readonly DogDtoValidator _validator = new DogDtoValidator();

	[Fact]
	public void Should_Have_Error_When_Name_Is_Empty()
	{
		var dto = new DogDto { Name = "", Color = "Brown", TailLength = 5, Weight = 10 };
		var result = _validator.TestValidate(dto);
		result.ShouldHaveValidationErrorFor(x => x.Name);
	}

	[Fact]
	public void Should_Have_Error_When_Name_Is_Numeric()
	{
		var dto = new DogDto { Name = "123", Color = "Brown", TailLength = 5, Weight = 10 };
		var result = _validator.TestValidate(dto);
		result.ShouldHaveValidationErrorFor(x => x.Name)
			  .WithErrorMessage("Name must be a non-numeric string.");
	}

	[Fact]
	public void Should_Have_Error_When_Color_Is_Numeric()
	{
		var dto = new DogDto { Name = "Rex", Color = "123", TailLength = 5, Weight = 10 };
		var result = _validator.TestValidate(dto);
		result.ShouldHaveValidationErrorFor(x => x.Color)
			  .WithErrorMessage("Color must be a non-numeric string.");
	}

	[Fact]
	public void Should_Pass_When_DogDto_Is_Valid()
	{
		var dto = new DogDto { Name = "Rex", Color = "Brown", TailLength = 5, Weight = 10 };
		var result = _validator.TestValidate(dto);
		result.ShouldNotHaveAnyValidationErrors();
	}
}

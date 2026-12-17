using System.Collections.Generic;

namespace BlackDeck;

public class LocalizationValidationResult
{
	public bool IsValid { get; }

	public List<string>? Errors { get; }

	public LocalizationValidationResult(bool isValid, List<string>? errors)
	{
	}
}

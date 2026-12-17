namespace AppleAuth.Extensions;

[Extension]
public static class PersonNameExtensions
{

	[Extension]
	[NullableContext(1)]
	public static string ToLocalizedString(IPersonName personName, PersonNameFormatterStyle style = 0, bool usePhoneticRepresentation = false) { }

}


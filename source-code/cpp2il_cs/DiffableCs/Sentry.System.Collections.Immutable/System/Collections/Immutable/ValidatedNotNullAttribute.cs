namespace System.Collections.Immutable;

[AttributeUsage(AttributeTargets::Parameter (2048), AllowMultiple = False, Inherited = False)]
internal sealed class ValidatedNotNullAttribute : Attribute
{

	public ValidatedNotNullAttribute() { }

}


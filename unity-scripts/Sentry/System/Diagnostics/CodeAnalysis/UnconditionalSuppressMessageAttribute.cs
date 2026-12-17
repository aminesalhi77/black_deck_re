namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
internal sealed class UnconditionalSuppressMessageAttribute : Attribute
{
	private readonly string Category;

	private readonly string CheckId;

	public string? Justification { set; }

	public UnconditionalSuppressMessageAttribute(string category, string checkId)
	{
	}
}

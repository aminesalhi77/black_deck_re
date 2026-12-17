namespace System.Runtime.Serialization;

[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public sealed class EnumMemberAttribute : Attribute
{
	private string value;

	private bool isValueSetExplicitly;

	public string Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}

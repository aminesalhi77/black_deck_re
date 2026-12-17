namespace System.Runtime.Serialization;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
public sealed class DataMemberAttribute : Attribute
{
	private string name;

	private bool isNameSetExplicitly;

	private int order;

	private bool isRequired;

	private bool emitDefaultValue;

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Order => 0;

	public bool IsRequired => false;

	public bool EmitDefaultValue => false;
}

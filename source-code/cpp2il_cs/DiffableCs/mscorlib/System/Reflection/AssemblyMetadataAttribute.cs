namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = True, Inherited = False)]
public sealed class AssemblyMetadataAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Value>k__BackingField; //Field offset: 0x18

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AssemblyMetadataAttribute(string key, string value) { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public string get_Value() { }

}


namespace System.Reflection;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
public sealed class AssemblyInformationalVersionAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <InformationalVersion>k__BackingField; //Field offset: 0x10

	public string InformationalVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AssemblyInformationalVersionAttribute(string informationalVersion) { }

	[CompilerGenerated]
	public string get_InformationalVersion() { }

}


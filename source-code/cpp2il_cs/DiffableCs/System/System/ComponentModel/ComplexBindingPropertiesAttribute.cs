namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
public sealed class ComplexBindingPropertiesAttribute : Attribute
{
	public static readonly ComplexBindingPropertiesAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <DataSource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DataMember>k__BackingField; //Field offset: 0x18

	public string DataMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string DataSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static ComplexBindingPropertiesAttribute() { }

	public ComplexBindingPropertiesAttribute() { }

	public ComplexBindingPropertiesAttribute(string dataSource) { }

	public ComplexBindingPropertiesAttribute(string dataSource, string dataMember) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_DataMember() { }

	[CompilerGenerated]
	public string get_DataSource() { }

	public virtual int GetHashCode() { }

}


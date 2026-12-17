namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
public sealed class LookupBindingPropertiesAttribute : Attribute
{
	public static readonly LookupBindingPropertiesAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <DataSource>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <DisplayMember>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <ValueMember>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <LookupMember>k__BackingField; //Field offset: 0x28

	public string DataSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string DisplayMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string LookupMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ValueMember
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static LookupBindingPropertiesAttribute() { }

	public LookupBindingPropertiesAttribute() { }

	public LookupBindingPropertiesAttribute(string dataSource, string displayMember, string valueMember, string lookupMember) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_DataSource() { }

	[CompilerGenerated]
	public string get_DisplayMember() { }

	[CompilerGenerated]
	public string get_LookupMember() { }

	[CompilerGenerated]
	public string get_ValueMember() { }

	public virtual int GetHashCode() { }

}


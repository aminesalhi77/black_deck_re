namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Method (64))]
public sealed class DataObjectMethodAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <IsDefault>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DataObjectMethodType <MethodType>k__BackingField; //Field offset: 0x14

	public bool IsDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataObjectMethodType MethodType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataObjectMethodAttribute(DataObjectMethodType methodType) { }

	public DataObjectMethodAttribute(DataObjectMethodType methodType, bool isDefault) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_IsDefault() { }

	[CompilerGenerated]
	public DataObjectMethodType get_MethodType() { }

	public virtual int GetHashCode() { }

	public virtual bool Match(object obj) { }

}


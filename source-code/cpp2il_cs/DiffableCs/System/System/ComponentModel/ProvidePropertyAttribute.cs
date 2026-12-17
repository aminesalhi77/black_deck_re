namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True)]
public sealed class ProvidePropertyAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <PropertyName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ReceiverTypeName>k__BackingField; //Field offset: 0x18

	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ReceiverTypeName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual object TypeId
	{
		 get { } //Length: 56
	}

	public ProvidePropertyAttribute(string propertyName, Type receiverType) { }

	public ProvidePropertyAttribute(string propertyName, string receiverTypeName) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	[CompilerGenerated]
	public string get_ReceiverTypeName() { }

	public virtual object get_TypeId() { }

	public virtual int GetHashCode() { }

}


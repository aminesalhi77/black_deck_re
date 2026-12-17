namespace System.ComponentModel;

[AttributeUsage(896)]
public sealed class InheritanceAttribute : Attribute
{
	public static readonly InheritanceAttribute Inherited; //Field offset: 0x0
	public static readonly InheritanceAttribute InheritedReadOnly; //Field offset: 0x8
	public static readonly InheritanceAttribute NotInherited; //Field offset: 0x10
	public static readonly InheritanceAttribute Default; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InheritanceLevel <InheritanceLevel>k__BackingField; //Field offset: 0x10

	public InheritanceLevel InheritanceLevel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static InheritanceAttribute() { }

	public InheritanceAttribute() { }

	public InheritanceAttribute(InheritanceLevel inheritanceLevel) { }

	public virtual bool Equals(object value) { }

	[CompilerGenerated]
	public InheritanceLevel get_InheritanceLevel() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

	public virtual string ToString() { }

}


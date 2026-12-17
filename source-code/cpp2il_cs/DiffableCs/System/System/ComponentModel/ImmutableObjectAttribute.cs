namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class ImmutableObjectAttribute : Attribute
{
	public static readonly ImmutableObjectAttribute Yes; //Field offset: 0x0
	public static readonly ImmutableObjectAttribute No; //Field offset: 0x8
	public static readonly ImmutableObjectAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <Immutable>k__BackingField; //Field offset: 0x10

	public bool Immutable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static ImmutableObjectAttribute() { }

	public ImmutableObjectAttribute(bool immutable) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_Immutable() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class MergablePropertyAttribute : Attribute
{
	public static readonly MergablePropertyAttribute Yes; //Field offset: 0x0
	public static readonly MergablePropertyAttribute No; //Field offset: 0x8
	public static readonly MergablePropertyAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <AllowMerge>k__BackingField; //Field offset: 0x10

	public bool AllowMerge
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static MergablePropertyAttribute() { }

	public MergablePropertyAttribute(bool allowMerge) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_AllowMerge() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


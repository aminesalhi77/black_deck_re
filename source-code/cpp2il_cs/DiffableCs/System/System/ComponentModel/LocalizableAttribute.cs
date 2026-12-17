namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class LocalizableAttribute : Attribute
{
	public static readonly LocalizableAttribute Yes; //Field offset: 0x0
	public static readonly LocalizableAttribute No; //Field offset: 0x8
	public static readonly LocalizableAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsLocalizable>k__BackingField; //Field offset: 0x10

	public bool IsLocalizable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static LocalizableAttribute() { }

	public LocalizableAttribute(bool isLocalizable) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_IsLocalizable() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


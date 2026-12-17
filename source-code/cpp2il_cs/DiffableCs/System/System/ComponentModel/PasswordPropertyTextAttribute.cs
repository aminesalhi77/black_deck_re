namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class PasswordPropertyTextAttribute : Attribute
{
	public static readonly PasswordPropertyTextAttribute Yes; //Field offset: 0x0
	public static readonly PasswordPropertyTextAttribute No; //Field offset: 0x8
	public static readonly PasswordPropertyTextAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <Password>k__BackingField; //Field offset: 0x10

	public bool Password
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static PasswordPropertyTextAttribute() { }

	public PasswordPropertyTextAttribute() { }

	public PasswordPropertyTextAttribute(bool password) { }

	public virtual bool Equals(object o) { }

	[CompilerGenerated]
	public bool get_Password() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


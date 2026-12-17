namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class BindableAttribute : Attribute
{
	public static readonly BindableAttribute Yes; //Field offset: 0x0
	public static readonly BindableAttribute No; //Field offset: 0x8
	public static readonly BindableAttribute Default; //Field offset: 0x10
	private bool _isDefault; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <Bindable>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private readonly BindingDirection <Direction>k__BackingField; //Field offset: 0x14

	public bool Bindable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BindingDirection Direction
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static BindableAttribute() { }

	public BindableAttribute(bool bindable) { }

	public BindableAttribute(bool bindable, BindingDirection direction) { }

	public BindableAttribute(BindableSupport flags) { }

	public BindableAttribute(BindableSupport flags, BindingDirection direction) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_Bindable() { }

	[CompilerGenerated]
	public BindingDirection get_Direction() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


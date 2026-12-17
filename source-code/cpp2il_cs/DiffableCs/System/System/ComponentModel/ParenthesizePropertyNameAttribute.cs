namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class ParenthesizePropertyNameAttribute : Attribute
{
	public static readonly ParenthesizePropertyNameAttribute Default; //Field offset: 0x0
	private bool needParenthesis; //Field offset: 0x10

	public bool NeedParenthesis
	{
		 get { } //Length: 8
	}

	private static ParenthesizePropertyNameAttribute() { }

	public ParenthesizePropertyNameAttribute() { }

	public ParenthesizePropertyNameAttribute(bool needParenthesis) { }

	public virtual bool Equals(object o) { }

	public bool get_NeedParenthesis() { }

	public virtual int GetHashCode() { }

	public virtual bool IsDefaultAttribute() { }

}


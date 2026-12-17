namespace System.ComponentModel;

[AttributeUsage(6140)]
public sealed class EditorBrowsableAttribute : Attribute
{
	private EditorBrowsableState browsableState; //Field offset: 0x10

	public EditorBrowsableState State
	{
		 get { } //Length: 8
	}

	public EditorBrowsableAttribute(EditorBrowsableState state) { }

	public EditorBrowsableAttribute() { }

	public virtual bool Equals(object obj) { }

	public EditorBrowsableState get_State() { }

	public virtual int GetHashCode() { }

}


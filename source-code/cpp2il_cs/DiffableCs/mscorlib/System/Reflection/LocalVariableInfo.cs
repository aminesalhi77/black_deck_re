namespace System.Reflection;

[ComVisible(True)]
public class LocalVariableInfo
{
	internal Type type; //Field offset: 0x10
	internal bool is_pinned; //Field offset: 0x18
	internal ushort position; //Field offset: 0x1A

	public override Type LocalType
	{
		 get { } //Length: 8
	}

	protected LocalVariableInfo() { }

	public override Type get_LocalType() { }

	public virtual string ToString() { }

}


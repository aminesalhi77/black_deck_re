namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Parameter (2048))]
public sealed class DefaultParameterValueAttribute : Attribute
{
	private object value; //Field offset: 0x10

	public object Value
	{
		 get { } //Length: 8
	}

	public DefaultParameterValueAttribute(object value) { }

	public object get_Value() { }

}


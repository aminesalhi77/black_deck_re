namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public class DefaultValueAttribute : Attribute
{
	private static object s_convertFromInvariantString; //Field offset: 0x0
	private object _value; //Field offset: 0x10

	public override object Value
	{
		 get { } //Length: 8
	}

	public DefaultValueAttribute(Type type, string value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(ulong value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(uint value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(ushort value) { }

	[CLSCompliant(False)]
	public DefaultValueAttribute(sbyte value) { }

	public DefaultValueAttribute(object value) { }

	public DefaultValueAttribute(bool value) { }

	public DefaultValueAttribute(string value) { }

	public DefaultValueAttribute(float value) { }

	public DefaultValueAttribute(long value) { }

	public DefaultValueAttribute(int value) { }

	public DefaultValueAttribute(short value) { }

	public DefaultValueAttribute(byte value) { }

	public DefaultValueAttribute(char value) { }

	public DefaultValueAttribute(double value) { }

	[CompilerGenerated]
	internal static bool <.ctor>g__TryConvertFromInvariantString|2_0(Type typeToConvert, string stringValue, out object conversionResult) { }

	public virtual bool Equals(object obj) { }

	public override object get_Value() { }

	public virtual int GetHashCode() { }

	protected void SetValue(object value) { }

}


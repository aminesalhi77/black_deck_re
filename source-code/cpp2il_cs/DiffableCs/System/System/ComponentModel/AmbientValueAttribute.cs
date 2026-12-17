namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
public sealed class AmbientValueAttribute : Attribute
{
	[CompilerGenerated]
	private readonly object <Value>k__BackingField; //Field offset: 0x10

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AmbientValueAttribute(Type type, string value) { }

	public AmbientValueAttribute(char value) { }

	public AmbientValueAttribute(byte value) { }

	public AmbientValueAttribute(short value) { }

	public AmbientValueAttribute(int value) { }

	public AmbientValueAttribute(long value) { }

	public AmbientValueAttribute(float value) { }

	public AmbientValueAttribute(double value) { }

	public AmbientValueAttribute(bool value) { }

	public AmbientValueAttribute(string value) { }

	public AmbientValueAttribute(object value) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public object get_Value() { }

	public virtual int GetHashCode() { }

}


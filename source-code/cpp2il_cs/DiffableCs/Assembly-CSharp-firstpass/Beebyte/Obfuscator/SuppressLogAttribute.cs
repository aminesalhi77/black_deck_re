namespace Beebyte.Obfuscator;

[AttributeUsage(AttributeTargets::Method (64))]
public class SuppressLogAttribute : Attribute
{
	private readonly MessageCode _messageCode; //Field offset: 0x10

	private SuppressLogAttribute() { }

	public SuppressLogAttribute(MessageCode messageCode) { }

}


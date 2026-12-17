namespace SRDebugger;

[AttributeUsage(AttributeTargets::Property (128))]
public class NumberRangeAttribute : Attribute
{
	public readonly double Max; //Field offset: 0x10
	public readonly double Min; //Field offset: 0x18

	public NumberRangeAttribute(double min, double max) { }

}


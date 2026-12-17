namespace SRDebugger;

[AttributeUsage(AttributeTargets::Property (128))]
public class IncrementAttribute : Attribute
{
	public readonly double Increment; //Field offset: 0x10

	public IncrementAttribute(double increment) { }

}


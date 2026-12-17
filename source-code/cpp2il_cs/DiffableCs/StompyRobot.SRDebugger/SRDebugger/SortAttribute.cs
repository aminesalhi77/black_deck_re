namespace SRDebugger;

[AttributeUsage(192)]
public class SortAttribute : Attribute
{
	public readonly int SortPriority; //Field offset: 0x10

	public SortAttribute(int priority) { }

}


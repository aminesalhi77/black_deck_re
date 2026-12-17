namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public abstract class ConstraintData
{
	internal readonly string name; //Field offset: 0x10
	internal int order; //Field offset: 0x18
	internal bool skinRequired; //Field offset: 0x1C

	public ConstraintData(string name) { }

	public virtual string ToString() { }

}


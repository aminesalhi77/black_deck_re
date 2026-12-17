namespace System.Reflection.Internal;

[IsReadOnly]
[Nullable(0)]
[NullableContext(2)]
internal struct StreamConstraints
{
	public readonly object GuardOpt; //Field offset: 0x0
	public readonly long ImageStart; //Field offset: 0x8
	public readonly int ImageSize; //Field offset: 0x10

	public StreamConstraints(object guardOpt, long startPosition, int imageSize) { }

}


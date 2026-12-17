namespace System.Collections.Immutable;

[DebuggerDisplay("{Value,nq}")]
[Nullable(0)]
[NullableContext(1)]
internal struct RefAsValueType
{
	internal T Value; //Field offset: 0x0

	internal RefAsValueType`1(T value) { }

}


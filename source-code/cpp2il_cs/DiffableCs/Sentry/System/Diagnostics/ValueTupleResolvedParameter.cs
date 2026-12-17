namespace System.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
internal class ValueTupleResolvedParameter : ResolvedParameter
{
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private readonly IList<String> <TupleNames>k__BackingField; //Field offset: 0x30

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public IList<String> TupleNames
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ValueTupleResolvedParameter(Type resolvedType, IList<String> tupleNames) { }

	protected virtual void AppendTypeName(StringBuilder sb) { }

	private void AppendValueTupleParameterName(StringBuilder sb, Type parameterType) { }

	[CompilerGenerated]
	public IList<String> get_TupleNames() { }

}


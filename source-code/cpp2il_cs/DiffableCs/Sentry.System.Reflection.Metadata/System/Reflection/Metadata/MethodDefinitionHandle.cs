namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDefinitionHandle : IEquatable<MethodDefinitionHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	private MethodDefinitionHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodDefinitionHandle other) { }

	internal static MethodDefinitionHandle FromRowId(int rowId) { }

	public virtual int GetHashCode() { }

	public static MethodDefinitionHandle op_Explicit(Handle handle) { }

	public MethodDebugInformationHandle ToDebugInformationHandle() { }

}


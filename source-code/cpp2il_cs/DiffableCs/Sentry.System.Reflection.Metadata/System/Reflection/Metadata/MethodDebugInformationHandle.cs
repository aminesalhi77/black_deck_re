namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct MethodDebugInformationHandle : IEquatable<MethodDebugInformationHandle>
{
	private readonly int _rowId; //Field offset: 0x0

	public bool IsNil
	{
		 get { } //Length: 16
	}

	internal int RowId
	{
		internal get { } //Length: 8
	}

	private MethodDebugInformationHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(MethodDebugInformationHandle other) { }

	internal static MethodDebugInformationHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

}


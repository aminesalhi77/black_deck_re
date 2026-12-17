namespace System.Reflection.Metadata;

[IsReadOnly]
internal struct DocumentHandle : IEquatable<DocumentHandle>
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

	private DocumentHandle(int rowId) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(DocumentHandle other) { }

	internal static DocumentHandle FromRowId(int rowId) { }

	public bool get_IsNil() { }

	internal int get_RowId() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(DocumentHandle left, DocumentHandle right) { }

}


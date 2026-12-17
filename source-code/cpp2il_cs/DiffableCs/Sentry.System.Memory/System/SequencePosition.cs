namespace System;

[IsReadOnly]
internal struct SequencePosition : IEquatable<SequencePosition>
{
	private readonly object _object; //Field offset: 0x0
	private readonly int _integer; //Field offset: 0x8

	public SequencePosition(object object, int integer) { }

	public override bool Equals(SequencePosition other) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual bool Equals(object obj) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int GetHashCode() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public int GetInteger() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public object GetObject() { }

}


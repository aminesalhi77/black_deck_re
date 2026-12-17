namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class DataObjectFieldAttribute : Attribute
{
	[CompilerGenerated]
	private readonly bool <IsIdentity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsNullable>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private readonly int <Length>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <PrimaryKey>k__BackingField; //Field offset: 0x18

	public bool IsIdentity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsNullable
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Length
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool PrimaryKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataObjectFieldAttribute(bool primaryKey) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable) { }

	public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable, int length) { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public bool get_IsIdentity() { }

	[CompilerGenerated]
	public bool get_IsNullable() { }

	[CompilerGenerated]
	public int get_Length() { }

	[CompilerGenerated]
	public bool get_PrimaryKey() { }

	public virtual int GetHashCode() { }

}


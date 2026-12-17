namespace System.Diagnostics;

[IsReadOnly]
public struct ActivityLink : IEquatable<ActivityLink>
{
	[CompilerGenerated]
	private readonly ActivityContext <Context>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IEnumerable<KeyValuePair`2<String, Object>> <Tags>k__BackingField; //Field offset: 0x28

	public ActivityContext Context
	{
		[CompilerGenerated]
		 get { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 0, 1, 2})]
	public IEnumerable<KeyValuePair`2<String, Object>> Tags
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(ActivityLink value) { }

	[CompilerGenerated]
	public ActivityContext get_Context() { }

	[CompilerGenerated]
	public IEnumerable<KeyValuePair`2<String, Object>> get_Tags() { }

	public virtual int GetHashCode() { }

	public static bool op_Equality(ActivityLink left, ActivityLink right) { }

}


namespace System.Diagnostics;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct ActivityEvent
{
	private static readonly ActivityTagsCollection s_emptyTags; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly DateTimeOffset <Timestamp>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly IEnumerable<KeyValuePair`2<String, Object>> <Tags>k__BackingField; //Field offset: 0x18

	private static ActivityEvent() { }

}


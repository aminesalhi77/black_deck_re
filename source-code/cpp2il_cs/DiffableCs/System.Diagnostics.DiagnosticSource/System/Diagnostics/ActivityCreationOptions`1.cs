namespace System.Diagnostics;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct ActivityCreationOptions
{
	private readonly ActivityTagsCollection _samplerTags; //Field offset: 0x0
	private readonly ActivityContext _context; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ActivitySource <Source>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ActivityKind <Kind>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly T <Parent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IEnumerable<KeyValuePair`2<String, Object>> <Tags>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IEnumerable<ActivityLink> <Links>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ActivityIdFormat <IdFormat>k__BackingField; //Field offset: 0x0

	internal ActivityIdFormat IdFormat
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal ActivityCreationOptions`1(ActivitySource source, string name, T parent, ActivityKind kind, IEnumerable<KeyValuePair`2<String, Object>> tags, IEnumerable<ActivityLink> links, ActivityIdFormat idFormat) { }

	[CompilerGenerated]
	internal ActivityIdFormat get_IdFormat() { }

	internal ActivityContext GetContext() { }

	internal ActivityTagsCollection GetSamplingTags() { }

}


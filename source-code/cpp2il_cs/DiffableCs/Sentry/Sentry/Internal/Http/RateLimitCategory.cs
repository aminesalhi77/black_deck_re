namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class RateLimitCategory : IEquatable<RateLimitCategory>
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	public bool IsMatchAll
	{
		 get { } //Length: 12
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RateLimitCategory(string name) { }

	[NullableContext(2)]
	public override bool Equals(RateLimitCategory other) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public bool get_IsMatchAll() { }

	[CompilerGenerated]
	public string get_Name() { }

	public virtual int GetHashCode() { }

	public bool Matches(EnvelopeItem item) { }

}


namespace Sentry.Internal.Http;

[Nullable(0)]
[NullableContext(1)]
internal class RateLimit
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, RateLimitCategory> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RateLimitCategory <Parse>b__12_0(string c) { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<String, RateLimit> <0>__Parse; //Field offset: 0x0

	}

	[CompilerGenerated]
	private readonly IReadOnlyList<RateLimitCategory> <Categories>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private readonly IReadOnlyList<String> <Namespaces>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TimeSpan <RetryAfter>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<RateLimitCategory> Categories
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal bool IsDefaultNamespace
	{
		internal get { } //Length: 348
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyList<String> Namespaces
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TimeSpan RetryAfter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RateLimit(TimeSpan retryAfter, IReadOnlyList<RateLimitCategory> categories, IReadOnlyList<String> namespaces = null) { }

	[CompilerGenerated]
	public IReadOnlyList<RateLimitCategory> get_Categories() { }

	internal bool get_IsDefaultNamespace() { }

	[CompilerGenerated]
	public IReadOnlyList<String> get_Namespaces() { }

	[CompilerGenerated]
	public TimeSpan get_RetryAfter() { }

	public static RateLimit Parse(string rateLimitEncoded) { }

	public static IEnumerable<RateLimit> ParseMany(string rateLimitsEncoded) { }

}


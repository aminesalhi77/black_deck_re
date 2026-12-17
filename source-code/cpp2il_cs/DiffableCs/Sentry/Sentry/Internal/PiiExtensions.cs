namespace Sentry.Internal;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class PiiExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static MatchEvaluator <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <RedactUrl>b__3_0(Match match) { }

	}

	private static readonly Regex AuthRegex; //Field offset: 0x0
	private static readonly Regex UserInfoMatcher; //Field offset: 0x8

	private static PiiExtensions() { }

	private static string RedactAuth(string data) { }

	[Extension]
	public static string RedactUrl(string data) { }

}


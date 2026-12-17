namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal class SubstringOrPatternMatcher : IStringOrRegexMatcher
{
	[CompilerGenerated]
	private static readonly SubstringOrPatternMatcher <Default>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private StringComparison <comparison>P; //Field offset: 0x10

	internal static SubstringOrPatternMatcher Default
	{
		[CompilerGenerated]
		internal get { } //Length: 88
	}

	private static SubstringOrPatternMatcher() { }

	public SubstringOrPatternMatcher(StringComparison comparison = 5) { }

	[CompilerGenerated]
	internal static SubstringOrPatternMatcher get_Default() { }

	public override bool IsMatch(StringOrRegex stringOrRegex, string value) { }

}


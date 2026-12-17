namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class SmartFormatChecker
{
	[Nullable(0)]
	internal class Error
	{
		[NullableContext(0)]
		internal enum ErrorType
		{
			SelectorMismatch = 0,
			NamedSelectorMismatch = 1,
			SelectorTypeMismatch = 2,
			SpriteMismatch = 3,
			LinkMismatch = 4,
			Exception = 5,
			NoTranslation = 6,
			UnknownLiteral = 7,
		}

		public ErrorType Type; //Field offset: 0x10
		public string Language; //Field offset: 0x18
		public string Key; //Field offset: 0x20
		public string EngRaw; //Field offset: 0x28
		public string TranslationRaw; //Field offset: 0x30
		public string Description; //Field offset: 0x38

		public Error() { }

		public virtual string ToString() { }

	}

	[Nullable(0)]
	internal class ParsedTranslation
	{
		public string Lang; //Field offset: 0x10
		public string Key; //Field offset: 0x18
		public string Raw; //Field offset: 0x20
		public SortedSet<String> TopSelectors; //Field offset: 0x28
		public SortedSet<String> AllNamedSelectors; //Field offset: 0x30
		public SortedSet<String> AllSelectorsWithTypes; //Field offset: 0x38
		public SortedSet<String> AllSprites; //Field offset: 0x40
		public SortedSet<String> AllLinks; //Field offset: 0x48

		public ParsedTranslation() { }

	}

	[CompilerGenerated]
	private readonly List<Error> <Errors>k__BackingField; //Field offset: 0x10

	public List<Error> Errors
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SmartFormatChecker() { }

	private void AddError(Error error) { }

	public void Analyze(Dictionary<String, Dictionary`2<String, ILocalizationLanguageData>> translations) { }

	private void CompareToEnglish(ParsedTranslation english, ParsedTranslation otherLang) { }

	private void FindTags(string translation, string tag, SortedSet<String> foundTags) { }

	[CompilerGenerated]
	public List<Error> get_Errors() { }

	public ParsedTranslation Parse(string lang, string key, string translation) { }

	private void ParseSmart(Format format, ParsedTranslation result) { }

	public void PrintErrors() { }

	private string SetCompare(SortedSet<String> en, SortedSet<String> notEn) { }

	private void ValidateTagClosed(string tagName, string translation) { }

}


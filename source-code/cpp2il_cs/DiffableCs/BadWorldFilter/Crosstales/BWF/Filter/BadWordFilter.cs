namespace Crosstales.BWF.Filter;

[Nullable(0)]
[NullableContext(1)]
public class BadWordFilter : BaseFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<BadWordProvider, Boolean> <>9__20_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<BadWordProvider, Boolean> <>9__20_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<BadWordProvider, Boolean> <>9__20_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<BadWordProvider, IEnumerable`1<Source>> <>9__20_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<BadWordProvider, Source, <>f__AnonymousType0`2<BadWordProvider, Source>> <>9__20_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<<>f__AnonymousType0`2<BadWordProvider, Source>, Boolean> <>9__20_5; //Field offset: 0x30
		[Nullable(0)]
		public static Func<<>f__AnonymousType0`2<BadWordProvider, Source>, Source> <>9__20_7; //Field offset: 0x38
		[Nullable(0)]
		public static Func<BadWordProvider, Boolean> <>9__20_8; //Field offset: 0x40
		[Nullable(0)]
		public static Func<BadWordProvider, IEnumerable`1<Source>> <>9__20_9; //Field offset: 0x48
		[Nullable(0)]
		public static Func<BadWordProvider, Source, <>f__AnonymousType1`2<BadWordProvider, Source>> <>9__20_10; //Field offset: 0x50
		[Nullable(0)]
		public static Func<<>f__AnonymousType1`2<BadWordProvider, Source>, Boolean> <>9__20_11; //Field offset: 0x58
		[Nullable(0)]
		public static Func<<>f__AnonymousType1`2<BadWordProvider, Source>, Source> <>9__20_13; //Field offset: 0x60
		[Nullable(0)]
		public static Func<List`1<String>, IEnumerable`1<String>> <>9__23_1; //Field offset: 0x68
		[Nullable(0)]
		public static Func<List`1<String>, String, <>f__AnonymousType2`2<List`1<String>, String>> <>9__23_2; //Field offset: 0x70
		[Nullable(0)]
		public static Func<<>f__AnonymousType2`2<List`1<String>, String>, String> <>9__23_4; //Field offset: 0x78
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__23_5; //Field offset: 0x80
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__23_6; //Field offset: 0x88
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__23_8; //Field offset: 0x90
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__23_9; //Field offset: 0x98
		[Nullable(0)]
		public static Func<List`1<String>, IEnumerable`1<String>> <>9__23_10; //Field offset: 0xA0
		[Nullable(0)]
		public static Func<List`1<String>, String, <>f__AnonymousType2`2<List`1<String>, String>> <>9__23_11; //Field offset: 0xA8
		[Nullable(0)]
		public static Func<<>f__AnonymousType2`2<List`1<String>, String>, String> <>9__23_14; //Field offset: 0xB0
		[Nullable(0)]
		public static Func<MatchCollection, IEnumerable`1<Match>> <>9__23_16; //Field offset: 0xB8
		[Nullable(0)]
		public static Func<MatchCollection, Match, <>f__AnonymousType3`2<MatchCollection, Match>> <>9__23_17; //Field offset: 0xC0
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, IEnumerable`1<Capture>> <>9__23_18; //Field offset: 0xC8
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, Capture, <>f__AnonymousType4`2<<>f__AnonymousType3`2<MatchCollection, Match>, Capture>> <>9__23_19; //Field offset: 0xD0
		[Nullable(0)]
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<MatchCollection, Match>, Capture>, Capture> <>9__23_21; //Field offset: 0xD8
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__23_24; //Field offset: 0xE0
		[Nullable(0)]
		public static Func<Match, Capture, <>f__AnonymousType5`2<Match, Capture>> <>9__23_25; //Field offset: 0xE8
		[Nullable(0)]
		public static Func<<>f__AnonymousType5`2<Match, Capture>, Capture> <>9__23_27; //Field offset: 0xF0
		[Nullable(0)]
		public static Func<String, String> <>9__23_0; //Field offset: 0xF8
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__24_0; //Field offset: 0x100
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__24_1; //Field offset: 0x108
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__24_2; //Field offset: 0x110
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__24_3; //Field offset: 0x118
		[Nullable(0)]
		public static Func<MatchCollection, IEnumerable`1<Match>> <>9__24_5; //Field offset: 0x120
		[Nullable(0)]
		public static Func<MatchCollection, Match, <>f__AnonymousType3`2<MatchCollection, Match>> <>9__24_6; //Field offset: 0x128
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, IEnumerable`1<Capture>> <>9__24_7; //Field offset: 0x130
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, Capture, Capture> <>9__24_8; //Field offset: 0x138
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__24_9; //Field offset: 0x140
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__24_10; //Field offset: 0x148
		[Nullable(0)]
		public static Predicate<Char> <>9__27_0; //Field offset: 0x150

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_0(BadWordProvider bp) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_1(BadWordProvider bp) { }

		[NullableContext(0)]
		internal <>f__AnonymousType1<BadWordProvider, Source> <get_isReady>b__20_10(BadWordProvider bpRTL, Source src) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_11(<>f__AnonymousType1<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Source <get_isReady>b__20_13(<>f__AnonymousType1<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_2(BadWordProvider bpLTR) { }

		[NullableContext(0)]
		internal IEnumerable<Source> <get_isReady>b__20_3(BadWordProvider bpLTR) { }

		[NullableContext(0)]
		internal <>f__AnonymousType0<BadWordProvider, Source> <get_isReady>b__20_4(BadWordProvider bpLTR, Source src) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_5(<>f__AnonymousType0<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Source <get_isReady>b__20_7(<>f__AnonymousType0<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__20_8(BadWordProvider bpRTL) { }

		[NullableContext(0)]
		internal IEnumerable<Source> <get_isReady>b__20_9(BadWordProvider bpRTL) { }

		[NullableContext(0)]
		internal string <GetAll>b__23_0(string x) { }

		[NullableContext(0)]
		internal IEnumerable<String> <GetAll>b__23_1(List<String> words) { }

		[NullableContext(0)]
		internal IEnumerable<String> <GetAll>b__23_10(List<String> words) { }

		[NullableContext(0)]
		internal <>f__AnonymousType2<List`1<String>, String> <GetAll>b__23_11(List<String> words, string simpleWord) { }

		[NullableContext(0)]
		internal string <GetAll>b__23_14(<>f__AnonymousType2<List`1<String>, String> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal IEnumerable<Match> <GetAll>b__23_16(MatchCollection matches) { }

		[NullableContext(0)]
		internal <>f__AnonymousType3<MatchCollection, Match> <GetAll>b__23_17(MatchCollection matches, Match match) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__23_18(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal <>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <GetAll>b__23_19(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0, Capture capture) { }

		[NullableContext(0)]
		internal <>f__AnonymousType2<List`1<String>, String> <GetAll>b__23_2(List<String> words, string simpleWord) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__23_21(<>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <>h__TransparentIdentifier1) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__23_24(Match match) { }

		[NullableContext(0)]
		internal <>f__AnonymousType5<Match, Capture> <GetAll>b__23_25(Match match, Capture capture) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__23_27(<>f__AnonymousType5<Match, Capture> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal string <GetAll>b__23_4(<>f__AnonymousType2<List`1<String>, String> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__23_5(Match match) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__23_6(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__23_8(Match match) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__23_9(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__24_0(Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__24_1(Match match, Capture capture) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__24_10(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__24_2(Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__24_3(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Match> <ReplaceAll>b__24_5(MatchCollection matches) { }

		[NullableContext(0)]
		internal <>f__AnonymousType3<MatchCollection, Match> <ReplaceAll>b__24_6(MatchCollection matches, Match match) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__24_7(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__24_8(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__24_9(Match match) { }

		internal bool <replaceNonLettersOrDigits>b__27_0(char c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass22_0
	{
		[Nullable(0)]
		public string _text; //Field offset: 0x10
		[Nullable(0)]
		public Func<String, Boolean> <>9__2; //Field offset: 0x18
		[Nullable(0)]
		public Func<String, Boolean> <>9__3; //Field offset: 0x20
		[Nullable(0)]
		public Func<String, Boolean> <>9__4; //Field offset: 0x28
		[Nullable(0)]
		public Func<String, Boolean> <>9__5; //Field offset: 0x30

		public <>c__DisplayClass22_0() { }

		[NullableContext(0)]
		internal bool <Contains>b__0(List<String> words) { }

		[NullableContext(0)]
		internal bool <Contains>b__1(Regex badWordRegex) { }

		[NullableContext(0)]
		internal bool <Contains>b__2(string simpleWord) { }

		[NullableContext(0)]
		internal bool <Contains>b__3(string simpleWord) { }

		[NullableContext(0)]
		internal bool <Contains>b__4(string simpleWord) { }

		[NullableContext(0)]
		internal bool <Contains>b__5(string simpleWord) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public string _text; //Field offset: 0x10
		[Nullable(0)]
		public Func<<>f__AnonymousType2`2<List`1<String>, String>, Boolean> <>9__3; //Field offset: 0x18
		[Nullable(0)]
		public Func<String, Boolean> <>9__7; //Field offset: 0x20
		[Nullable(0)]
		public Func<<>f__AnonymousType2`2<List`1<String>, String>, Boolean> <>9__12; //Field offset: 0x28
		[Nullable(0)]
		public Func<Regex, MatchCollection> <>9__15; //Field offset: 0x30
		[Nullable(0)]
		public Func<String, Boolean> <>9__22; //Field offset: 0x38

		public <>c__DisplayClass23_0() { }

		[NullableContext(0)]
		internal bool <GetAll>b__12(<>f__AnonymousType2<List`1<String>, String> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal MatchCollection <GetAll>b__15(Regex badWordsResource) { }

		[NullableContext(0)]
		internal bool <GetAll>b__22(string simpleWord) { }

		[NullableContext(0)]
		internal bool <GetAll>b__3(<>f__AnonymousType2<List`1<String>, String> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal bool <GetAll>b__7(string simpleWord) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		[Nullable(0)]
		public string _text; //Field offset: 0x10
		[Nullable(0)]
		public Func<Regex, MatchCollection> <>9__4; //Field offset: 0x18

		public <>c__DisplayClass24_0() { }

		[NullableContext(0)]
		internal MatchCollection <ReplaceAll>b__4(Regex badWordsResource) { }

	}

	public string ReplaceCharacters; //Field offset: 0x28
	public ReplaceMode Mode; //Field offset: 0x30
	public bool RemoveSpaces; //Field offset: 0x34
	public bool SimpleCheck; //Field offset: 0x35
	private readonly List<BadWordProvider> tempBadWordProviderLTR; //Field offset: 0x38
	private readonly List<BadWordProvider> tempBadWordProviderRTL; //Field offset: 0x40
	private readonly Dictionary<String, Regex> exactBadwordsRegex; //Field offset: 0x48
	private readonly Dictionary<String, List`1<Regex>> debugExactBadwordsRegex; //Field offset: 0x50
	private readonly Dictionary<String, List`1<String>> simpleBadwords; //Field offset: 0x58
	private bool ready; //Field offset: 0x60
	private bool readyFirstime; //Field offset: 0x61
	private List<BadWordProvider> badWordProviderLTR; //Field offset: 0x68
	private List<BadWordProvider> badWordProviderRTL; //Field offset: 0x70

	public List<BadWordProvider> BadWordProviderLTR
	{
		 get { } //Length: 8
		 set { } //Length: 964
	}

	public List<BadWordProvider> BadWordProviderRTL
	{
		 get { } //Length: 8
		 set { } //Length: 964
	}

	public virtual bool isReady
	{
		 get { } //Length: 3916
	}

	public BadWordFilter(List<BadWordProvider> badWordProviderLTR, List<BadWordProvider> badWordProviderRTL, string replaceCharacters = "*", ReplaceMode mode = 0, bool simpleCheck = false, bool removeSpaces = false, bool disableOrdering = false) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_isReady>b__20_12(<>f__AnonymousType1<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_isReady>b__20_6(<>f__AnonymousType0<BadWordProvider, Source> <>h__TransparentIdentifier0) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetAll>b__23_13(<>f__AnonymousType2<List`1<String>, String> <>h__TransparentIdentifier0) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetAll>b__23_20(<>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <>h__TransparentIdentifier1) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetAll>b__23_23(string simpleWord) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GetAll>b__23_26(<>f__AnonymousType5<Match, Capture> <>h__TransparentIdentifier0) { }

	public virtual bool Contains(string text, String[] sourceNames) { }

	public List<BadWordProvider> get_BadWordProviderLTR() { }

	public List<BadWordProvider> get_BadWordProviderRTL() { }

	public virtual bool get_isReady() { }

	public virtual List<String> GetAll(string text, String[] sourceNames) { }

	public virtual string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	private string replaceCapture(string text, Capture capture, bool markOnly, string prefix, string postfix, int offset) { }

	private static string replaceLeetAdvancedToText(string input) { }

	private static string replaceLeetToText(string input) { }

	private static string replaceNonLettersOrDigits(string input) { }

	private static string replaceSpacesBetweenLetters(string text, int maxTextLength = 1) { }

	protected string replaceText(string input) { }

	public void set_BadWordProviderLTR(List<BadWordProvider> value) { }

	public void set_BadWordProviderRTL(List<BadWordProvider> value) { }

}


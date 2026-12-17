namespace Crosstales.BWF.Filter;

[Nullable(0)]
[NullableContext(1)]
public class DomainFilter : BaseFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DomainProvider, Boolean> <>9__11_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DomainProvider, Boolean> <>9__11_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DomainProvider, IEnumerable`1<Source>> <>9__11_2; //Field offset: 0x18
		[Nullable(0)]
		public static Func<DomainProvider, Source, <>f__AnonymousType6`2<DomainProvider, Source>> <>9__11_3; //Field offset: 0x20
		[Nullable(0)]
		public static Func<<>f__AnonymousType6`2<DomainProvider, Source>, Boolean> <>9__11_4; //Field offset: 0x28
		[Nullable(0)]
		public static Func<<>f__AnonymousType6`2<DomainProvider, Source>, Source> <>9__11_6; //Field offset: 0x30
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__14_1; //Field offset: 0x38
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__14_2; //Field offset: 0x40
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__14_3; //Field offset: 0x48
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__14_4; //Field offset: 0x50
		[Nullable(0)]
		public static Func<MatchCollection, IEnumerable`1<Match>> <>9__14_6; //Field offset: 0x58
		[Nullable(0)]
		public static Func<MatchCollection, Match, <>f__AnonymousType3`2<MatchCollection, Match>> <>9__14_7; //Field offset: 0x60
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, IEnumerable`1<Capture>> <>9__14_8; //Field offset: 0x68
		[Nullable(0)]
		public static Func<<>f__AnonymousType3`2<MatchCollection, Match>, Capture, <>f__AnonymousType4`2<<>f__AnonymousType3`2<MatchCollection, Match>, Capture>> <>9__14_9; //Field offset: 0x70
		[Nullable(0)]
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<MatchCollection, Match>, Capture>, Capture> <>9__14_11; //Field offset: 0x78
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__14_12; //Field offset: 0x80
		[Nullable(0)]
		public static Func<Match, Capture, <>f__AnonymousType5`2<Match, Capture>> <>9__14_13; //Field offset: 0x88
		[Nullable(0)]
		public static Func<<>f__AnonymousType5`2<Match, Capture>, Capture> <>9__14_15; //Field offset: 0x90
		[Nullable(0)]
		public static Func<String, String> <>9__14_0; //Field offset: 0x98
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__15_5; //Field offset: 0xA0
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__15_6; //Field offset: 0xA8
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__15_7; //Field offset: 0xB0
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__15_8; //Field offset: 0xB8
		[Nullable(0)]
		public static Func<Regex, Match, <>f__AnonymousType7`2<Regex, Match>> <>9__15_1; //Field offset: 0xC0
		[Nullable(0)]
		public static Func<<>f__AnonymousType7`2<Regex, Match>, IEnumerable`1<Capture>> <>9__15_2; //Field offset: 0xC8
		[Nullable(0)]
		public static Func<<>f__AnonymousType7`2<Regex, Match>, Capture, Capture> <>9__15_3; //Field offset: 0xD0
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__15_9; //Field offset: 0xD8
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__15_10; //Field offset: 0xE0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <get_isReady>b__11_0(DomainProvider dp) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__11_1(DomainProvider dp) { }

		[NullableContext(0)]
		internal IEnumerable<Source> <get_isReady>b__11_2(DomainProvider dp) { }

		[NullableContext(0)]
		internal <>f__AnonymousType6<DomainProvider, Source> <get_isReady>b__11_3(DomainProvider dp, Source src) { }

		[NullableContext(0)]
		internal bool <get_isReady>b__11_4(<>f__AnonymousType6<DomainProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Source <get_isReady>b__11_6(<>f__AnonymousType6<DomainProvider, Source> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal string <GetAll>b__14_0(string x) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__14_1(Match match) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__14_11(<>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <>h__TransparentIdentifier1) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__14_12(Match match) { }

		[NullableContext(0)]
		internal <>f__AnonymousType5<Match, Capture> <GetAll>b__14_13(Match match, Capture capture) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__14_15(<>f__AnonymousType5<Match, Capture> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__14_2(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__14_3(Match match) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__14_4(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Match> <GetAll>b__14_6(MatchCollection matches) { }

		[NullableContext(0)]
		internal <>f__AnonymousType3<MatchCollection, Match> <GetAll>b__14_7(MatchCollection matches, Match match) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__14_8(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal <>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <GetAll>b__14_9(<>f__AnonymousType3<MatchCollection, Match> <>h__TransparentIdentifier0, Capture capture) { }

		[NullableContext(0)]
		internal <>f__AnonymousType7<Regex, Match> <ReplaceAll>b__15_1(Regex domainRegex, Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__15_10(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__15_2(<>f__AnonymousType7<Regex, Match> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__15_3(<>f__AnonymousType7<Regex, Match> <>h__TransparentIdentifier0, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__15_5(Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__15_6(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__15_7(Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__15_8(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__15_9(Match match) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		[NullableContext(0)]
		internal bool <Contains>b__0(Regex domainRegex) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10
		[Nullable(0)]
		public DomainFilter <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public Func<Regex, MatchCollection> <>9__5; //Field offset: 0x20
		[Nullable(0)]
		public Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<MatchCollection, Match>, Capture>, Boolean> <>9__10; //Field offset: 0x28
		[Nullable(0)]
		public Func<<>f__AnonymousType5`2<Match, Capture>, Boolean> <>9__14; //Field offset: 0x30

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <GetAll>b__10(<>f__AnonymousType4<<>f__AnonymousType3`2<MatchCollection, Match>, Capture> <>h__TransparentIdentifier1) { }

		[NullableContext(0)]
		internal bool <GetAll>b__14(<>f__AnonymousType5<Match, Capture> <>h__TransparentIdentifier0) { }

		[NullableContext(0)]
		internal MatchCollection <GetAll>b__5(Regex domainRegex) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		[Nullable(0)]
		public string text; //Field offset: 0x10
		public bool markOnly; //Field offset: 0x18
		[Nullable(0)]
		public string prefix; //Field offset: 0x20
		[Nullable(0)]
		public string postfix; //Field offset: 0x28
		[Nullable(0)]
		public DomainFilter <>4__this; //Field offset: 0x30
		[Nullable(0)]
		public Func<String, Capture, String> <>9__11; //Field offset: 0x38

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal IEnumerable<Match> <ReplaceAll>b__0(Regex domainRegex) { }

		[NullableContext(0)]
		internal string <ReplaceAll>b__11(string current, Capture capture) { }

		[NullableContext(0)]
		internal string <ReplaceAll>b__4(string current, Capture capture) { }

	}

	public string ReplaceCharacters; //Field offset: 0x28
	private List<DomainProvider> domainProvider; //Field offset: 0x30
	private readonly List<DomainProvider> tempDomainProvider; //Field offset: 0x38
	private readonly Dictionary<String, Regex> domainsRegex; //Field offset: 0x40
	private readonly Dictionary<String, List`1<Regex>> debugDomainsRegex; //Field offset: 0x48
	private bool ready; //Field offset: 0x50
	private bool readyFirstime; //Field offset: 0x51

	public List<DomainProvider> DomainProvider
	{
		 get { } //Length: 8
		 set { } //Length: 900
	}

	public virtual bool isReady
	{
		 get { } //Length: 2096
	}

	public DomainFilter(List<DomainProvider> domainProvider, string replaceCharacters = "*", bool disableOrdering = false) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <get_isReady>b__11_5(<>f__AnonymousType6<DomainProvider, Source> <>h__TransparentIdentifier0) { }

	public virtual bool Contains(string text, String[] sourceNames) { }

	public List<DomainProvider> get_DomainProvider() { }

	public virtual bool get_isReady() { }

	public virtual List<String> GetAll(string text, String[] sourceNames) { }

	public virtual string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public void set_DomainProvider(List<DomainProvider> value) { }

}


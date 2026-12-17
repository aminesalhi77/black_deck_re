namespace Crosstales.BWF.Filter;

[Nullable(0)]
[NullableContext(1)]
public class CapitalizationFilter : BaseFilter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__12_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__12_2; //Field offset: 0x10
		[Nullable(0)]
		public static Func<String, String> <>9__12_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<Match, IEnumerable`1<Capture>> <>9__13_0; //Field offset: 0x20
		[Nullable(0)]
		public static Func<Match, Capture, Capture> <>9__13_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetAll>b__12_0(string x) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <GetAll>b__12_1(Match match) { }

		[NullableContext(0)]
		internal Capture <GetAll>b__12_2(Match match, Capture capture) { }

		[NullableContext(0)]
		internal IEnumerable<Capture> <ReplaceAll>b__13_0(Match match) { }

		[NullableContext(0)]
		internal Capture <ReplaceAll>b__13_1(Match match, Capture capture) { }

	}

	private int characterNumber; //Field offset: 0x28
	[CompilerGenerated]
	private Regex <RegularExpression>k__BackingField; //Field offset: 0x30

	public int CharacterNumber
	{
		 get { } //Length: 8
		 set { } //Length: 228
	}

	public virtual bool isReady
	{
		 get { } //Length: 8
	}

	public private Regex RegularExpression
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CapitalizationFilter(int capitalizationCharsNumber = 3, bool disableOrdering = false) { }

	public virtual bool Contains(string text, String[] sourceNames) { }

	public int get_CharacterNumber() { }

	public virtual bool get_isReady() { }

	[CompilerGenerated]
	public Regex get_RegularExpression() { }

	public virtual List<String> GetAll(string text, String[] sourceNames) { }

	public virtual string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", String[] sourceNames) { }

	public void set_CharacterNumber(int value) { }

	[CompilerGenerated]
	private void set_RegularExpression(Regex value) { }

}


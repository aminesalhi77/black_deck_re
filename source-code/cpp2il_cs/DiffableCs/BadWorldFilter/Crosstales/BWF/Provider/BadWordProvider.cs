namespace Crosstales.BWF.Provider;

[Nullable(0)]
[NullableContext(1)]
public abstract class BadWordProvider : BaseProvider
{
	private const string exactRegexStart = "(?<![\w\d])"; //Field offset: 0x0
	private const string exactRegexEnd = "s?(?![\w\d])"; //Field offset: 0x0
	protected readonly List<BadWords> badwords; //Field offset: 0x58
	private Dictionary<String, Regex> exactBadwordsRegex; //Field offset: 0x60
	private Dictionary<String, List`1<Regex>> debugExactBadwordsRegex; //Field offset: 0x68
	private Dictionary<String, List`1<String>> simpleBadwords; //Field offset: 0x70

	public Dictionary<String, List`1<Regex>> DebugExactBadwordsRegex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Dictionary<String, Regex> ExactBadwordsRegex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Dictionary<String, List`1<String>> SimpleBadwords
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected BadWordProvider() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private Regex <init>b__17_0(string line) { }

	public Dictionary<String, List`1<Regex>> get_DebugExactBadwordsRegex() { }

	public Dictionary<String, Regex> get_ExactBadwordsRegex() { }

	public Dictionary<String, List`1<String>> get_SimpleBadwords() { }

	protected virtual void init() { }

	public virtual void Load() { }

	protected void set_DebugExactBadwordsRegex(Dictionary<String, List`1<Regex>> value) { }

	protected void set_ExactBadwordsRegex(Dictionary<String, Regex> value) { }

	protected void set_SimpleBadwords(Dictionary<String, List`1<String>> value) { }

	private void Start() { }

}


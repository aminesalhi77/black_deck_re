namespace Crosstales.BWF.Provider;

[Nullable(0)]
[NullableContext(1)]
public abstract class DomainProvider : BaseProvider
{
	private const string domainRegexStart = "\b{0,1}((ht|f)tp(s?)\:\/\/)?[\w\-\.\@]*[\.]"; //Field offset: 0x0
	private const string domainRegexEnd = "(:\d{1,5})?(\/|\b)"; //Field offset: 0x0
	protected readonly List<Domains> domains; //Field offset: 0x58
	private Dictionary<String, Regex> domainsRegex; //Field offset: 0x60
	private Dictionary<String, List`1<Regex>> debugDomainsRegex; //Field offset: 0x68

	public Dictionary<String, List`1<Regex>> DebugDomainsRegex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Dictionary<String, Regex> DomainsRegex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected DomainProvider() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private Regex <init>b__13_0(string line) { }

	public Dictionary<String, List`1<Regex>> get_DebugDomainsRegex() { }

	public Dictionary<String, Regex> get_DomainsRegex() { }

	protected virtual void init() { }

	public virtual void Load() { }

	protected void set_DebugDomainsRegex(Dictionary<String, List`1<Regex>> value) { }

	protected void set_DomainsRegex(Dictionary<String, Regex> value) { }

	private void Start() { }

}


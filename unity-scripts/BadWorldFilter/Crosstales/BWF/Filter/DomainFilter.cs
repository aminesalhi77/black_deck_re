using System.Collections.Generic;
using System.Text.RegularExpressions;
using Crosstales.BWF.Provider;

namespace Crosstales.BWF.Filter;

public class DomainFilter : BaseFilter
{
	public string ReplaceCharacters;

	private List<DomainProvider> domainProvider;

	private readonly List<DomainProvider> tempDomainProvider;

	private readonly Dictionary<string, Regex> domainsRegex;

	private readonly Dictionary<string, List<Regex>> debugDomainsRegex;

	private bool ready;

	private bool readyFirstime;

	public List<DomainProvider> DomainProvider
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override bool isReady => false;

	public DomainFilter(List<DomainProvider> domainProvider, string replaceCharacters = "*", bool disableOrdering = false)
		: base(disableOrdering: false)
	{
	}

	public override bool Contains(string text, params string[] sourceNames)
	{
		return false;
	}

	public override List<string> GetAll(string text, params string[] sourceNames)
	{
		return null;
	}

	public override string ReplaceAll(string text, bool markOnly = false, string prefix = "", string postfix = "", params string[] sourceNames)
	{
		return null;
	}
}

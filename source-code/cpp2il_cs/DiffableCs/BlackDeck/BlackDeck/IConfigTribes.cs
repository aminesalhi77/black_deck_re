namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTribes
{

	public IReadOnlyList<ITribe> AllTribes
	{
		 get { } //Length: 0
	}

	public string LocalizationPrefix
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ITribe> get_AllTribes() { }

	public string get_LocalizationPrefix() { }

	public bool TryGetTribe(string tag, out ITribe tribe) { }

	public bool TryGetTribe(IEnumerable<String> tags, out ITribe tribe) { }

}


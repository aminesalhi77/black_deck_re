namespace BlackDeck;

[NullableContext(1)]
public interface IDataRedirect
{

	public IReadOnlyList<RedirectType> RedirectTypes
	{
		 get { } //Length: 0
	}

	public RedirectZone RedirectZone
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<RedirectType> get_RedirectTypes() { }

	public RedirectZone get_RedirectZone() { }

}


namespace BlackDeck;

[NullableContext(1)]
public interface IDeepLinkHandler
{

	public void Handle(IReadOnlyDictionary<String, String> parameters) { }

	public void Initialize() { }

}


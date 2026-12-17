namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class DeepLinkDispatcher
{
	private const string ACTION_OPEN = "open"; //Field offset: 0x0
	private const string TARGET_SCREEN = "screen"; //Field offset: 0x0
	private readonly Dictionary<String, IDeepLinkHandler> _handlers; //Field offset: 0x10

	public DeepLinkDispatcher() { }

	public void Dispatch(Uri uri) { }

	private Dictionary<String, String> ParseQueryParams(string query) { }

	public void Register(string key, IDeepLinkHandler handler) { }

}


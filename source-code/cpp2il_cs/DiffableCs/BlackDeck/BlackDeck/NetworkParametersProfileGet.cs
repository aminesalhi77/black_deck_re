namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersProfileGet : NetworkParametersBase
{
	public string BuildVersion; //Field offset: 0x88
	public string BuildHash; //Field offset: 0x90
	public string Place; //Field offset: 0x98
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IReadOnlyDictionary<String, Boolean> SentData; //Field offset: 0xA0
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public IReadOnlyDictionary<String, String> LocalData; //Field offset: 0xA8
	public bool IsCompressed; //Field offset: 0xB0

	public NetworkParametersProfileGet(string place, IReadOnlyDictionary<String, Boolean> sentData, IReadOnlyDictionary<String, String> localData, bool isCompressed) { }

}


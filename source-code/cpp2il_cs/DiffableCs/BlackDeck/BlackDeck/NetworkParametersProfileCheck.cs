namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersProfileCheck : NetworkParametersBase
{
	public IReadOnlyDictionary<String, UInt64> Revisions; //Field offset: 0x88
	public string BundleName; //Field offset: 0x90
	public int AbGroup; //Field offset: 0x98

	public NetworkParametersProfileCheck(IReadOnlyDictionary<String, UInt64> revisions, string bundleName, int abGroup) { }

}


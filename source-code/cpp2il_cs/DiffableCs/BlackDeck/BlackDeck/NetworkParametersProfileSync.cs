namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class NetworkParametersProfileSync : NetworkParametersBase
{
	public string BundleName; //Field offset: 0x88
	public string BuildVersion; //Field offset: 0x90
	public string Place; //Field offset: 0x98
	public IReadOnlyDictionary<String, Boolean> SentData; //Field offset: 0xA0
	public IReadOnlyDictionary<String, UInt64> Revisions; //Field offset: 0xA8
	public IReadOnlyDictionary<String, String> Data; //Field offset: 0xB0
	public IReadOnlyDictionary<String, Int32> PublicStatistics; //Field offset: 0xB8
	public IReadOnlyDictionary<String, Int32> LiveOps; //Field offset: 0xC0
	public IReadOnlyDictionary<String, Boolean> Compressed; //Field offset: 0xC8
	public IList<IDataOperation> Operations; //Field offset: 0xD0
	public bool IsGuildInfo; //Field offset: 0xD8

	public NetworkParametersProfileSync(string place, string bundleName, IReadOnlyDictionary<String, Boolean> sentData, IReadOnlyDictionary<String, UInt64> revisions, IReadOnlyDictionary<String, String> data, IReadOnlyDictionary<String, Boolean> compressed, IReadOnlyDictionary<String, Int32> publicStatistics, IReadOnlyDictionary<String, Int32> rawLiveOps, bool isGuildInfo, IList<IDataOperation> operations) { }

}


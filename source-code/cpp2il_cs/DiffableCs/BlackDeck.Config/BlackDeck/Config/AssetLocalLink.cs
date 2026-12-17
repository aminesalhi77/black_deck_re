namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class AssetLocalLink
{
	[FromCsv("Remote")]
	[SerializeField]
	private string remoteAsset; //Field offset: 0x10
	[FromCsv("Local")]
	[SerializeField]
	private string localAsset; //Field offset: 0x18

	public string LocalAsset
	{
		 get { } //Length: 8
	}

	public string RemoteAsset
	{
		 get { } //Length: 8
	}

	public AssetLocalLink() { }

	public string get_LocalAsset() { }

	public string get_RemoteAsset() { }

}


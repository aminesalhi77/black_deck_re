namespace BlackDeck.Assets;

[Nullable(0)]
[NullableContext(2)]
public class PoolConfig : ScriptableObject
{
	[SerializeField]
	private AssetReferenceGameObject prefabReference; //Field offset: 0x18
	[SerializeField]
	private GameObject prefab; //Field offset: 0x20
	[Nullable(1)]
	[SerializeField]
	private string poolTagFallback; //Field offset: 0x28
	[SerializeField]
	private int countInPoolOnStart; //Field offset: 0x30
	[SerializeField]
	private LoadGroup group; //Field offset: 0x34
	[SerializeField]
	private RemoteGroup remoteOption; //Field offset: 0x38

	public int CountInPoolOnStart
	{
		 get { } //Length: 8
	}

	public LoadGroup Group
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public string PoolTagFallback
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public GameObject Prefab
	{
		 get { } //Length: 8
	}

	public AssetReferenceGameObject PrefabReference
	{
		 get { } //Length: 8
	}

	public RemoteGroup RemoteOption
	{
		 get { } //Length: 8
	}

	public PoolConfig() { }

	public int get_CountInPoolOnStart() { }

	public LoadGroup get_Group() { }

	[NullableContext(1)]
	public string get_PoolTagFallback() { }

	public GameObject get_Prefab() { }

	public AssetReferenceGameObject get_PrefabReference() { }

	public RemoteGroup get_RemoteOption() { }

}


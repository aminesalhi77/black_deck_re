namespace BlackDeck;

[NullableContext(1)]
public interface IData : IModule
{

	[Nullable(2)]
	public IDataRequest ActiveRequest
	{
		[NullableContext(2)]
		 get { } //Length: 0
	}

	public ICreateManager CreateManager
	{
		 get { } //Length: 0
	}

	public bool IsFoilMigration1295
	{
		 get { } //Length: 0
	}

	public bool IsLoad
	{
		 get { } //Length: 0
	}

	public bool IsLoadFromCache
	{
		 get { } //Length: 0
	}

	public IDataPlayer PlayerData
	{
		 get { } //Length: 0
	}

	public TimeSpan TimeDelta
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public Version VersionMigrate
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random) { }

	[NullableContext(0)]
	public UniTask<Boolean> CollectionsFetch(IReadOnlyDictionary<String, String> data, CancellationToken cancellationToken) { }

	public IReadOnlyDictionary<String, String> CollectionsGetJson(CollectionType collectionType) { }

	public IReadOnlyDictionary<String, UInt64> CollectionsGetRevisions(CollectionType collectionType) { }

	public UniTask CollectionsLoad(CancellationToken cancellationToken) { }

	[NullableContext(0)]
	public UniTask<Boolean> CollectionsMigrate(CancellationToken cancellationToken) { }

	public UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken) { }

	[NullableContext(2)]
	public IDataRequest get_ActiveRequest() { }

	public ICreateManager get_CreateManager() { }

	public bool get_IsFoilMigration1295() { }

	public bool get_IsLoad() { }

	public bool get_IsLoadFromCache() { }

	public IDataPlayer get_PlayerData() { }

	public TimeSpan get_TimeDelta() { }

	[NullableContext(2)]
	public Version get_VersionMigrate() { }

	public T GetFeature() { }

	public bool IsHasData(CollectionType collectionType) { }

	public bool IsNeedCreate(CollectionType collectionType) { }

	public bool IsNeedMigrate(CollectionType collectionType) { }

	public UniTask OnLoad(string playerId, Dictionary<String, String> collections, IGameTime time, CancellationToken cancellationToken) { }

	public UniTask OnLoadLocal(CancellationToken cancellationToken) { }

	public void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time) { }

	public UniTask<T> Request(T request, CancellationToken token) { }

	public void Reset() { }

	public void SaveEnable(bool isEnable) { }

	[NullableContext(2)]
	public void set_VersionMigrate(Version value) { }

	public void StartLoops() { }

	public UniTask<HashSet`1<String>> TryCollectionsChangesCheck() { }

	public UniTask TryCollectionsSave(CancellationToken token) { }

	public void UpdateTimeDelta(NetworkBackendResult result) { }

}


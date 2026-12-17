using System;
using System.Collections.Generic;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IData : IModule
{
	IDataPlayer PlayerData { get; }

	ICreateManager CreateManager { get; }

	TimeSpan TimeDelta { get; }

	IDataRequest? ActiveRequest { get; }

	Version? VersionMigrate { get; set; }

	bool IsLoadFromCache { get; }

	bool IsLoad { get; }

	bool IsFoilMigration1295 { get; }

	void UpdateTimeDelta(NetworkBackendResult result);

	void Reset();

	UniTask<T> Request<T>(T request, CancellationToken token) where T : class, IDataRequest;

	void SaveEnable(bool isEnable);

	bool IsHasData(CollectionType collectionType);

	bool IsNeedMigrate(CollectionType collectionType);

	bool IsNeedCreate(CollectionType collectionType);

	T GetFeature<T>() where T : notnull, IDataFeature;

	IReadOnlyDictionary<string, string> CollectionsGetJson(CollectionType collectionType);

	IReadOnlyDictionary<string, ulong> CollectionsGetRevisions(CollectionType collectionType);

	UniTask CollectionsRead(string playerId, string sessionId, CancellationToken cancellationToken);

	UniTask<bool> CollectionsFetch(IReadOnlyDictionary<string, string> data, CancellationToken cancellationToken);

	UniTask CollectionsCreate(CancellationToken cancellationToken, IGameTime time, IGameRandom random);

	UniTask CollectionsLoad(CancellationToken cancellationToken);

	UniTask<bool> CollectionsMigrate(CancellationToken cancellationToken);

	UniTask OnLoadLocal(CancellationToken cancellationToken);

	UniTask OnLoad(string playerId, Dictionary<string, string> collections, IGameTime time, CancellationToken cancellationToken);

	void StartLoops();

	UniTask<HashSet<string>> TryCollectionsChangesCheck();

	UniTask TryCollectionsSave(CancellationToken token);

	void PrepareCollectionsCopyToStage(IGameRandom random, IGameTime time);
}

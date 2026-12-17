using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.U2D;

namespace BlackDeck;

public interface IAssets : IModule
{
	Sprite ErrorSprite { get; }

	bool RemoteAssetsEnable { get; set; }

	IConfigDownloadManager DownloadManager { get; }

	event Action<string> OnDownloadComplete;

	Sprite GetSprite(string spriteName);

	string GetAvatar(int index);

	string GetAvatar(string index);

	Material GetMaterials(ConfigEnums.MaterialType type);

	void UnloadResource(string path);

	UniTask<Sprite> LoadResource(string path);

	UniTask InstantiatePoolElementsAsync(CancellationToken token);

	UniTask InitPoolElementsAsync(CancellationToken token);

	IPoolElement Get(string poolTag);

	T Get<T>(string poolTag) where T : notnull, IPoolElement;

	IPoolElement Get(string poolTag, Vector3 position);

	T Get<T>(string poolTag, Vector3 position) where T : notnull, IPoolElement;

	IPoolElement Get(string poolTag, Transform parent);

	T Get<T>(string poolTag, Transform parent) where T : notnull, IPoolElement;

	(T, TF) TryGet<T, TF>(string poolTag, Transform parent) where T : notnull, IPoolElement where TF : notnull, IPoolElement;

	(T, TF) TryGet<T, TF>(string poolTag, Transform parent, Vector3 localPosition) where T : notnull, IPoolElement where TF : notnull, IPoolElement;

	IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition);

	T Get<T>(string poolTag, Transform parent, Vector3 localPosition) where T : notnull, IPoolElement;

	IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale);

	T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Vector3 localScale) where T : notnull, IPoolElement;

	IPoolElement Get(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion);

	T Get<T>(string poolTag, Transform parent, Vector3 localPosition, Quaternion quaternion) where T : notnull, IPoolElement;

	T GetStatic<T>(string poolTag) where T : notnull, MonoBehaviour;

	void Release(IPoolElement poolElement);

	void Release((IPoolElement? target, IPoolElement? fallback) poolElement);

	void Release<T>(IList<T> list, bool isClearList = true) where T : notnull, IPoolElement;

	UniTask InitRemoteAtlases(IReadOnlyList<AssetReferenceT<SpriteAtlas>> atlases, CancellationToken token);

	IEnumerable<T> GetAllActiveElements<T>() where T : notnull, IPoolElement;

	void Clear();
}

using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BlackDeck.Assets;

public class PoolConfig : ScriptableObject
{
	[SerializeField]
	private AssetReferenceGameObject? prefabReference;

	[SerializeField]
	private GameObject? prefab;

	[SerializeField]
	private string poolTagFallback;

	[SerializeField]
	private int countInPoolOnStart;

	[SerializeField]
	private IPoolElement.LoadGroup group;

	[SerializeField]
	private IPoolElement.RemoteGroup remoteOption;

	public AssetReferenceGameObject? PrefabReference => null;

	public GameObject? Prefab => null;

	public string PoolTagFallback => null;

	public int CountInPoolOnStart => 0;

	public IPoolElement.LoadGroup Group => IPoolElement.LoadGroup.OnCall;

	public IPoolElement.RemoteGroup RemoteOption => IPoolElement.RemoteGroup.None;
}

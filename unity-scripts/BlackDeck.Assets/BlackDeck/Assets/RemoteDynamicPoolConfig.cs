using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Assets;

[CreateAssetMenu(fileName = "RemoteDynamicPoolConfig", menuName = "ScriptableObject/RemoteDynamicPoolConfig")]
public class RemoteDynamicPoolConfig : ScriptableObject
{
	[SerializeField]
	private List<PoolConfig> poolConfigs;

	public IReadOnlyList<PoolConfig> PoolConfigs => null;

	public bool TryGetPoolConfig(string poolTag, out PoolConfig poolConfig)
	{
		poolConfig = null;
		return false;
	}

	public void AddConfig(PoolConfig poolConfig)
	{
	}

	public void Reset()
	{
	}
}

using UnityEngine;

namespace BlackDeck;

public interface IPoolElement
{
	public enum LoadGroup
	{
		OnCall = 0,
		OnStart = 1
	}

	public enum RemoteGroup
	{
		None = 0,
		Static = 1,
		Dynamic = 2
	}

	string PoolTag { get; set; }

	string PoolTagFallback { get; set; }

	int PoolCount { get; set; }

	LoadGroup Group { get; set; }

	RemoteGroup RemoteOption { get; set; }

	Transform Transform { get; }

	void OnReturnToPool();

	void OnGetInPool();
}

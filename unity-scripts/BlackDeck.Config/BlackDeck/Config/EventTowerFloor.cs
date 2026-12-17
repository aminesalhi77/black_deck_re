using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EventTowerFloor : IEventTowerFloor, ISerializationCallbackReceiver
{
	[SerializeField]
	private int minBucket;

	[SerializeField]
	private int maxBucket;

	[Space]
	[SerializeField]
	private int unitLevel;

	private ObscuredInt _obscuredMinBucket;

	private ObscuredInt _obscuredMaxBucket;

	private ObscuredInt _obscuredUnitLevel;

	public int MinBucket => 0;

	public int MaxBucket => 0;

	public int UnitLevel => 0;

	public EventTowerFloor(int minBucket, int maxBucket, int unitLevel)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}

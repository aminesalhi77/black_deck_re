using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EventTowerCheckPoint : IEventTowerCheckPoint
{
	[SerializeField]
	private int fromFloor;

	[SerializeField]
	private int toFloor;

	[SerializeField]
	[Space]
	private int cagedUnitLevel;

	[SerializeField]
	[Space]
	private int monolithHealProgress;

	[SerializeField]
	private int monolithHealFinal;

	[SerializeField]
	private int monolithBuff;

	[SerializeField]
	private int monolithFire;

	[SerializeField]
	private int monolithPoison;

	[Space]
	[SerializeField]
	private List<DataLootConfig> goldReward;

	[SerializeField]
	private List<DataLootConfig> chestReward;

	[SerializeField]
	private List<DataLootConfig> chestFinalReward;

	[SerializeField]
	private List<DataLootConfig> checkPointReward;

	public int FromFloor => 0;

	public int ToFloor => 0;

	public int CagedUnitLevel => 0;

	public int MonolithHealProgress => 0;

	public int MonolithHealFinal => 0;

	public int MonolithBuff => 0;

	public int MonolithFire => 0;

	public int MonolithPoison => 0;

	public IReadOnlyList<IDataLootConfig> GoldReward => null;

	public IReadOnlyList<IDataLootConfig> ChestReward => null;

	public IReadOnlyList<IDataLootConfig> ChestFinalReward => null;

	public IReadOnlyList<IDataLootConfig> CheckPointReward => null;

	public EventTowerCheckPoint(int fromFloor, int toFloor, int cagedUnitLevel, int monolithHealProgress, int monolithHealFinal, int monolithBuff, int monolithFire, int monolithPoison, List<DataLootConfig> goldReward, List<DataLootConfig> chestReward, List<DataLootConfig> chestFinalReward, List<DataLootConfig> checkPointReward)
	{
	}
}

using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DungeonDurationCycle : IDungeonDurationCycle
{
	[SerializeField]
	[FromCsv("Start date")]
	internal SerializableDateTimeUtc startDate;

	[SerializeField]
	[FromCsv("Cycle")]
	internal int cycle;

	[FromCsv("Duration")]
	[SerializeField]
	internal int duration;

	DateTime IDungeonDurationCycle.StartDate => default;

	int IDungeonDurationCycle.Cycle => 0;

	int IDungeonDurationCycle.Duration => 0;

	public int GetCountCycles(DateTime now)
	{
		return 0;
	}

	public DateTime CycleStart(DateTime now)
	{
		return default;
	}

	public (DateTime, DateTime) GetDataCycle(DateTime now)
	{
		return default;
	}
}

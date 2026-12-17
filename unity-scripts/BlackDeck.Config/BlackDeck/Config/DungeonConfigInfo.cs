using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DungeonConfigInfo
{
	[FromCsv("Id")]
	[SerializeField]
	internal string id;

	[FromCsv("Rank unlock")]
	[SerializeField]
	internal int rankUnlock;

	[SerializeField]
	[FromCsv("Initial unlock")]
	internal int initialUnlock;

	[SerializeField]
	[FromCsv("Unlock gems")]
	internal int unlockGems;

	[SerializeField]
	[FromCsv("Unlock period")]
	internal int unlockPeriod;

	[SerializeField]
	[FromCsv("Icon")]
	internal string icon;

	[SerializeField]
	[FromCsv("Image")]
	internal string image;

	[SerializeField]
	internal List<DungeonDurationCycle> durationCycles;
}

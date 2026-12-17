using System;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class SeasonCardSchedule : ISeasonCardSchedule
{
	[SerializeField]
	internal SerializableDictionary<string, SerializedList<int>> cardIdToWeeksMap;

	public SerializableDictionary<string, SerializedList<int>> CardIdToWeeksMap => null;

	public int? GetClosestWeekForCard(string cardId, int currentWeek)
	{
		return null;
	}
}

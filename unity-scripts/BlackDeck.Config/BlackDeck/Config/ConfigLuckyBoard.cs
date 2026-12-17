using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigLuckyBoard", menuName = "ScriptableObject/Configs/ConfigLuckyBoard")]
internal class ConfigLuckyBoard : BaseConfig, IConfigLuckyBoard
{
	[SerializeField]
	private int[] bestRewardSlots;

	public IReadOnlyList<int> BestRewardSlots => null;
}

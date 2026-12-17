using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "WheelOfFortuneConfig", menuName = "ScriptableObject/WheelOfFortune/WheelOfFortuneConfig")]
public class ConfigWheelOfFortune : BaseConfig, IConfigWheelOfFortune, ISerializationCallbackReceiver
{
	[SerializeField]
	private ConfigWheelOfFortuneItem[] goldRewards;

	[SerializeField]
	private ConfigWheelOfFortuneItem[] silverRewards;

	[SerializeField]
	private int goldSpinPrice;

	[SerializeField]
	private int[] firstSilverRewards;

	[SerializeField]
	private int[] firstGoldRewards;

	[HideInInspector]
	[SerializeField]
	private ConfigWheelOfFortuneRaw[] rawData;

	private ObscuredInt _obscuredGoldSpinPrice;

	public IReadOnlyList<IConfigWheelOfFortuneItem> GoldRewards => null;

	public IReadOnlyList<IConfigWheelOfFortuneItem> SilverRewards => null;

	public int GoldSpinPrice => 0;

	public int[] FirstSilverRewards => null;

	public int[] FirstGoldRewards => null;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}

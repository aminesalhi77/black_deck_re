using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;
using UnityEngine.Serialization;

namespace BlackDeck.Config;

[Serializable]
public class DataCardUpgradeAfterBattleConfig : IDataCardUpgradeAfterBattleConfig, ISerializationCallbackReceiver
{
	[FromCsv("Win card exp")]
	[FormerlySerializedAs("_winExp")]
	[SerializeField]
	internal int winExp;

	[FromCsv("Loss card exp")]
	[SerializeField]
	[FormerlySerializedAs("_looseExp")]
	internal int looseExp;

	private ObscuredInt _obscuredWinExp;

	private ObscuredInt _obscuredLooseExp;

	int IDataCardUpgradeAfterBattleConfig.WinExp => 0;

	int IDataCardUpgradeAfterBattleConfig.LooseExp => 0;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}

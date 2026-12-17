using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class StageCardsConfig : IStageCardsConfig
{
	[SerializeField]
	[HideInInspector]
	private string name;

	[SerializeField]
	[Space]
	private int level;

	[SerializeField]
	private int count;

	[Space]
	[SerializeField]
	private int rank;

	[SerializeField]
	private int ascension;

	[Space]
	[SerializeField]
	private int accuracyModifier;

	[SerializeField]
	private int spellBlockModifier;

	[SerializeField]
	private int criticalChanceModifier;

	[SerializeField]
	private int criticalDamageModifier;

	[SerializeField]
	private int antiCriticalChanceModifier;

	[SerializeField]
	private int antiCriticalDamageModifier;

	[Space]
	[SerializeField]
	private bool isLeader;

	[SerializeField]
	[Space]
	[Range(0f, 5f)]
	private int godDeckPosition;

	public string Name => null;

	public int Level => 0;

	public int Count => 0;

	public int Rank => 0;

	public int Ascension => 0;

	public int AccuracyModifier => 0;

	public int SpellBlockModifier => 0;

	public int CriticalChanceModifier => 0;

	public int CriticalDamageModifier => 0;

	public int AntiCriticalChanceModifier => 0;

	public int AntiCriticalDamageModifier => 0;

	public bool IsLeader => false;

	public int GodDeckPosition => 0;

	public StageCardsConfig(string name)
	{
	}
}

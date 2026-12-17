using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AntiCheatGroupConfig
{
	[FromCsv("%Group")]
	[SerializeField]
	private string group;

	[SerializeField]
	[FromCsv("ActiveDayMult")]
	private float activeDayMult;

	[SerializeField]
	[FromCsv("ActivityTimeMult")]
	private float activityTimeMult;

	[SerializeField]
	[FromCsv("LTVUSDMult")]
	private float ltvUsdMult;

	[FromCsv("AdMult")]
	[SerializeField]
	private float adMult;

	[SerializeField]
	[FromCsv("MultiplierMistrust")]
	private float multiplierMistrust;

	[FromCsv("MultiplierCheater")]
	[SerializeField]
	private float multiplierCheater;

	[FromCsv("AddValue")]
	[SerializeField]
	private float addValue;

	public string Group => null;

	public float ActiveDayMult => 0f;

	public float ActivityTimeMult => 0f;

	public float LtvUsdMult => 0f;

	public float AdMult => 0f;

	public float MultiplierMistrust => 0f;

	public float MultiplierCheater => 0f;

	public float AddValue => 0f;
}

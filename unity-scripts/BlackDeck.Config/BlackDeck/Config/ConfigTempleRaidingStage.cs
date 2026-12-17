using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigTempleRaidingStage : IConfigTempleRaidingStage
{
	[FromCsv("%DoorId")]
	[SerializeField]
	private string doorId;

	[FromCsv("FieldWidth")]
	[SerializeField]
	private int fieldWidth;

	[SerializeField]
	[FromCsv("FieldHeight")]
	private int fieldHeight;

	[SerializeField]
	[FromCsv("LootPackage")]
	private string lootPackage;

	[SerializeField]
	[FromCsv("BackgroundColor")]
	private Color backgroundColor;

	public string DoorId => null;

	public Vector2Int FieldSize => default;

	public string LootPackage => null;

	public Color BackgroundColor => default;
}

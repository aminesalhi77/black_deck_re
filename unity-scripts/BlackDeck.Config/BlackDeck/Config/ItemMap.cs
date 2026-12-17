using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class ItemMap
{
	[FromCsv("Item")]
	[JsonProperty("Item")]
	[SerializeField]
	private string Item;

	[FromCsv("Quantity")]
	[JsonProperty("Quantity")]
	[SerializeField]
	private int Quantity;

	[FromCsv("day_1")]
	[JsonProperty("day_1")]
	[SerializeField]
	private int day_1;

	[JsonProperty("day_2")]
	[SerializeField]
	[FromCsv("day_2")]
	private int day_2;

	[FromCsv("day_3")]
	[SerializeField]
	[JsonProperty("day_3")]
	private int day_3;

	[SerializeField]
	[FromCsv("day_4")]
	[JsonProperty("day_4")]
	private int day_4;

	[FromCsv("day_5")]
	[SerializeField]
	[JsonProperty("day_5")]
	private int day_5;

	[FromCsv("day_6")]
	[SerializeField]
	[JsonProperty("day_6")]
	private int day_6;

	[JsonProperty("day_7")]
	[FromCsv("day_7")]
	[SerializeField]
	private int day_7;

	[FromCsv("day_14")]
	[JsonProperty("day_14")]
	[SerializeField]
	private int day_14;

	[JsonProperty("day_30")]
	[SerializeField]
	[FromCsv("day_30")]
	private int day_30;

	[FromCsv("all_time")]
	[JsonProperty("all_time")]
	[SerializeField]
	private int allTime;
}

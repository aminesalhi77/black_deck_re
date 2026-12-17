using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelLetter
{
	[JsonProperty("i")]
	public string id;

	[JsonProperty("t")]
	public LetterType type;

	[JsonProperty("s")]
	public DateTime startTime;

	[JsonProperty("e")]
	public float duration;

	[JsonProperty("l")]
	public List<DataModelItem> lootOverflow;

	[JsonProperty("st")]
	public LetterState state;

	[JsonProperty("n")]
	public bool isNew;

	[JsonConstructor]
	public DataModelLetter()
	{
	}

	public DataModelLetter(string id, LetterType type, LetterState state, DateTime startTime, float duration)
	{
	}

	public DataModelLetter(DataModelLetter sourceLetter, LetterState state, DateTime startTime, List<DataModelItem> loot)
	{
	}
}

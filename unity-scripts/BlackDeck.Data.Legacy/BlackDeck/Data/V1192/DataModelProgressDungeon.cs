using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelProgressDungeon
{
	[JsonProperty("s")]
	public long Start { get; private set; }

	[JsonProperty("e")]
	public long End { get; private set; }

	[JsonProperty("so")]
	public long StartOverride { get; private set; }

	[JsonProperty("eo")]
	public long EndOverride { get; private set; }

	[JsonProperty("l")]
	public List<DataModelProgressDungeonStage> Stages { get; private set; }

	public DataModelProgressDungeon()
	{
	}

	public DataModelProgressDungeon(DateTime start, DateTime end)
	{
	}

	public DataModelProgressDungeon(long start, long end, long startOverride, long endOverride, IEnumerable<DataModelProgressDungeonStage> stages)
	{
	}
}

using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelProgressDungeonStage
{
	[JsonProperty("t")]
	public int Status { get; private set; }

	[JsonProperty("s")]
	public int Starts { get; private set; }

	[JsonProperty("w")]
	public List<int> Wins { get; private set; }

	[JsonConstructor]
	public DataModelProgressDungeonStage()
	{
	}

	public DataModelProgressDungeonStage(int status)
	{
	}

	public DataModelProgressDungeonStage(int status, int starts, IEnumerable<int> wins)
	{
	}
}

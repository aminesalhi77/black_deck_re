using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public class DataModelLiveOps
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards;

	[JsonProperty("i")]
	public DataModelIndexSummon SummonIndex;

	[JsonProperty("s")]
	public LiveOpsStatus Status { get; set; }

	[JsonProperty("p")]
	public int Points { get; set; }

	[JsonProperty("n")]
	public bool IsNew { get; set; }

	[JsonProperty("a")]
	public bool IsAnnounced { get; set; }

	[JsonProperty("c")]
	public bool IsClaimed { get; set; }

	[JsonProperty("p1")]
	public bool IsNeedStartedPopup { get; set; }

	[JsonProperty("p2")]
	public bool IsNeedEndedPopup { get; set; }

	[JsonConstructor]
	public DataModelLiveOps()
	{
	}

	public DataModelLiveOps(DataModelIndexSummon summonIndex)
	{
	}
}

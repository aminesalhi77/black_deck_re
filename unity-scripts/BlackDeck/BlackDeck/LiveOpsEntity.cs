using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class LiveOpsEntity : ILiveOpsEntity
{
	[JsonProperty("PlayFabId")]
	public string playFabId;

	[JsonProperty("Score")]
	public int score;

	[JsonProperty("Rank")]
	public int rank;

	[JsonProperty("Avatar")]
	public string avatar;

	[JsonProperty("Name")]
	public string name;

	[JsonProperty("Position")]
	public int position;

	[JsonProperty("Subscription")]
	public bool subscription;

	[JsonProperty("UpdateTime")]
	public ObscuredLong updateTime;

	string ILiveOpsEntity.Id => null;

	int ILiveOpsEntity.Score => 0;

	int ILiveOpsEntity.Rank => 0;

	string ILiveOpsEntity.Avatar => null;

	string ILiveOpsEntity.Name => null;

	int ILiveOpsEntity.Position => 0;

	bool ILiveOpsEntity.Subscription => false;

	long ILiveOpsEntity.UpdateTime => 0L;
}

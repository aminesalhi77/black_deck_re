using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelBattlePuzzle : DataRootModelBase
{
	[JsonProperty("CompletedLevel")]
	public ObscuredInt CompletedLevel;

	[JsonProperty("IsStartMiniGameComplete")]
	public ObscuredBool IsStartMiniGameComplete;

	[JsonProperty("LastUnlockedBattlePuzzle")]
	public ObscuredInt LastUnlockedBattlePuzzle;

	[JsonIgnore]
	[ProtoMember(1, Name = "CompletedLevel")]
	public int CompletedLevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "IsStartMiniGameComplete")]
	public bool IsStartMiniGameCompleteProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "LastUnlockedBattlePuzzle")]
	[JsonIgnore]
	public int LastUnlockedBattlePuzzleProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}
}

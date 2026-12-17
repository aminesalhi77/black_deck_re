using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelMain : DataRootModelBase
{
	[JsonProperty("Compensations")]
	public List<string> Compensations;

	[JsonProperty("CardUniqCounter")]
	public ObscuredULong CardUniqCounter;

	[JsonProperty("EquipmentUniqCounter")]
	public ObscuredULong EquipmentUniqCounter;

	[JsonProperty("LetterUniqCounter")]
	public ObscuredULong LetterUniqCounter;

	[JsonIgnore]
	[ProtoMember(24, Name = "Compensations")]
	public List<string> CompensationsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(28, Name = "CardUniqCounter")]
	public ulong CardUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(29, Name = "EquipmentUniqCounter")]
	public ulong EquipmentUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(30, Name = "LetterUniqCounter")]
	public ulong LetterUniqCounterProto
	{
		get
		{
			return 0uL;
		}
		set
		{
		}
	}
}

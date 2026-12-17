using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelTimers : DataRootModelBase, IDataModelTimers
{
	[JsonProperty("Timers")]
	public Dictionary<TimersType, ObscuredLong> Timers;

	[JsonProperty("Resources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredLong> Resources;

	[JsonProperty("TemporaryResources")]
	public Dictionary<ConfigEnums.ResourceType, ObscuredLong> TemporaryResources;

	[JsonProperty("TimeShift")]
	public ObscuredLong TimeShift;

	[JsonProperty("CTS")]
	public ObscuredLong CheatTimeShift;

	[JsonProperty("ServerCheatTimeShift")]
	public ObscuredLong ServerCheatTimeShift;

	[JsonIgnore]
	[ProtoMember(1, Name = "Timers")]
	public IDictionary<int, long> TimersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Resources")]
	[JsonIgnore]
	public IDictionary<int, long> ResourcesProto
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
	[ProtoMember(3, Name = "TemporaryResources")]
	public IDictionary<int, long> TemporaryResourcesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "TimeShift")]
	[JsonIgnore]
	public long TimeShiftProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "CheatTimeShift")]
	public long CheatTimeShiftProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "ServerCheatTimeShift")]
	[JsonIgnore]
	public long ServerCheatTimeShiftProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public DateTime GetTimer(TimersType key)
	{
		return default;
	}

	public void SetTimer(TimersType key, DateTime value)
	{
	}

	public DateTime GetResource(ConfigEnums.ResourceType key)
	{
		return default;
	}

	public DateTime GetTempResource(ConfigEnums.ResourceType key)
	{
		return default;
	}

	public IEnumerable<ResourceTimerData> GetAllResourceTimers()
	{
		return null;
	}
}

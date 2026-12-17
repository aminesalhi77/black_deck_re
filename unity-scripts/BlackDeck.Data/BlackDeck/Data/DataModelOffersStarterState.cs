using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOffersStarterState : DataModelBase, IDataStarterState
{
	[JsonIgnore]
	int IDataStarterState.Starter => 0;

	[JsonIgnore]
	int IDataStarterState.StarterAlt => 0;

	[JsonIgnore]
	int IDataStarterState.AddSmall => 0;

	[JsonIgnore]
	int IDataStarterState.AddBig => 0;

	[JsonIgnore]
	int IDataStarterState.MainCycle => 0;

	[JsonProperty("starter")]
	public ObscuredInt starter { get; internal set; }

	[JsonProperty("starter_alt")]
	public ObscuredInt starter_alt { get; internal set; }

	[JsonProperty("add_small")]
	public ObscuredInt add_small { get; internal set; }

	[JsonProperty("add_big")]
	public ObscuredInt add_big { get; internal set; }

	[JsonProperty("mainCycle")]
	public ObscuredInt mainCycle { get; internal set; }

	[ProtoMember(1, Name = "starter")]
	[JsonIgnore]
	public int starterProto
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
	[ProtoMember(2, Name = "starter_alt")]
	public int starter_altProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "add_small")]
	[JsonIgnore]
	public int add_smallProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "add_big")]
	[JsonIgnore]
	public int add_bigProto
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
	[ProtoMember(5, Name = "mainCycle")]
	public int mainCycleProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public DataModelOffersStarterState()
	{
	}

	public DataModelOffersStarterState(int starter, int starter_alt, int add_small, int add_big, int mainCycle)
	{
	}
}

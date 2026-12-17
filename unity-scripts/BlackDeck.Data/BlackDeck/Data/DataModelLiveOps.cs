using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelLiveOps : DataModelBase, IDataModelLiveOps
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards;

	[JsonProperty("i")]
	public DataModelIndexSummon SummonIndex;

	private IConfigLiveOpsEvent? _config;

	[JsonProperty("s")]
	public LiveOpsStatus Status { get; internal set; }

	[JsonProperty("p")]
	public ObscuredInt Points { get; internal set; }

	[JsonProperty("n")]
	public ObscuredBool IsNew { get; internal set; }

	[JsonProperty("a")]
	public ObscuredBool IsAnnounced { get; internal set; }

	[JsonProperty("c")]
	public ObscuredBool IsClaimed { get; internal set; }

	[JsonProperty("pn")]
	public ObscuredInt Position { get; internal set; }

	[JsonProperty("p1")]
	public ObscuredBool IsNeedStartedPopup { get; internal set; }

	[JsonProperty("p2")]
	public ObscuredBool IsNeedEndedPopup { get; internal set; }

	[JsonProperty("t")]
	public ObscuredLong UpdateTime { get; internal set; }

	[JsonProperty("tt")]
	public ObscuredLong TriggeredTime { get; internal set; }

	[JsonProperty("srt")]
	public ObscuredLong ShopRefreshTime { get; internal set; }

	[JsonIgnore]
	LiveOpsStatus IDataModelLiveOps.Status => LiveOpsStatus.None;

	[JsonIgnore]
	public bool IsActiveStatus => false;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelLiveOps.Rewards => null;

	[JsonIgnore]
	int IDataModelLiveOps.Points => 0;

	[JsonIgnore]
	int IDataModelLiveOps.Position => 0;

	[JsonIgnore]
	bool IDataModelLiveOps.IsNew => false;

	[JsonIgnore]
	bool IDataModelLiveOps.IsAnnounced => false;

	[JsonIgnore]
	bool IDataModelLiveOps.IsNeedStartedPopup => false;

	[JsonIgnore]
	bool IDataModelLiveOps.IsNeedEndedPopup => false;

	[JsonIgnore]
	bool IDataModelLiveOps.IsClaimed => false;

	[JsonIgnore]
	long IDataModelLiveOps.UpdateTime => 0L;

	[JsonIgnore]
	long IDataModelLiveOps.TriggeredTime => 0L;

	[JsonIgnore]
	long IDataModelLiveOps.ShopRefreshTime => 0L;

	[ProtoMember(1, Name = "Rewards")]
	[JsonIgnore]
	public List<DataModelItem> RewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "SummonIndex")]
	[JsonIgnore]
	public DataModelIndexSummon SummonIndexProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Status")]
	[JsonIgnore]
	public int StatusProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "Points")]
	[JsonIgnore]
	public int PointsProto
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
	[ProtoMember(5, Name = "IsNew")]
	public bool IsNewProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "IsAnnounced")]
	[JsonIgnore]
	public bool IsAnnouncedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "IsClaimed")]
	[JsonIgnore]
	public bool IsClaimedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "Position")]
	[JsonIgnore]
	public int PositionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "IsNeedStartedPopup")]
	[JsonIgnore]
	public bool IsNeedStartedPopupProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "IsNeedEndedPopup")]
	[JsonIgnore]
	public bool IsNeedEndedPopupProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "UpdateTime")]
	[JsonIgnore]
	public long UpdateTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "TriggeredTime")]
	[JsonIgnore]
	public long TriggeredTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(13, Name = "ShopRefreshTime")]
	[JsonIgnore]
	public long ShopRefreshTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelLiveOps()
	{
	}

	public DataModelLiveOps(DataModelIndexSummon summonIndex)
	{
	}

	public IConfigLiveOpsEvent GetConfig(string liveOpsId)
	{
		return null;
	}
}

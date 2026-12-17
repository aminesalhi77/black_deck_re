using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOfferActive : DataModelOfferBase, IDataOfferActive, IDataOfferBase
{
	[JsonIgnore]
	int IDataOfferActive.BoughtCount => 0;

	[JsonIgnore]
	bool IDataOfferActive.IsBought => false;

	[JsonIgnore]
	public bool IsActive => false;

	[JsonIgnore]
	float IDataOfferActive.Weight => 0f;

	[JsonIgnore]
	DateTime IDataOfferActive.StartTime => default;

	[JsonIgnore]
	DateTime IDataOfferActive.EndTime => default;

	[JsonIgnore]
	bool IDataOfferActive.IsShowPopUp => false;

	[JsonIgnore]
	bool IDataOfferActive.IsCalendarAvailable => false;

	[JsonIgnore]
	bool IDataOfferActive.IsAlerts => false;

	[JsonIgnore]
	bool IDataOfferActive.IsMultiSelected
	{
		[CompilerGenerated]
		get
		{
			return false;
		}
		[CompilerGenerated]
		set
		{
		}
	}

	[JsonIgnore]
	public bool IsTimeLimited => false;

	[JsonProperty("BoughtCount")]
	public ObscuredInt boughtCount { get; internal set; }

	[JsonProperty("Weight")]
	public ObscuredFloat weight { get; internal set; }

	[JsonProperty("StartTime")]
	public ObscuredLong startTime { get; internal set; }

	[JsonProperty("EndTime")]
	public ObscuredLong endTime { get; internal set; }

	[JsonProperty("IsShowPopUp")]
	public ObscuredBool isShowPopUp { get; internal set; }

	[JsonProperty("IsBought")]
	public ObscuredBool isBought { get; internal set; }

	[JsonProperty("IsExpired")]
	public ObscuredBool isExpired { get; internal set; }

	[JsonProperty("IsAvailable")]
	public ObscuredBool isCalendarAvailable { get; internal set; }

	[JsonProperty("IsAlerts")]
	public ObscuredBool isAlerts { get; internal set; }

	[ProtoMember(1, Name = "boughtCount")]
	[JsonIgnore]
	public int boughtCountProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "weight")]
	[JsonIgnore]
	public float weightProto
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "startTime")]
	[JsonIgnore]
	public long startTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "endTime")]
	[JsonIgnore]
	public long endTimeProto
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
	[ProtoMember(5, Name = "isShowPopUp")]
	public bool isShowPopUpProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "isBought")]
	public bool isBoughtProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "isExpired")]
	public bool isExpiredProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "isCalendarAvailable")]
	[JsonIgnore]
	public bool isCalendarAvailableProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "isAlerts")]
	[JsonIgnore]
	public bool isAlertsProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(10, Name = "id")]
	[JsonIgnore]
	public string idProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public DataModelOfferActive()
	{
	}

	public DataModelOfferActive(string id, int boughtCount, float weight, long startTime, long endTime, bool isShowPopUp, bool isBought, bool isExpired, bool isCalendarAvailable, bool isAlerts, List<DataModelItem>? items = null)
	{
	}
}

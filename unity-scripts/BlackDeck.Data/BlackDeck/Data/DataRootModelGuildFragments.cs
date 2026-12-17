using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelGuildFragments : DataRootModelBase, IDataModelGuildFragments
{
	[JsonProperty("fhmi")]
	internal ObscuredString helpMessageId;

	[JsonProperty("fhci")]
	internal ObscuredString helpCardId;

	[JsonProperty("fdt")]
	internal ObscuredLong donateTime;

	[JsonProperty("fht")]
	internal ObscuredLong helpTime;

	[JsonProperty("fhto")]
	internal ObscuredLong helpTimeOut;

	[JsonProperty("fhd")]
	internal Dictionary<string, int> helpDonation;

	[JsonProperty("fohd2")]
	internal Dictionary<string, DataModelGuildDonation> offlineHelpDonation;

	[ProtoMember(1, Name = "helpMessageId")]
	[JsonIgnore]
	public string helpMessageIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "helpCardId")]
	[JsonIgnore]
	public string helpCardIdProto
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
	[ProtoMember(3, Name = "donateTime")]
	public long donateTimeProto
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
	[ProtoMember(4, Name = "helpTime")]
	public long helpTimeProto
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
	[ProtoMember(5, Name = "helpTimeOut")]
	public long helpTimeOutProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "helpDonation")]
	[JsonIgnore]
	public Dictionary<string, int> helpDonationProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "offlineHelpDonation")]
	[JsonIgnore]
	public Dictionary<string, DataModelGuildDonation> offlineHelpDonationProto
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
	bool IDataModelGuildFragments.IsHelpRequestCooldown => false;

	[JsonIgnore]
	bool IDataModelGuildFragments.IsFragmentDonateCooldown => false;

	[JsonIgnore]
	string IDataModelGuildFragments.FragmentHelpMessageId => null;

	[JsonIgnore]
	string IDataModelGuildFragments.FragmentHelpCardId => null;

	[JsonIgnore]
	long IDataModelGuildFragments.FragmentHelpTime => 0L;

	[JsonIgnore]
	long IDataModelGuildFragments.FragmentHelpTimeout => 0L;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelGuildFragments.FragmentHelpDonation => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataModelGuildsDonation> IDataModelGuildFragments.FragmentOfflineHelpDonation => null;
}

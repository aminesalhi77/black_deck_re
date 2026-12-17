using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelShopPack : DataModelBase, IDataModelShopPack
{
	private IConfigShopPack? _config;

	[JsonIgnore]
	internal IConfigShopPack Config => null;

	[JsonIgnore]
	public bool IsCanShow => false;

	[JsonIgnore]
	public bool InCoolDown => false;

	[JsonIgnore]
	string? IDataModelShopPack.Id => null;

	[JsonIgnore]
	int IDataModelShopPack.CountBuys => 0;

	[JsonIgnore]
	public DateTime GetUpdateTime => default;

	[JsonProperty("i")]
	public string? Id { get; set; }

	[JsonProperty("u")]
	public ObscuredLong UpdateTime { get; set; }

	[JsonProperty("c")]
	public ObscuredInt CountBuys { get; set; }

	[JsonProperty("a")]
	public ObscuredBool IsShowAlert { get; set; }

	[ProtoMember(1, Name = "Id")]
	[JsonIgnore]
	public string IdProto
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
	[ProtoMember(2, Name = "UpdateTime")]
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

	[ProtoMember(3, Name = "CountBuys")]
	[JsonIgnore]
	public int CountBuysProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "IsShowAlert")]
	[JsonIgnore]
	public bool IsShowAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsNeedShowAlert()
	{
		return false;
	}

	[JsonConstructor]
	public DataModelShopPack()
	{
	}

	public DataModelShopPack(string id)
	{
	}
}

using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelCardSkin : DataModelBase, IDataModelCardSkin
{
	[JsonProperty("SkinId")]
	private ObscuredString skinId;

	[JsonProperty("Level")]
	private ObscuredInt level;

	[JsonProperty("AttachedCardId")]
	private ObscuredString attachedCardId;

	[JsonProperty("IsSelected")]
	private bool isSelected;

	[JsonIgnore]
	public string SkinId => null;

	[JsonIgnore]
	public int Level => 0;

	[JsonIgnore]
	public string AttachedCardId => null;

	[JsonIgnore]
	public bool IsSelected => false;

	[ProtoMember(1, Name = "SkinId")]
	[JsonIgnore]
	public string SkinIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "Level")]
	[JsonIgnore]
	public int LevelProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "AttachedCardId")]
	[JsonIgnore]
	public string AttachedCardIdProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "IsSelected")]
	[JsonIgnore]
	public bool IsSelectedProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelCardSkin()
	{
	}

	public DataModelCardSkin(string skinId)
	{
	}

	internal void UpgradeLevel()
	{
	}

	internal void SetLevel(int newLevel)
	{
	}

	internal void ResetSkin()
	{
	}

	internal void AttachCard(string cardId)
	{
	}

	internal void Select(bool state)
	{
	}
}

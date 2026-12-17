using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelPlayer : DataRootModelBase
{
	[JsonProperty("Rank")]
	public ObscuredInt Rank;

	[JsonProperty("PlayerID")]
	public string PlayerID;

	[JsonProperty("PlayerName")]
	public string PlayerName;

	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged;

	[JsonProperty("IsAvatarChanged")]
	public bool IsAvatarChanged;

	[JsonProperty("AvatarIndex")]
	public ObscuredInt AvatarIndex;

	[JsonProperty("IsBetaTest")]
	public ObscuredBool IsBetaTest;

	[JsonProperty("JoinVersion")]
	public string JoinVersion;

	[JsonProperty("PlayerIdHistory")]
	public List<string> PlayerIdHistory;

	[JsonProperty("IsNewAvatar")]
	public bool IsNewAvatar;

	[JsonIgnore]
	[ProtoMember(1, Name = "Rank")]
	public int RankProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "PlayerID")]
	[JsonIgnore]
	public string PlayerIDProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "PlayerName")]
	[JsonIgnore]
	public string PlayerNameProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "IsNameChanged")]
	[JsonIgnore]
	public bool IsNameChangedProto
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
	[ProtoMember(5, Name = "IsAvatarChanged")]
	public bool IsAvatarChangedProto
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
	[ProtoMember(6, Name = "AvatarIndex")]
	public int AvatarIndexProto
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
	[ProtoMember(7, Name = "IsBetaTest")]
	public bool IsBetaTestProto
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
	[ProtoMember(8, Name = "PlayerIdHistory")]
	public List<string> PlayerIdHistoryProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(9, Name = "JoinVersion")]
	[JsonIgnore]
	public string JoinVersionProto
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
	[ProtoMember(10, Name = "IsNewAvatar")]
	public bool IsNewAvatarProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}

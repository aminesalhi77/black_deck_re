namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelPlayer : DataRootModelBase
{
	[JsonProperty("Rank")]
	public ObscuredInt Rank; //Field offset: 0x10
	[JsonProperty("PlayerID")]
	public string PlayerID; //Field offset: 0x28
	[JsonProperty("PlayerName")]
	public string PlayerName; //Field offset: 0x30
	[JsonProperty("IsNameChanged")]
	public bool IsNameChanged; //Field offset: 0x38
	[JsonProperty("IsAvatarChanged")]
	public bool IsAvatarChanged; //Field offset: 0x39
	[JsonProperty("AvatarIndex")]
	public ObscuredInt AvatarIndex; //Field offset: 0x3C
	[JsonProperty("IsBetaTest")]
	public ObscuredBool IsBetaTest; //Field offset: 0x50
	[JsonProperty("JoinVersion")]
	public string JoinVersion; //Field offset: 0x60
	[JsonProperty("PlayerIdHistory")]
	public List<String> PlayerIdHistory; //Field offset: 0x68
	[JsonProperty("IsNewAvatar")]
	public bool IsNewAvatar; //Field offset: 0x70

	[JsonIgnore]
	[ProtoMember(6, Name = "AvatarIndex")]
	public int AvatarIndexProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "IsAvatarChanged")]
	public bool IsAvatarChangedProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "IsBetaTest")]
	public bool IsBetaTestProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "IsNameChanged")]
	public bool IsNameChangedProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "IsNewAvatar")]
	public bool IsNewAvatarProto
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "JoinVersion")]
	public string JoinVersionProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "PlayerIdHistory")]
	public List<String> PlayerIdHistoryProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "PlayerID")]
	public string PlayerIDProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "PlayerName")]
	public string PlayerNameProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Rank")]
	public int RankProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataRootModelPlayer() { }

	public int get_AvatarIndexProto() { }

	public bool get_IsAvatarChangedProto() { }

	public bool get_IsBetaTestProto() { }

	public bool get_IsNameChangedProto() { }

	public bool get_IsNewAvatarProto() { }

	public string get_JoinVersionProto() { }

	public List<String> get_PlayerIdHistoryProto() { }

	public string get_PlayerIDProto() { }

	public string get_PlayerNameProto() { }

	public int get_RankProto() { }

	public void set_AvatarIndexProto(int value) { }

	public void set_IsAvatarChangedProto(bool value) { }

	public void set_IsBetaTestProto(bool value) { }

	public void set_IsNameChangedProto(bool value) { }

	public void set_IsNewAvatarProto(bool value) { }

	public void set_JoinVersionProto(string value) { }

	public void set_PlayerIdHistoryProto(List<String> value) { }

	public void set_PlayerIDProto(string value) { }

	public void set_PlayerNameProto(string value) { }

	public void set_RankProto(int value) { }

}


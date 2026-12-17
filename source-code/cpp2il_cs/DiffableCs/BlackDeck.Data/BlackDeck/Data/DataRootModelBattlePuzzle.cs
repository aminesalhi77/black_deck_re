namespace BlackDeck.Data;

[ProtoContract]
public sealed class DataRootModelBattlePuzzle : DataRootModelBase
{
	[JsonProperty("CompletedLevel")]
	public ObscuredInt CompletedLevel; //Field offset: 0x10
	[JsonProperty("IsStartMiniGameComplete")]
	public ObscuredBool IsStartMiniGameComplete; //Field offset: 0x24
	[JsonProperty("LastUnlockedBattlePuzzle")]
	public ObscuredInt LastUnlockedBattlePuzzle; //Field offset: 0x30

	[JsonIgnore]
	[ProtoMember(1, Name = "CompletedLevel")]
	public int CompletedLevelProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "IsStartMiniGameComplete")]
	public bool IsStartMiniGameCompleteProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "LastUnlockedBattlePuzzle")]
	public int LastUnlockedBattlePuzzleProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	public DataRootModelBattlePuzzle() { }

	public int get_CompletedLevelProto() { }

	public bool get_IsStartMiniGameCompleteProto() { }

	public int get_LastUnlockedBattlePuzzleProto() { }

	public void set_CompletedLevelProto(int value) { }

	public void set_IsStartMiniGameCompleteProto(bool value) { }

	public void set_LastUnlockedBattlePuzzleProto(int value) { }

}


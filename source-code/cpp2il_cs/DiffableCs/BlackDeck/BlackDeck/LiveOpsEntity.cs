namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsEntity : ILiveOpsEntity
{
	[JsonProperty("PlayFabId")]
	public string playFabId; //Field offset: 0x10
	[JsonProperty("Score")]
	public int score; //Field offset: 0x18
	[JsonProperty("Rank")]
	public int rank; //Field offset: 0x1C
	[JsonProperty("Avatar")]
	public string avatar; //Field offset: 0x20
	[JsonProperty("Name")]
	public string name; //Field offset: 0x28
	[JsonProperty("Position")]
	public int position; //Field offset: 0x30
	[JsonProperty("Subscription")]
	public bool subscription; //Field offset: 0x34
	[JsonProperty("UpdateTime")]
	public ObscuredLong updateTime; //Field offset: 0x38

	private override string BlackDeck.ILiveOpsEntity.Avatar
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.ILiveOpsEntity.Id
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.ILiveOpsEntity.Name
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.ILiveOpsEntity.Position
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.ILiveOpsEntity.Rank
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.ILiveOpsEntity.Score
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.ILiveOpsEntity.Subscription
	{
		private get { } //Length: 8
	}

	private override long BlackDeck.ILiveOpsEntity.UpdateTime
	{
		private get { } //Length: 52
	}

	public LiveOpsEntity() { }

	private override string BlackDeck.ILiveOpsEntity.get_Avatar() { }

	private override string BlackDeck.ILiveOpsEntity.get_Id() { }

	private override string BlackDeck.ILiveOpsEntity.get_Name() { }

	private override int BlackDeck.ILiveOpsEntity.get_Position() { }

	private override int BlackDeck.ILiveOpsEntity.get_Rank() { }

	private override int BlackDeck.ILiveOpsEntity.get_Score() { }

	private override bool BlackDeck.ILiveOpsEntity.get_Subscription() { }

	private override long BlackDeck.ILiveOpsEntity.get_UpdateTime() { }

}


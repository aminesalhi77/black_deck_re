namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigAdRewardsPlace : IConfigAdRewardsPlace
{
	[FromCsv("%PlaceId")]
	[SerializeField]
	internal string placeId; //Field offset: 0x10
	[FromCsv("Active")]
	[SerializeField]
	internal bool isActive; //Field offset: 0x18
	[FromCsv("VideoCount")]
	[SerializeField]
	internal int videoCount; //Field offset: 0x1C
	[FromCsv("RewardParam")]
	[SerializeField]
	internal int rewardParam; //Field offset: 0x20
	[FromCsv("ExtraParam")]
	[SerializeField]
	internal int extraParam; //Field offset: 0x24

	public override int ExtraParam
	{
		 get { } //Length: 8
	}

	public override bool IsActive
	{
		 get { } //Length: 8
	}

	public override string PlaceId
	{
		 get { } //Length: 8
	}

	public override int RewardParam
	{
		 get { } //Length: 8
	}

	public override int VideoCount
	{
		 get { } //Length: 8
	}

	public ConfigAdRewardsPlace() { }

	public override int get_ExtraParam() { }

	public override bool get_IsActive() { }

	public override string get_PlaceId() { }

	public override int get_RewardParam() { }

	public override int get_VideoCount() { }

}


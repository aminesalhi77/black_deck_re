namespace BlackDeck.Config;

public class AvatarConfig : IAvatarConfig
{
	[SerializeField]
	private int id; //Field offset: 0x10
	[Nullable(1)]
	[SerializeField]
	private SerializableDateTimeUtc unlockTime; //Field offset: 0x18

	public override int Id
	{
		 get { } //Length: 8
	}

	public override DateTime UnlockTime
	{
		 get { } //Length: 28
	}

	public AvatarConfig() { }

	public override int get_Id() { }

	public override DateTime get_UnlockTime() { }

	public override bool IsAvailable(DateTime current) { }

}


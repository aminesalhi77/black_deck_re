namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public sealed class ConfigCardSkin : BaseConfig, IConfigCardSkin
{
	[SerializeField]
	private string skinId; //Field offset: 0x18
	[SerializeField]
	private string cardId; //Field offset: 0x20
	[SerializeField]
	private string spriteId; //Field offset: 0x28
	[SerializeField]
	private int avatarId; //Field offset: 0x30
	[SerializeField]
	private SerializableDateTimeUtc unlockTime; //Field offset: 0x38
	[SerializeField]
	private RarityType rarityType; //Field offset: 0x40
	[SerializeField]
	private List<ConfigCardSkinStatLevel> statLevels; //Field offset: 0x48

	public override int AvatarId
	{
		 get { } //Length: 8
	}

	public override string CardId
	{
		 get { } //Length: 8
	}

	public override RarityType RarityType
	{
		 get { } //Length: 8
	}

	public override string SkinId
	{
		 get { } //Length: 8
	}

	public override string SpriteId
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCardSkinStatLevel> StatLevels
	{
		 get { } //Length: 8
	}

	public override DateTime UnlockTime
	{
		 get { } //Length: 28
	}

	public ConfigCardSkin() { }

	public override int get_AvatarId() { }

	public override string get_CardId() { }

	public override RarityType get_RarityType() { }

	public override string get_SkinId() { }

	public override string get_SpriteId() { }

	public override IReadOnlyList<IConfigCardSkinStatLevel> get_StatLevels() { }

	public override DateTime get_UnlockTime() { }

}


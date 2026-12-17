namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCardSkin
{

	public int AvatarId
	{
		 get { } //Length: 0
	}

	public string CardId
	{
		 get { } //Length: 0
	}

	public RarityType RarityType
	{
		 get { } //Length: 0
	}

	public string SkinId
	{
		 get { } //Length: 0
	}

	public string SpriteId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCardSkinStatLevel> StatLevels
	{
		 get { } //Length: 0
	}

	public DateTime UnlockTime
	{
		 get { } //Length: 0
	}

	public int get_AvatarId() { }

	public string get_CardId() { }

	public RarityType get_RarityType() { }

	public string get_SkinId() { }

	public string get_SpriteId() { }

	public IReadOnlyList<IConfigCardSkinStatLevel> get_StatLevels() { }

	public DateTime get_UnlockTime() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class RarityFilterButtonData
{
	[SerializeField]
	private RarityType rarity; //Field offset: 0x10
	[SerializeField]
	private SwapStateButton button; //Field offset: 0x18

	public SwapStateButton Button
	{
		 get { } //Length: 8
	}

	public RarityType Rarity
	{
		 get { } //Length: 8
	}

	public RarityFilterButtonData() { }

	public SwapStateButton get_Button() { }

	public RarityType get_Rarity() { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarLootItem : LootItem
{
	[Header("MVP")]
	[SerializeField]
	private GameObject mvpPanel; //Field offset: 0x1D0
	[SerializeField]
	private Image mvpBackImage; //Field offset: 0x1D8
	[SerializeField]
	private TMP_Text mvpText; //Field offset: 0x1E0

	public GuildWarLootItem() { }

	public virtual void ResetElement() { }

	public void SetMvpPanel(string text, Sprite backSprite) { }

}


namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LootLinePanel : PoolElement
{
	[SerializeField]
	private RectTransform lootRect; //Field offset: 0x50

	public RectTransform LootRectTransform
	{
		 get { } //Length: 8
	}

	public LootLinePanel() { }

	public RectTransform get_LootRectTransform() { }

}


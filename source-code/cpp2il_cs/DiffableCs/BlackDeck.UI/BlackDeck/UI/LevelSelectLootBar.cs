namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LevelSelectLootBar : PoolElement
{
	[SerializeField]
	private RectTransform textBarRect; //Field offset: 0x50
	[SerializeField]
	private TMP_Text labelText; //Field offset: 0x58
	[SerializeField]
	private RectTransform lootPanel; //Field offset: 0x60
	[SerializeField]
	private HorizontalLayoutGroup layoutGroup; //Field offset: 0x68
	[SerializeField]
	private float minWidth; //Field offset: 0x70
	private readonly List<LevelSelectLoot> _loots; //Field offset: 0x78

	public LevelSelectLootBar() { }

	public LevelSelectLoot AddLoot(Action<LevelSelectLoot> onSetup) { }

	public virtual void ResetElement() { }

	public void SetLabel(string text, Color32 color) { }

	public void SetMaxSize() { }

	public void UpdateSize() { }

}


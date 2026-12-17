namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TowerCheckPointWindow : BaseBattleAutoCloseWindow<TowerRewardWindowData>
{
	[Header("Unique")]
	[SerializeField]
	private RectTransform itemsRoot; //Field offset: 0x148
	[SerializeField]
	private TextMeshProUGUI labelText; //Field offset: 0x150
	[SerializeField]
	private GameObject towerIcon; //Field offset: 0x158
	private readonly List<LootItem> _items; //Field offset: 0x160
	private IFeatureTower _featureTower; //Field offset: 0x168

	public TowerCheckPointWindow() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

}


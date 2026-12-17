namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class TowerRewardWindow : BaseBattleAutoCloseWindow<TowerRewardWindowData>
{
	[Header("Unique")]
	[SerializeField]
	private RectTransform itemsRoot; //Field offset: 0x148
	private readonly List<LootItem> _items; //Field offset: 0x150
	private IFeatureTower _featureTower; //Field offset: 0x158

	public TowerRewardWindow() { }

	public virtual void Hide(bool animated = true) { }

	public virtual void OnCreate() { }

	protected virtual void ResetWindow() { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

}


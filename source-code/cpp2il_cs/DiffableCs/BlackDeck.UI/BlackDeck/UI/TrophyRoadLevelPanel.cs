namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TrophyRoadLevelPanel : PoolElement
{
	[SerializeField]
	private TrophyRoadLevelItem levelItem; //Field offset: 0x50
	[SerializeField]
	private TrophyRoadRewardItem levelRewardItem; //Field offset: 0x58
	[SerializeField]
	private Transform leftSideTransform; //Field offset: 0x60
	[SerializeField]
	private Transform rightSideStateTransform; //Field offset: 0x68
	[SerializeField]
	private RectTransform lineRect; //Field offset: 0x70
	[SerializeField]
	private Vector2 lineOffset; //Field offset: 0x78

	public TrophyRoadLevelPanel() { }

	public virtual void ResetElement() { }

	public void Setup(TrophyRoadDynamicGridController controller) { }

}


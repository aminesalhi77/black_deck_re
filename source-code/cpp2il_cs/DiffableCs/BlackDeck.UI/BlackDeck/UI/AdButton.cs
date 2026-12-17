namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AdButton : LootItem
{
	private const float ChangeAnimationDuration = 0.3; //Field offset: 0x0
	[SerializeField]
	private CanvasGroup animationState; //Field offset: 0x1D0
	[SerializeField]
	private GameObject adSkipTicketLabel; //Field offset: 0x1D8
	[SerializeField]
	private GameObject adRewardLabel; //Field offset: 0x1E0
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1E8
	private IConfigAdRewardsBattleRewardLoot _adRewardLoot; //Field offset: 0x1F0
	private bool _isActive; //Field offset: 0x1F8
	private SourceData _source; //Field offset: 0x200
	private IDataModelItem _reward; //Field offset: 0x210

	public AdButton() { }

	public virtual void OnCreate() { }

	public void OnTap() { }

	private void ProgressChangeAnimation() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigAdRewardsBattleRewardLoot adRewardLoot, int seed, SourceData source, bool isChangeState) { }

	public virtual void ShowInfo(CardInfoPage page = -1) { }

	public void StartChangeAnimation() { }

}


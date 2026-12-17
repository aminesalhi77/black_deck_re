namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ClaimRewardsPopUp : BaseWindow
{
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0x118
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x128
	[SerializeField]
	private Transform claimButtonTransform; //Field offset: 0x130
	private IReadOnlyList<IDataModelItem> _items; //Field offset: 0x138
	private readonly List<LootItem> _rewards; //Field offset: 0x140
	private Action _claimedCallback; //Field offset: 0x148
	private IFeatureResources _featureResources; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public ClaimRewardsPopUp() { }

	public virtual WindowType get_WindowType() { }

	public void OnClaimTap() { }

	protected virtual void OnClose() { }

	public virtual void OnCreate() { }

	protected virtual void ResetWindow() { }

	public void Setup(IReadOnlyList<IDataModelItem> items, string title, Action claimedCallback = null) { }

}


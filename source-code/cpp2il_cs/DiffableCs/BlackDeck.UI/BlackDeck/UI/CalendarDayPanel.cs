namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CalendarDayPanel : BaseOfferPanel
{
	[SerializeField]
	private Transform rewardsRoot; //Field offset: 0xB8
	[SerializeField]
	private GameObject claimState; //Field offset: 0xC0
	[SerializeField]
	private GameObject dayState; //Field offset: 0xC8
	[SerializeField]
	private TMP_Text dayText; //Field offset: 0xD0
	private readonly DisabledState _disabledState; //Field offset: 0xD8
	private readonly List<CalendarOfferItem> _rewards; //Field offset: 0xE0
	private bool _isClaim; //Field offset: 0xE8
	private UniTask _buyOffer; //Field offset: 0xF0

	public bool IsClaim
	{
		 get { } //Length: 8
	}

	public CalendarDayPanel() { }

	public bool get_IsClaim() { }

	public void OnClaimTap() { }

	public virtual void ResetElement() { }

	public void SetDay(int dayIndex, bool isClaimState) { }

	public virtual void Setup(IDataOfferActive progress, SourceType source) { }

}


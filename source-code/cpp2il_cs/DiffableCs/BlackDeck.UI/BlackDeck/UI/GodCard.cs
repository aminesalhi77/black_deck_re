namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodCard : CardUI
{
	[CompilerGenerated]
	private Action<CardDisabledState> OnDisabledState; //Field offset: 0x278
	[SerializeField]
	private Transform cardTransform; //Field offset: 0x280
	[SerializeField]
	private GameObject godsStarsState; //Field offset: 0x288
	[SerializeField]
	private GameObject imageState; //Field offset: 0x290
	[SerializeField]
	private GameObject shadowState; //Field offset: 0x298
	[SerializeField]
	private GameObject altarState; //Field offset: 0x2A0
	[SerializeField]
	private GameObject levelState; //Field offset: 0x2A8
	[SerializeField]
	private GameObject healthState; //Field offset: 0x2B0
	[SerializeField]
	private GameObject godEmptyState; //Field offset: 0x2B8
	[SerializeField]
	private GameObject altarEmptyState; //Field offset: 0x2C0
	[SerializeField]
	private GameObject godEmptyDisableState; //Field offset: 0x2C8
	[SerializeField]
	private GameObject altarEmptyDisableState; //Field offset: 0x2D0
	[SerializeField]
	private GodStars stars; //Field offset: 0x2D8
	[SerializeField]
	private TMP_Text godsLevelText; //Field offset: 0x2E0
	[SerializeField]
	private TMP_Text notCollectedText; //Field offset: 0x2E8
	[SerializeField]
	private AltarCardState altarCardState; //Field offset: 0x2F0
	[SerializeField]
	private GodCardState godCardState; //Field offset: 0x2F8
	[SerializeField]
	[Space]
	private GameObject levelUpNotification; //Field offset: 0x300
	[SerializeField]
	private GameObject promoteNotification; //Field offset: 0x308
	private IFeatureGods _featureGods; //Field offset: 0x310
	private bool _isGodsCardInfoState; //Field offset: 0x318
	private bool _isAltarSlot; //Field offset: 0x319
	private readonly DisabledState _disabledState; //Field offset: 0x320

	public event Action<CardDisabledState> OnDisabledState
	{
		[CompilerGenerated]
		 add { } //Length: 180
		[CompilerGenerated]
		 remove { } //Length: 180
	}

	public GodCard() { }

	[CompilerGenerated]
	public void add_OnDisabledState(Action<CardDisabledState> value) { }

	protected virtual void DisabledStateSetActive(bool isActive) { }

	public virtual void OnCreate() { }

	[CompilerGenerated]
	public void remove_OnDisabledState(Action<CardDisabledState> value) { }

	public virtual void ResetElement() { }

	public void SetAltarSlot() { }

	protected virtual void SetCardSprite(string id) { }

	public virtual void SetDisabledState(CardDisabledState state) { }

	public void SetGodsBattleResult() { }

	public void SetGodsBigCardInfoState() { }

	public void SetGodsCardInfoState() { }

	public void SetGodsSimple() { }

	public virtual void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false) { }

	private void SetupNotifications(bool isDisabled = false) { }

	protected virtual void UpdateDataDeckCard() { }

}


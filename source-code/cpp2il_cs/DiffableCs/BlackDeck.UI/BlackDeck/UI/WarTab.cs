namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class WarTab : BaseElement
{
	private const string LocKey = "Info.Guilds.GuildWar.GuildWarsWindow."; //Field offset: 0x0
	[SerializeField]
	private GameObject frameState; //Field offset: 0x30
	[SerializeField]
	private GameObject activeState; //Field offset: 0x38
	[SerializeField]
	private GameObject todayBgState; //Field offset: 0x40
	[SerializeField]
	private GameObject todayState; //Field offset: 0x48
	[SerializeField]
	private GameObject todayBattleState; //Field offset: 0x50
	[SerializeField]
	private GameObject waitState; //Field offset: 0x58
	[SerializeField]
	private GameObject missedState; //Field offset: 0x60
	[SerializeField]
	private GameObject lockedState; //Field offset: 0x68
	[SerializeField]
	private GameObject winState; //Field offset: 0x70
	[SerializeField]
	private GameObject lossState; //Field offset: 0x78
	[SerializeField]
	private GameObject drawState; //Field offset: 0x80
	[SerializeField]
	private Image frame; //Field offset: 0x88
	[SerializeField]
	private List<TMP_Text> titleTexts; //Field offset: 0x90
	[SerializeField]
	private List<Image> icons; //Field offset: 0x98
	[SerializeField]
	private Sprite normalSprite; //Field offset: 0xA0
	[SerializeField]
	private Sprite disabledSprite; //Field offset: 0xA8
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xB0
	private IFeatureGuilds _featureGuilds; //Field offset: 0xB8
	private GuildWarDay _day; //Field offset: 0xC0
	private bool _isWar; //Field offset: 0xC8
	private bool _isEmptyWar; //Field offset: 0xC9
	private bool _isWait; //Field offset: 0xCA
	private bool _isToday; //Field offset: 0xCB
	private bool _isPrevious; //Field offset: 0xCC
	private bool _isRewardState; //Field offset: 0xCD
	private bool _isNormalSpriteNotNull; //Field offset: 0xCE
	private bool _isPreviousWeekLock; //Field offset: 0xCF
	[Nullable(0)]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"myGuildScore", "enemyGuildScore"})]
	private ValueTuple<Int32, Int32> _points; //Field offset: 0xD0

	public GuildWarDay Day
	{
		 get { } //Length: 8
	}

	public bool IsEmptyWar
	{
		 get { } //Length: 8
	}

	public bool IsPrevious
	{
		 get { } //Length: 8
	}

	public bool IsPreviousWeekLock
	{
		 get { } //Length: 8
	}

	public bool IsRewardState
	{
		 get { } //Length: 8
	}

	public bool IsSelectable
	{
		 get { } //Length: 132
	}

	public bool IsToday
	{
		 get { } //Length: 8
	}

	public bool IsWait
	{
		 get { } //Length: 8
	}

	public bool IsWar
	{
		 get { } //Length: 8
	}

	[Nullable(0)]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"myGuildScore", "enemyGuildScore"})]
	public ValueTuple<Int32, Int32> Points
	{
		[NullableContext(0)]
		 get { } //Length: 8
	}

	public WarTab() { }

	public GuildWarDay get_Day() { }

	public bool get_IsEmptyWar() { }

	public bool get_IsPrevious() { }

	public bool get_IsPreviousWeekLock() { }

	public bool get_IsRewardState() { }

	public bool get_IsSelectable() { }

	public bool get_IsToday() { }

	public bool get_IsWait() { }

	public bool get_IsWar() { }

	[NullableContext(0)]
	public ValueTuple<Int32, Int32> get_Points() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void SetSelectTab(bool isSelect) { }

	public void Setup(GuildWarDay day, bool isToday, bool isWait, bool isPrevious) { }

	private void ShowInfoPopUp(string key) { }

	public void ShowWarning() { }

}


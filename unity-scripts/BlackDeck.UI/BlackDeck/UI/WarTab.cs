using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class WarTab : BaseElement
{
	[SerializeField]
	private GameObject frameState;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private GameObject todayBgState;

	[SerializeField]
	private GameObject todayState;

	[SerializeField]
	private GameObject todayBattleState;

	[SerializeField]
	private GameObject waitState;

	[SerializeField]
	private GameObject missedState;

	[SerializeField]
	private GameObject lockedState;

	[SerializeField]
	private GameObject winState;

	[SerializeField]
	private GameObject lossState;

	[SerializeField]
	private GameObject drawState;

	[SerializeField]
	private Image frame;

	[SerializeField]
	private List<TMP_Text> titleTexts;

	[SerializeField]
	private List<Image> icons;

	[SerializeField]
	private Sprite normalSprite;

	[SerializeField]
	private Sprite disabledSprite;

	private const string LocKey = "Info.Guilds.GuildWar.GuildWarsWindow.";

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureGuilds _featureGuilds;

	private GuildWarDay _day;

	private bool _isWar;

	private bool _isEmptyWar;

	private bool _isWait;

	private bool _isToday;

	private bool _isPrevious;

	private bool _isRewardState;

	private bool _isNormalSpriteNotNull;

	private bool _isPreviousWeekLock;

	private (int myGuildScore, int enemyGuildScore) _points;

	public GuildWarDay Day => null;

	public bool IsWar => false;

	public bool IsEmptyWar => false;

	public bool IsWait => false;

	public bool IsToday => false;

	public bool IsPrevious => false;

	public bool IsRewardState => false;

	public bool IsPreviousWeekLock => false;

	public (int myGuildScore, int enemyGuildScore) Points => default;

	public bool IsSelectable => false;

	public override void OnCreate()
	{
	}

	public void Setup(GuildWarDay day, bool isToday, bool isWait, bool isPrevious)
	{
	}

	public void SetSelectTab(bool isSelect)
	{
	}

	public void ShowWarning()
	{
	}

	public override void ResetElement()
	{
	}

	private void ShowInfoPopUp(string key)
	{
	}
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MainMenuWindowButtons : BaseElement
{
	[SerializeField]
	private RectTransform cache;

	[Space]
	[SerializeField]
	private Material grayScale;

	[Space]
	[SerializeField]
	private Color greyColor;

	[SerializeField]
	private Color whiteColor;

	[SerializeField]
	[Space]
	private SubscribeButton subscribeButton;

	[SerializeField]
	private XPBoostMapButton xpBoostButton;

	[Space]
	[SerializeField]
	private List<Sprite> buttonBackgroundBlue;

	[SerializeField]
	private List<Sprite> buttonBackgroundYellow;

	[SerializeField]
	private List<Sprite> buttonBackgroundViolet;

	[SerializeField]
	private List<Sprite> buttonBackgroundGrey;

	[SerializeField]
	private List<Sprite> buttonBackgroundOrange;

	[SerializeField]
	private List<Sprite> buttonBackgroundBurgundy;

	[SerializeField]
	[Space]
	private RectTransform campaignRect;

	[SerializeField]
	private TMP_Text campaignLabel;

	[Space]
	[SerializeField]
	private RectTransform arenaRect;

	[SerializeField]
	private SpriteAnimation arenaPossibleLoot;

	[SerializeField]
	private GameObject arenaAlert;

	[SerializeField]
	private TMP_Text arenaLabel;

	[SerializeField]
	private TMP_Text arenaLock;

	[SerializeField]
	private Image arenaIcon;

	[SerializeField]
	private List<Image> arenaBackground;

	[Space]
	[SerializeField]
	private RectTransform dungeonsRect;

	[SerializeField]
	private SpriteAnimation dungeonsPossibleLoot;

	[SerializeField]
	private TMP_Text dungeonsLabel;

	[SerializeField]
	private TMP_Text dungeonsLock;

	[SerializeField]
	private Image dungeonsIcon;

	[SerializeField]
	private List<Image> dungeonsBackground;

	[Space]
	[SerializeField]
	private RectTransform guildsRect;

	[SerializeField]
	private TMP_Text guildsLabel;

	[SerializeField]
	private TMP_Text guildsLock;

	[SerializeField]
	private Image guildsIcon;

	[SerializeField]
	private List<Image> guildsBackground;

	[SerializeField]
	private ChatMessagePanel guildChatMessagePanel;

	[Space]
	[SerializeField]
	private RectTransform townHallRect;

	[SerializeField]
	private TMP_Text townHallLabel;

	[SerializeField]
	private TMP_Text townHallLock;

	[SerializeField]
	private Image townHallIcon;

	[SerializeField]
	private List<Image> townHallBackground;

	[Space]
	[SerializeField]
	private RectTransform gemMineRect;

	[SerializeField]
	private TMP_Text gemMineLabel;

	[SerializeField]
	private TMP_Text gemMineLock;

	[SerializeField]
	private Image gemMineIcon;

	[SerializeField]
	private GameObject gemMineCollectState;

	[SerializeField]
	private TMP_Text gemMineCollectText;

	[SerializeField]
	private List<Image> gemMineBackground;

	[SerializeField]
	[Space]
	private RectTransform forgeRect;

	[SerializeField]
	private TMP_Text forgeLabel;

	[SerializeField]
	private TMP_Text forgeLock;

	[SerializeField]
	private Image forgeIcon;

	[SerializeField]
	private List<Image> forgeBackground;

	[Space]
	[SerializeField]
	private RectTransform sparringPitRect;

	[SerializeField]
	private TMP_Text sparringPitLabel;

	[SerializeField]
	private TMP_Text sparringPitLock;

	[SerializeField]
	private Image sparringPitIcon;

	[SerializeField]
	private List<Image> sparringPitBackground;

	[Space]
	[SerializeField]
	private RectTransform marketRect;

	[SerializeField]
	private TMP_Text marketLabel;

	[SerializeField]
	private TMP_Text marketLock;

	[SerializeField]
	private Image marketIcon;

	[SerializeField]
	private List<Image> marketBackground;

	[Space]
	[SerializeField]
	private TMP_Text deckManagerLabel;

	[SerializeField]
	private TMP_Text summonLabel;

	[SerializeField]
	private TMP_Text questsLabel;

	[SerializeField]
	private TMP_Text challengesLabel;

	[SerializeField]
	private TMP_Text shopLabel;

	[SerializeField]
	private TMP_Text eventsLabel;

	[SerializeField]
	[Space]
	private RectTransform questsRect;

	[SerializeField]
	private GameObject questsAlert;

	[SerializeField]
	private Image questsIcon;

	[Space]
	[SerializeField]
	private RectTransform challengesRect;

	[SerializeField]
	private GameObject challengesAlert;

	[SerializeField]
	private Image challengesIcon;

	[Space]
	[SerializeField]
	private RectTransform codexMainRect;

	[SerializeField]
	private RectTransform codexRect;

	[SerializeField]
	private GameObject codexAlert;

	[SerializeField]
	private Image codexIcon;

	[SerializeField]
	private GameObject codexGemAlert;

	[SerializeField]
	private ScaleAnim codexGemScaleAnim;

	[Space]
	[SerializeField]
	private RectTransform wheelOfFortuneRect;

	[SerializeField]
	private GameObject wheelOfFortuneAlert;

	[Space]
	[SerializeField]
	private RectTransform activityRewardsMainRect;

	[Space]
	[SerializeField]
	private RightMenuPanel rightMenuPanel;

	[SerializeField]
	private SummonLiveOpsAlert summonLiveOpsAlert;

	[Space]
	[SerializeField]
	private RectTransform eventsRect;

	[SerializeField]
	private Image eventsIcon;

	[SerializeField]
	private LiveOpsButton liveOpsButton;

	[SerializeField]
	[Space]
	private RectTransform offwallRect;

	[SerializeField]
	[Space]
	private BattlePassWidget battlePassWidget;

	[Space]
	[SerializeField]
	private GameObject godsTestFightsState;

	[SerializeField]
	private GameObject testBattleButtonsState;

	private const string CampaignKey = "CampaignBTN";

	private const string ArenaKey = "ArenaBTN";

	private const string DungeonsKey = "DungeonsBTN";

	private const string GuildsKey = "GuildsBTN";

	private const string TownHallKey = "TownHallBTN";

	private const string GemMineKey = "GemMineBTN";

	private const string ForgeKey = "ForgeBTN";

	private const string SparringPitKey = "SparringPitBTN";

	private const string MarketKey = "MarketBTN";

	private const string CodexKey = "CodexBTN";

	private IFeatureGemMine _featureGemMine;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureCodex _featureCodex;

	private IFeatureGods _featureGods;

	private IFeatureTimer _featureTimer;

	private IFeaturePlayer _featurePlayer;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildChat _featureGuildChat;

	private IFeatureSummon _featureSummon;

	private IFeatureRank _featureRank;

	private int _lastRank;

	private bool _needToUpdate;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnPlayerRankChangedHandler(int rank)
	{
	}

	private void UpdateState()
	{
	}

	private void UpdateStateOfferwall()
	{
	}

	private void UpdateStateArena()
	{
	}

	private void UpdateStateDungeons()
	{
	}

	private void UpdateStateGuilds()
	{
	}

	private void UpdateStateTownHall()
	{
	}

	private void UpdateStateGemMine()
	{
	}

	private void UpdateStateForge()
	{
	}

	private void UpdateStateSparringPit()
	{
	}

	private void UpdateStateMarket()
	{
	}

	private void UpdateStateCodex()
	{
	}

	private void UpdateGodsAlert()
	{
	}

	private void UpdateStateActivityRewards()
	{
	}

	private void SetState(bool state, Graphic icon, Graphic label, Component lockAt, IReadOnlyList<Image> background = null, IReadOnlyList<Sprite> spritesActive = null, IReadOnlyList<Sprite> spritesDisable = null)
	{
	}

	private void UpdateStateUpdateQuests()
	{
	}

	private void UpdateStateUpdateChallenges()
	{
	}

	private void SetState(bool state, Image icon, TMP_Text label)
	{
	}

	private void UpdateEvents()
	{
	}

	private void OnLiveOpsStatusChanged(string id)
	{
	}

	private void OnPlayerIsBannedChanged()
	{
	}

	private void ShowInfo(RectTransform rect, string id, IRankLock lockConfig)
	{
	}

	public void OnClickCampaign()
	{
	}

	public void OnClickArena()
	{
	}

	public void OnClickDungeons()
	{
	}

	public void OnClickGuilds()
	{
	}

	public void OnClickTownHall()
	{
	}

	public void OnClickGemMine()
	{
	}

	public void OnGemMineCollectTap()
	{
	}

	public void OnClickForge()
	{
	}

	public void OnClickSparringPit()
	{
	}

	public void OnClickMarket()
	{
	}

	public void OnClickCodexButton()
	{
	}

	public void OnClickSettingsButton()
	{
	}

	public void OnClickDeckManager()
	{
	}

	public void OnClickSummon()
	{
	}

	public void OnClickQuest()
	{
	}

	public void OnMissionsClick()
	{
	}

	public void OnClickChallenges()
	{
	}

	public void OnClickShop()
	{
	}

	public void OnClickEvents()
	{
	}

	public void OnClickGods(int index)
	{
	}
}

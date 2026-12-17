using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardUIFields : BaseElement
{
	[Header("UI")]
	[SerializeField]
	[Space]
	private AttackTypeIcon attackTypeIcon;

	[SerializeField]
	private DownloadImage patternIcon;

	[SerializeField]
	[Space]
	private DownloadImage cageImage;

	[SerializeField]
	[Space]
	private GameObject bossLabel;

	[SerializeField]
	private GameObject dungeonBossLabel;

	[SerializeField]
	[Space]
	private GameObject leaderFrameObject;

	[SerializeField]
	private PanelCardRarity leaderFrame;

	[Space]
	[SerializeField]
	private CanvasGroup lightBorderCanvasGroup;

	[SerializeField]
	private RectTransform lightBorderRect;

	[SerializeField]
	private Image lightBorderImage;

	[Space]
	[SerializeField]
	private CanvasGroup cardCanvas;

	[SerializeField]
	private CanvasGroup blockCanvas;

	[SerializeField]
	private CanvasGroup dungeonBossShadowCanvas;

	[SerializeField]
	private GameObject blockNormalState;

	[SerializeField]
	private GameObject blockFrameState;

	[SerializeField]
	private CanvasGroup blockInBattleCanvas;

	[SerializeField]
	private RectTransform blockInBattleIcon;

	[Space]
	[SerializeField]
	private CanvasGroup infoPanelCanvas;

	[Space]
	[SerializeField]
	private CardHpBar cardHpBar;

	[Space]
	[SerializeField]
	private CanvasGroup shield;

	[SerializeField]
	[Space]
	private GameObject abilitiesIconBar;

	[SerializeField]
	private BattleCardUIAbilityIcon[] abilityIcons;

	[Header("Effects")]
	[Space]
	[SerializeField]
	private GameObject cardEffect;

	[SerializeField]
	private TMP_Text effectLabel;

	[Space]
	[SerializeField]
	private BattleCardUIDeflectEffect[] cardUIDeflectEffects;

	[SerializeField]
	private BattleCardUIDaggerEffect cardUIDaggerEffect;

	[Space]
	[SerializeField]
	private AdResurrectEffect adResurrect;

	[SerializeField]
	private Image adResurrectProgress;

	[Space]
	[SerializeField]
	private GameObject phaseOutEffect;

	[SerializeField]
	private TextMeshProUGUI phaseOutCounterText;

	[Space]
	[SerializeField]
	private GameObject godPhaseOutEffect;

	[SerializeField]
	private TextMeshProUGUI godPhaseOutCounterText;

	public AttackTypeIcon AttackTypeIcon => null;

	public DownloadImage PatternIcon => null;

	public DownloadImage CageImage => null;

	public GameObject BossLabel => null;

	public GameObject DungeonBossLabel => null;

	public GameObject LeaderFrameObject => null;

	public PanelCardRarity LeaderFrame => null;

	public CanvasGroup LightBorderCanvasGroup => null;

	public RectTransform LightBorderRect => null;

	public Image LightBorderImage => null;

	public CanvasGroup CardCanvas => null;

	public CanvasGroup BlockCanvas => null;

	public CanvasGroup DungeonBossShadowCanvas => null;

	public CanvasGroup BlockInBattleCanvas => null;

	public RectTransform BlockInBattleIcon => null;

	public CanvasGroup InfoPanelCanvas => null;

	public CardHpBar CardHpBar => null;

	public CanvasGroup Shield => null;

	public GameObject AbilitiesIconBar => null;

	public IReadOnlyList<BattleCardUIAbilityIcon> AbilityIcons => null;

	public GameObject CardEffect => null;

	public TMP_Text EffectLabel => null;

	public AdResurrectEffect AdResurrect => null;

	public Image AdResurrectProgress => null;

	public GameObject PhaseOutEffect => null;

	public TextMeshProUGUI PhaseOutCounterText => null;

	public GameObject GodPhaseOutEffect => null;

	public TextMeshProUGUI GodPhaseOutCounterText => null;

	public BattleCardUIDeflectEffect GetCardUIDeflectEffectByType(BattleCardUIDeflectEffectType type)
	{
		return null;
	}

	public void StartDaggerSwing(ConfigEnums.BattleTeamType selfTeamType, RectTransform rect)
	{
	}

	public void StopDaggerSwing()
	{
	}

	public void SetLeaderFrame(bool isLeader)
	{
	}

	public override void ResetElement()
	{
	}
}

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleWindowFields : MonoBehaviour, IBattleWindowFields
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowLuckAnimation_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleWindowFields _003C_003E4__this;

		public ConfigEnums.BattleTeamType teamType;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CStartZoomAnimationAsync_003Ed__159 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public BattleWindowFields _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	[Header("Base")]
	private RectTransform mainRect;

	[Header("Background")]
	[SerializeField]
	private DownloadImage background;

	[SerializeField]
	[Space]
	private CanvasGroup enemyFade;

	[SerializeField]
	private CanvasGroup allyFade;

	[SerializeField]
	[Header("Deck positions")]
	private RectTransform enemiesDeckPosition;

	[SerializeField]
	private RectTransform alliesDeckPosition;

	[SerializeField]
	[Header("Deck card count")]
	private TextMeshProUGUI enemiesDeckCountText;

	[SerializeField]
	private TextMeshProUGUI alliesDeckCountText;

	[SerializeField]
	[Header("Cards positions")]
	private List<RectTransformArray> enemiesCardsPosition;

	[SerializeField]
	private List<RectTransformArray> alliesCardsPosition;

	[Space]
	[SerializeField]
	private CanvasGroup enemiesCardsPositionCanvasGroup;

	[SerializeField]
	private CanvasGroup alliesCardsPositionCanvasGroup;

	[SerializeField]
	[Header("Tex bar")]
	private TextMeshProUGUI barText;

	[SerializeField]
	[Header("FX")]
	private RectTransform transformCardAllies;

	[SerializeField]
	private RectTransform transformCardEnemies;

	[Space]
	[SerializeField]
	private RectTransform fxTransformCard;

	[Space]
	[SerializeField]
	private RectTransform fxTransformDefault;

	[SerializeField]
	private RectTransform fxTransformOverhead;

	[Space]
	[SerializeField]
	private RectTransform arrowTransformDefault;

	[SerializeField]
	private RectTransform arrowTransformOverhead;

	[Space]
	[SerializeField]
	private RectTransform damageEffectTransform;

	[Space]
	[SerializeField]
	private BattleLuckFxController battleLuckFxController;

	[SerializeField]
	[Header("Buttons")]
	private CanvasGroup leaveCanvas;

	[SerializeField]
	[Space]
	private GameObject mainButtons;

	[SerializeField]
	[Space]
	private RectTransform autoplay;

	[SerializeField]
	private Image autoplayImage;

	[SerializeField]
	private CanvasGroup autoplayCanvas;

	[SerializeField]
	private CanvasGroup autoplayLight;

	[SerializeField]
	private GameObject autoplayStateEnable;

	[SerializeField]
	private GameObject autoplayStateDisable;

	[Space]
	[SerializeField]
	private RectTransform x2;

	[SerializeField]
	private Image x2Image;

	[SerializeField]
	private TextMeshProUGUI x2Text;

	[SerializeField]
	private CanvasGroup x2Canvas;

	[SerializeField]
	private CanvasGroup x2Light;

	[Space]
	[SerializeField]
	private Sprite activeSprite;

	[SerializeField]
	private Sprite defaultSprite;

	[SerializeField]
	[Space]
	private BattleRedealCardsUI redealCardsUI;

	[Header("Base")]
	[SerializeField]
	private GameObject enemyDeck;

	[SerializeField]
	[Header("Tower")]
	private GameObject towerBarObject;

	[SerializeField]
	private TowerBattleBarUI towerBarUI;

	[SerializeField]
	[Space]
	private GameObject towerBattleCheckpointObject;

	[SerializeField]
	private TowerBattleCheckpointUI towerBattleCheckpointUI;

	[SerializeField]
	[Header("Arena")]
	private GameObject enemyPanelObject;

	[SerializeField]
	private CanvasGroup enemyPanelCanvas;

	[SerializeField]
	private LeaderboardRankPanel enemyPanel;

	[Header("Debug")]
	[SerializeField]
	private BattleWindowDebug debugPanel;

	[SerializeField]
	[Header("Gods")]
	private RectTransform enemyAltarRect;

	[SerializeField]
	private RectTransform allyAltarRect;

	[SerializeField]
	private AltarHPProgressPanel enemyHPProgressPanel;

	[SerializeField]
	private AltarHPProgressPanel allyHPProgressPanel;

	[SerializeField]
	[Header("Guild Boss")]
	private RectTransform guildBossRect;

	[SerializeField]
	private GuildBossProgressChests guildBossProgressChests;

	[SerializeField]
	private RectTransform rectContent;

	private readonly Vector3[] _transformCorners;

	private Sequence _zoomTween;

	public RectTransform MainRect => null;

	public DownloadImage Background => null;

	public CanvasGroup EnemyFade => null;

	public CanvasGroup AllyFade => null;

	public RectTransform EnemiesDeckPosition => null;

	public RectTransform AlliesDeckPosition => null;

	public TextMeshProUGUI EnemiesDeckCountText => null;

	public TextMeshProUGUI AlliesDeckCountText => null;

	public IReadOnlyList<IRectTransformArray> EnemiesCardsPosition => null;

	public IReadOnlyList<IRectTransformArray> AlliesCardsPosition => null;

	public CanvasGroup EnemiesCardsPositionCanvasGroup => null;

	public CanvasGroup AlliesCardsPositionCanvasGroup => null;

	public RectTransform FXTransformCard => null;

	public RectTransform FXTransformDefault => null;

	public RectTransform FXTransformOverhead => null;

	public RectTransform ArrowTransformDefault => null;

	public RectTransform ArrowTransformOverhead => null;

	public RectTransform DamageEffectTransform => null;

	public RectTransform Autoplay => null;

	public Image AutoplayImage => null;

	public CanvasGroup AutoplayCanvas => null;

	public CanvasGroup AutoplayLight => null;

	public RectTransform X2 => null;

	public Image X2Image => null;

	public TextMeshProUGUI X2Text => null;

	public CanvasGroup X2Canvas => null;

	public CanvasGroup X2Light => null;

	public Sprite ActiveSprite => null;

	public Sprite DefaultSprite => null;

	public BattleRedealCardsUI RedealCardsUI => null;

	public GameObject EnemyDeck => null;

	public GameObject TowerBarObject => null;

	public ITowerBattleBarUI TowerBarUI => null;

	public ITowerBattleCheckpointUI TowerBattleCheckpointUI => null;

	public GameObject EnemyPanelObject => null;

	public CanvasGroup EnemyPanelCanvas => null;

	public LeaderboardRankPanel EnemyPanel => null;

	public BattleWindowDebug DebugPanel => null;

	public RectTransform EnemyAltarRect => null;

	public RectTransform AllyAltarRect => null;

	public RectTransform GuildBossRect => null;

	public void OnCreate()
	{
	}

	public void ResetElement()
	{
	}

	public RectTransform DeckPosition(ConfigEnums.BattleTeamType teamType)
	{
		return null;
	}

	public void SetBarText(string text)
	{
	}

	[AsyncStateMachine(typeof(_003CShowLuckAnimation_003Ed__50))]
	public UniTask ShowLuckAnimation(ConfigEnums.BattleTeamType teamType, CancellationToken token)
	{
		return default;
	}

	public void ResetLuckAnimation()
	{
	}

	public RectTransform TransformCard(ConfigEnums.BattleTeamType teamType)
	{
		return null;
	}

	public RectTransform FXTransform(ConfigEnums.CardOrderEffectsType order)
	{
		return null;
	}

	public void HideRedealButton()
	{
	}

	public void SetStateLeaveButtonCanvas(bool state)
	{
	}

	public void SetStateMainButtons(bool state)
	{
	}

	public void SetAutoplayButton(bool state)
	{
	}

	public void SetBattleSpeedText(int speed)
	{
	}

	public void SetEnemyAltarHp(int value, int maxValue)
	{
	}

	public void SetAllyAltarHp(int value, int maxValue)
	{
	}

	public void UpdateEnemyAltarHp(int value, int maxValue)
	{
	}

	public void UpdateAllyAltarHp(int value, int maxValue)
	{
	}

	public void SetupEnemyInfo(NetworkUserInfo userInfo, NetworkGuildInfo guildInfo)
	{
	}

	public void EnableEnemyPanel(bool isEnable)
	{
	}

	private void ResetGods()
	{
	}

	public void StartZoomAnimation()
	{
	}

	[AsyncStateMachine(typeof(_003CStartZoomAnimationAsync_003Ed__159))]
	private UniTask StartZoomAnimationAsync(CancellationToken token)
	{
		return default;
	}

	private void ResetGuildBoss()
	{
	}

	private void ResetAnimation()
	{
	}

	public void UpdateGuildBossProgressChests(IConfigGuildBossReward rewardConfig, long score)
	{
	}
}

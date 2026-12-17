using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardUpgradedWindow : AnimationTopBarBaseWindow<CardUpgradedWindow.CardUpgradeWindowData>
{
	public class CardUpgradeWindowData : WindowData
	{
		public List<UpgradeWindowData> Upgrades;
	}

	public class UpgradeWindowData : WindowData
	{
		public IDeckCard UpgradeDeckCard;

		public IDeckCard OldDeckCard;

		public IResourceItem ResourceItem;

		public List<ICardBase> Sacrificed;

		public UsedState State;

		public ConfigEnums.AbilitySlot AbilitySlot;
	}

	[Serializable]
	public class UsedStateColor
	{
		public UsedState state;

		public Color color;
	}

	[CompilerGenerated]
	private sealed class _003CEffectCoroutine_003Ed__98 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CardUpgradedWindow _003C_003E4__this;

		private bool _003CisAnimation_003E5__2;

		private Tween _003CanimationTween_003E5__3;

		private int _003CflyingCards_003E5__4;

		private int _003Ci_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEffectCoroutine_003Ed__98(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("Unique")]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	[Space]
	private CanvasGroup titleState;

	[SerializeField]
	private CanvasGroup skillTitleState;

	[SerializeField]
	private CanvasGroup converterTitleState;

	[SerializeField]
	private CanvasGroup cardState;

	[SerializeField]
	private CanvasGroup godCardState;

	[SerializeField]
	private CanvasGroup skillState;

	[SerializeField]
	private CanvasGroup lightState;

	[SerializeField]
	private CanvasGroup lightDownState;

	[SerializeField]
	private CanvasGroup cardLightState;

	[SerializeField]
	private CanvasGroup godCardLightState;

	[SerializeField]
	private CanvasGroup altarCardLightState;

	[SerializeField]
	private CanvasGroup skillLightState;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private GodCard godCard;

	[Space]
	[SerializeField]
	private CanvasGroup fxDownGroup;

	[SerializeField]
	private CanvasGroup fxGroup;

	[SerializeField]
	private CanvasGroup cardGroup;

	[SerializeField]
	private CanvasGroup paramsGroup;

	[SerializeField]
	private RectTransform cardRoot;

	[SerializeField]
	private RectTransform flyingCardsParent;

	[SerializeField]
	private GameObject fxDownCardState;

	[SerializeField]
	private GameObject fxDownSkillState;

	[SerializeField]
	private ParticlePlay fxUp;

	[Space]
	[SerializeField]
	private GameObject traitState;

	[SerializeField]
	private GameObject textBarState;

	[SerializeField]
	private GameObject maxLevelParamState;

	[SerializeField]
	private GameObject levelParamState;

	[SerializeField]
	private GameObject strengthParamState;

	[SerializeField]
	private GameObject criticalChanceParamState;

	[SerializeField]
	private GameObject skillSlotState;

	[SerializeField]
	private GameObject artifactSlotState;

	[Space]
	[SerializeField]
	private GameObject defaultBackgroundState;

	[SerializeField]
	private GameObject traitityBackgroundState;

	[SerializeField]
	[Space]
	private RectTransform paramsRoot;

	[SerializeField]
	private TraitIcon traitIcon;

	[SerializeField]
	private UpgradeParamPanel maxLevelParamPanel;

	[SerializeField]
	private UpgradeParamPanel levelParamPanel;

	[SerializeField]
	private UpgradeParamPanel strengthParamPanel;

	[SerializeField]
	private UpgradeParamPanel criticalChanceParamPanel;

	[SerializeField]
	private UpgradeParamPanel antiCriticalChanceParamPanel;

	[SerializeField]
	private UpgradeParamPanel antiCriticalDamageParamPanel;

	[SerializeField]
	[Space]
	private StarsBigPanel starsBigPanel;

	[SerializeField]
	private SkillSlot skillSlot;

	[SerializeField]
	private TMP_Text skillTitleText;

	[SerializeField]
	private CanvasGroup cardStarsState;

	[SerializeField]
	private UsedStateColor[] colors;

	[SerializeField]
	private ParticleSystem[] coloredFXs;

	[SerializeField]
	private Image[] coloredImages;

	[Space]
	[SerializeField]
	private float cardEndPositionY;

	[SerializeField]
	private float cardTraitEndPositionY;

	[SerializeField]
	private float paramLayoutPositionY;

	[SerializeField]
	private float paramLayoutTraitPositionY;

	[SerializeField]
	[Space]
	private float paramsRootHeight;

	[SerializeField]
	private float paramsRootTraitHeight;

	[SerializeField]
	[Space]
	private RectTransform flyCardStartPosition;

	[SerializeField]
	private DefaultButton okButton;

	[SerializeField]
	[Space]
	private GameObject skillRarityPanel;

	[SerializeField]
	private RarityLabelPanel skillRarityLabelPanel;

	[SerializeField]
	[Space]
	private GodStars godStars;

	[SerializeField]
	private CardClassBackground cardClassBackground;

	[Space]
	[SerializeField]
	private CanvasGroup fxConverterGroup;

	[SerializeField]
	private RectTransform iconRect;

	[SerializeField]
	private GameObject lightArrowState;

	[SerializeField]
	private ConverterPanel converterPanel;

	[SerializeField]
	private GameObject converterLayoutState;

	private IFeatureCardComparison _featureCardComparison;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardConverter _featureCardConverter;

	private IFeatureGods _featureGods;

	private IFeatureTutorial _featureTutorial;

	private IDeckCard? _oldCard;

	private IDeckCard? _deckCard;

	private List<ICardBase>? _sacrificed;

	private IResourceItem? _resourceItem;

	private UsedState _state;

	private bool _isVisible;

	private bool _isSkip;

	private Tween _highlightTween;

	private Tween _highlightDownTween;

	private int _cardsCount;

	private bool _canProcessAfterAnimations;

	private readonly List<PoolElement> _skillUpgradeParams;

	private Queue<UpgradeWindowData> _upgradeQueue;

	private readonly int _maxFlyingCards;

	private readonly Vector3 _cardRootTraitScale;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	private void PlayNextUpgrade()
	{
	}

	private void Setup(IDeckCard deckCard, IDeckCard oldCard, IResourceItem resourceItem, List<ICardBase> sacrificed, UsedState state, ConfigEnums.AbilitySlot abilitySlot = ConfigEnums.AbilitySlot.Attack)
	{
	}

	protected override void ResetWindow()
	{
	}

	private void Reset()
	{
	}

	[IteratorStateMachine(typeof(_003CEffectCoroutine_003Ed__98))]
	private IEnumerator EffectCoroutine()
	{
		return null;
	}

	private void SetColor(Color color)
	{
	}

	private void OnCardFall()
	{
	}

	private Vector3 GetCardRootScale()
	{
		return default;
	}

	private void OnCardDestroyed(string id)
	{
	}

	private void LateUpdate()
	{
	}

	private void CreateGodsSkillUpgradePanel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot)
	{
	}

	private void CreateSkillUpgradePanel(IDeckCard deckCard, ConfigEnums.AbilitySlot slot)
	{
	}

	private void SetupStatParam(BigNumber oldStat, BigNumber newStat, UpgradeParamPanel statParam, string format)
	{
	}
}

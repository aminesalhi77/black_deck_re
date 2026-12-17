using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StageInfoWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CProceedToGame_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StageInfoWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private IConfigDungeonChapter _003Cchapter_003E5__2;

		private TowerStartBattleRequest _003Crequest_003E5__3;

		private UniTask<TowerStartBattleRequest>.Awaiter _003C_003Eu__2;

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
	private struct _003CSetupScrollLater_003Ed__80 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public StageInfoWindow _003C_003E4__this;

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
	private struct _003CStartBattle_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StageInfoWindow _003C_003E4__this;

		public string place;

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
	private struct _003CTryPlay_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StageInfoWindow _003C_003E4__this;

		public Action action;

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

	private const string Localization = "Windows.StageInfo.";

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private DecksPreBattlePanel decksPanel;

	[Space]
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text playButtonText;

	[Space]
	[SerializeField]
	private EffectScroll scrollLoot;

	[SerializeField]
	private RectTransform scrollEnemyContent;

	[SerializeField]
	private GridLayoutGroup scrollEnemyGrid;

	[SerializeField]
	private EffectScroll scrollEnemy;

	[SerializeField]
	private TMP_Text enemyDeckText;

	[SerializeField]
	[Space]
	private GameObject starButton;

	[SerializeField]
	private RectTransform starButtonRect;

	[SerializeField]
	private StarController starController;

	[SerializeField]
	[Space]
	private ParticlePlay barLightFX;

	[Space]
	[SerializeField]
	private TMP_Text skipPanelText;

	[SerializeField]
	private RectTransform skipButtonRect;

	[Space]
	[SerializeField]
	private List<GameObject> skipButtonState;

	[Space]
	[SerializeField]
	private GameObject stateNoSubscription;

	[SerializeField]
	private GameObject stateSubscriptionLevel0;

	[SerializeField]
	private GameObject stateSubscriptionLevel1;

	[Space]
	[SerializeField]
	private GameObject debugInfoState;

	[SerializeField]
	private TMP_Text enemyPowerDebugInfo;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureSubscribe _subscribeFeature;

	private IFeatureResources _featureResources;

	private IFeatureApplication _featureApplication;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private IFeatureTower _featureTower;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureAdInterstitial _featureAdInterstitial;

	private IFeatureAutoEquipDeck _featureAutoEquipDeck;

	private IFeatureTutorial _featureTutorial;

	private IFeatureOffers _featureOffers;

	private IFeatureDecks _featureDecks;

	private IFeatureRank _featureRank;

	private ConfigEnums.GameMode _gameModeType;

	private readonly List<LevelSelectLoot> _loots;

	private readonly List<StageInfoCardUI> _enemyCards;

	private UniTask _onPlayButtonClick;

	private UniTask _tryPlay;

	private bool _waitAdInterstitial;

	private bool _skipButtonState;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterClose()
	{
	}

	private void OnAutoEquipDeckHandler(string changedDeckId)
	{
	}

	public void OnInfoButtonClick()
	{
	}

	public void OnStarsButtonClick()
	{
	}

	private void SubscribeChanged()
	{
	}

	public void OnSkipActiveButtonClick()
	{
	}

	public void OnSkipDisableButtonClick()
	{
	}

	public void OnPlayButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003CTryPlay_003Ed__60))]
	private UniTask TryPlay(Action action)
	{
		return default;
	}

	private void CheckArtifactSlots(IDeckCard leader, Action action)
	{
	}

	[AsyncStateMachine(typeof(_003CProceedToGame_003Ed__62))]
	private UniTask ProceedToGame(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CStartBattle_003Ed__63))]
	private UniTask StartBattle(string place, CancellationToken token)
	{
		return default;
	}

	private void OnAfterInterstitial()
	{
	}

	private void Setup(ConfigEnums.GameMode gameModeType)
	{
	}

	private void SetupCampaign()
	{
	}

	private void SetupDungeon()
	{
	}

	private void BaseEnemyDungeonDeck(List<IDeckCard> enemiesCards)
	{
	}

	private void SetupTower()
	{
	}

	private void SetupLootPanel()
	{
	}

	private void AddCampaignEquipments(List<IDataModelItem> items)
	{
	}

	private void AddDungeonEquipments(List<IDataModelItem> items, string spriteName)
	{
	}

	private void LoadEnemyHiddenDeck(List<IDeckCard> enemiesCards)
	{
	}

	private void UpdateStateSkipButton()
	{
	}

	private void SetStateSkipButton(bool state)
	{
	}

	public void ForceUpdate()
	{
	}

	private void Clear()
	{
	}

	protected override void ResetWindow()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupScrollLater_003Ed__80))]
	private UniTask SetupScrollLater(CancellationToken token)
	{
		return default;
	}

	private void UpdateDebug()
	{
	}
}

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class MapWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenBattlePuzzle_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapWindow _003C_003E4__this;

		private BattlePuzzlePopup _003CbattlePuzzlePopup_003E5__2;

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

	private const string Localization = "Windows.Map.";

	[SerializeField]
	[Space]
	private TopPanel topPanel;

	[SerializeField]
	[Space]
	private TMP_Text windowLabel;

	[SerializeField]
	[Space]
	private GameObject backButton;

	[SerializeField]
	private GameObject homeButton;

	[SerializeField]
	[Space]
	private StarChestProgressPanel starChestProgressPanel;

	[SerializeField]
	private GameObject battlePuzzleButton;

	[Space]
	[SerializeField]
	private MapStageController campaignMap;

	[SerializeField]
	private MapStageController dungeonsMap;

	[SerializeField]
	[Space]
	private RectTransform towerButton;

	[SerializeField]
	private RectTransform dungeonFactionsButton;

	[SerializeField]
	[Space]
	private GrowthFundWidget growthFundWidget;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTutorial _featureTutorial;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureAlerts _featureAlerts;

	private IFeatureTimer _featureTimer;

	private IFeatureOffers _featureOffers;

	private IFeatureApplication _featureApplication;

	private ConfigEnums.GameMode _gameModeType;

	private bool _isShowTower;

	private MapStageController _map;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public Vector2 MapPosition => default;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnHomeButtonClock()
	{
	}

	public void OnBattlePuzzleButtonClick()
	{
	}

	[AsyncStateMachine(typeof(_003COpenBattlePuzzle_003Ed__35))]
	private UniTask OpenBattlePuzzle()
	{
		return default;
	}

	protected override void AfterOpen()
	{
	}

	public override void OnVisible()
	{
	}

	private void EnterToWindow()
	{
	}

	private void ShowOffers()
	{
	}

	protected override void AfterClose()
	{
	}

	private void ScrollCampaignMap(Vector2 position)
	{
	}

	private void ScrollToCenterAnimation(Vector2 position, float time, Action onComplete = null)
	{
	}

	private void ScrollDungeonMapToCenter(Vector2 position)
	{
	}

	private void TryShowCampaignEpisodeUnlocked()
	{
	}

	private void Setup(ConfigEnums.GameMode gameModeType, bool isShowTower, Vector2? mapPosition = null)
	{
	}

	private void SetupCampaign(Vector2? mapPosition)
	{
	}

	private void UpdateCampaign(int difficult)
	{
	}

	private void SetupDungeons(Vector2? mapPosition)
	{
	}

	private void DataEventDungeonUnlockedHandler(IEventBase eventBase)
	{
	}

	private void UpdateDungeons()
	{
	}

	private void UpdateBackButton()
	{
	}

	public void ForceUpdate()
	{
	}
}

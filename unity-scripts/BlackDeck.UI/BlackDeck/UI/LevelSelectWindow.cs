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

public class LevelSelectWindow : BaseWindowWithData<PreBattleWindowData>, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public List<IDataModelItem> fragmentPackages;

		internal void _003CSetupDungeonStages_003Eb__5(LevelSelectLoot l)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollToStage_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public LevelSelectWindow _003C_003E4__this;

		public IBaseElement pack;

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
	private struct _003CSetupDungeonStages_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelSelectWindow _003C_003E4__this;

		private _003C_003Ec__DisplayClass51_0 _003C_003E8__1;

		private IConfigDungeonChapter _003Cchapter_003E5__2;

		private bool _003Cavailable_003E5__3;

		private List<IReadOnlyList<IDataModelItem>> _003CunlimitedLoots_003E5__4;

		private string _003CdungeonId_003E5__5;

		private IReadOnlyList<IDataModelItem> _003Cresources_003E5__6;

		private Dictionary<string, IDataModelItem> _003CotherEquipments_003E5__7;

		private List<IDataModelItem> _003Cring_003E5__8;

		private List<IDataModelItem> _003Cnecklace_003E5__9;

		private List<IDataModelItem> _003Cbanner_003E5__10;

		private List<IDataModelItem> _003Cothers_003E5__11;

		private int _003Ci_003E5__12;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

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
	private struct _003CSetupDungeonsAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelSelectWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask.Awaiter _003C_003Eu__1;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__2;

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
	private struct _003CSetupScrollLater_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public LevelSelectWindow _003C_003E4__this;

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

	private const string Localization = "Windows.LevelSelect.";

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private ScrollRect scrollLevels;

	[Header("Campaign Elements")]
	[SerializeField]
	[Space]
	private GameObject campaignTitlePanel;

	[SerializeField]
	private GameObject chapterNameObject;

	[SerializeField]
	private DownloadImage chapterImage;

	[SerializeField]
	private TMP_Text chapterNumberText;

	[SerializeField]
	private TMP_Text chapterNameText;

	[SerializeField]
	[Space]
	[Header("Dungeon Elements")]
	private GameObject dungeonTitlePanel;

	[SerializeField]
	private DownloadImage dungeonImage;

	[SerializeField]
	private TMP_Text dungeonNameText;

	[SerializeField]
	private TMP_Text dungeonDescriptionText;

	[Space]
	[SerializeField]
	private TMP_Text stagePanelText;

	[Space]
	[SerializeField]
	private TimerBarUI timerBar;

	[Space]
	[SerializeField]
	private EffectScroll scrollLoot;

	[Space]
	[SerializeField]
	private GameObject dungeonShopState;

	[SerializeField]
	private RectTransform dungeonDescriptionPanelRect;

	[SerializeField]
	private RectTransform dungeonFactionsDescriptionPanelPosition;

	private readonly Color32 _lootTextColor;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureCampaign _featureCampaign;

	private IFeatureDungeons _featureDungeons;

	private IFeatureRewards _featureRewards;

	private IFeatureTimer _featureTimer;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureOffers _featureOffers;

	private IFeatureTutorial _featureTutorial;

	private ConfigEnums.GameMode _gameModeType;

	private readonly List<LevelSelectLootBar> _lootBars;

	private readonly List<LevelSelectLoot> _lootType;

	private readonly List<PoolElement> _stages;

	private Vector2 _startDungeonDescriptionPanelOffsetMin;

	private Vector2 _startDungeonDescriptionPanelOffsetMax;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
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

	protected override void OnClose()
	{
	}

	protected override void AfterClose()
	{
	}

	private void Setup(ConfigEnums.GameMode gameModeType)
	{
	}

	private void ResetDelegate()
	{
	}

	private void SetupCampaign()
	{
	}

	private void UpdateCampaign(int difficult)
	{
	}

	private void SetupDungeon()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupDungeonsAsync_003Ed__50))]
	private UniTask SetupDungeonsAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CSetupDungeonStages_003Ed__51))]
	private UniTask SetupDungeonStages()
	{
		return default;
	}

	private void UpdateDungeon()
	{
	}

	private void ScrollToLastOpenStage()
	{
	}

	[AsyncStateMachine(typeof(_003CScrollToStage_003Ed__54))]
	private UniTask ScrollToStage(IBaseElement pack, CancellationToken token)
	{
		return default;
	}

	private void AddDungeonEquipments(LevelSelectLootBar panel, List<IDataModelItem> items, string spriteName, string dungeonId)
	{
	}

	private void SetTimer(bool state, string text)
	{
	}

	private void ResetTimer()
	{
	}

	public void ForceUpdate()
	{
	}

	private void ClearStages()
	{
	}

	private void ClearLootBar()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupScrollLater_003Ed__61))]
	private UniTask SetupScrollLater(CancellationToken token)
	{
		return default;
	}

	protected override void ResetWindow()
	{
	}
}

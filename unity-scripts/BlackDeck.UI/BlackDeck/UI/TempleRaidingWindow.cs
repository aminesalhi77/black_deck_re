using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TempleRaidingWindow : BaseWindowWithData<LiveOpsWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TempleRaidingWindow _003C_003E4__this;

		private int _003Cstage_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private UniTask<IReadOnlyList<IDataModelItem>?>.Awaiter _003C_003Eu__1;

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
	private struct _003CInitAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public TempleRaidingWindow _003C_003E4__this;

		public int stage;

		public bool isInitPersistentData;

		public string lootPackage;

		public IEnumerable<RectInt> previousItemsField;

		public CancellationToken cancellationToken;

		private IReadOnlyList<IDataModelItem> _003Creward_003E5__2;

		private DataRequestTempleRaidingInitState _003Crequest_003E5__3;

		private UniTask<DataRequestTempleRaidingInitState>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestTempleRaidingReshuffle>.Awaiter _003C_003Eu__2;

		private UniTask<IReadOnlyList<IDataModelItem>?>.Awaiter _003C_003Eu__3;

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
	private struct _003CNextStage_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public TempleRaidingWindow _003C_003E4__this;

		public int stage;

		public string lootPackage;

		private UniTask<IReadOnlyList<IDataModelItem>?>.Awaiter _003C_003Eu__1;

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
	private struct _003CShowAdVideoAsync_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TempleRaidingWindow _003C_003E4__this;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<TempleRaidingAdRewardRequest>.Awaiter _003C_003Eu__2;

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
	private struct _003CToNextStage_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TempleRaidingWindow _003C_003E4__this;

		public Tween delayTween;

		private CancellationToken _003CcancellationToken_003E5__2;

		private TempleRaidingDoor _003Cdoor_003E5__3;

		private ILootPackage _003ClootPackage_003E5__4;

		private Sequence _003Csequence_003E5__5;

		private int _003CnextStage_003E5__6;

		private IReadOnlyList<IDataModelItem> _003Creward_003E5__7;

		private IBaseWindow _003CwarningPopUp_003E5__8;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<IReadOnlyList<IDataModelItem>?>.Awaiter _003C_003Eu__2;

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

	private readonly List<TempleRaidingItem> _items;

	[SerializeField]
	[Space]
	private RectTransform doorContainer;

	[SerializeField]
	private RectTransform forwardDoorContainer;

	[SerializeField]
	private TempleRaidingField field;

	[SerializeField]
	private RectTransform topLayer;

	[Space]
	[SerializeField]
	private TempleRaidingProgressPanel templeRaidingProgressBar;

	[SerializeField]
	private ResourceBar resourceBar;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private Image background;

	[SerializeField]
	private Image currencyIcon;

	[SerializeField]
	private TempleRaidingTutorial templeRaidingTutorial;

	[SerializeField]
	[Space]
	private Color completeColor;

	[SerializeField]
	private CanvasGroup[] completeStates;

	[SerializeField]
	private GameObject[] completeStateDisableObjects;

	[SerializeField]
	[Space]
	private RectTransform adButton;

	[SerializeField]
	private GameObject adIcon;

	[SerializeField]
	private GameObject adTicketIcon;

	[SerializeField]
	private GameObject adEnableState;

	[SerializeField]
	private GameObject adDisableState;

	[SerializeField]
	private CanvasGroup bottomBar;

	[SerializeField]
	private TMP_Text levelProgressText;

	[SerializeField]
	private GameObject levelProgressLabel;

	[Space]
	[SerializeField]
	private Image transitionFade;

	[SerializeField]
	private ShopButton shopButton;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IFeaturePackage _featurePackage;

	private IConfigTempleRaiding _config;

	private IDataModelTempleRaiding _persistentData;

	private IConfigTempleRaidingStage? _stageConfig;

	private TempleRaidingDoor? _door;

	private IConfigLiveOpsEvent? _liveOpsEvent;

	private UniTask showAdTask;

	private bool _isInit;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	public void ShopButtonOnClick()
	{
	}

	private void OnTimerUpdateHandler()
	{
	}

	public override void ResetElement()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public void OnFindButtonClick()
	{
	}

	public void OnAdRewardButtonClick()
	{
	}

	public void OnBackClick()
	{
	}

	public void ShowRulesPopUp()
	{
	}

	private void Reset()
	{
	}

	private void SetupShop()
	{
	}

	private bool IsFieldFinish()
	{
		return false;
	}

	private void UpdateAdButtonState()
	{
	}

	[AsyncStateMachine(typeof(_003CShowAdVideoAsync_003Ed__52))]
	private UniTask ShowAdVideoAsync()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__53))]
	private UniTask InitAsync()
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__54))]
	private UniTask<IReadOnlyList<IDataModelItem?>?> InitAsync(int stage, bool isInitPersistentData, CancellationToken cancellationToken, string? lootPackage = null, IEnumerable<RectInt>? previousItemsField = null)
	{
		return default;
	}

	private bool CheckNext()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CToNextStage_003Ed__56))]
	private UniTask ToNextStage(Tween? delayTween = null)
	{
		return default;
	}

	private void ShowCompleteState(float duration)
	{
	}

	[AsyncStateMachine(typeof(_003CNextStage_003Ed__58))]
	private UniTask<IReadOnlyList<IDataModelItem>> NextStage(string lootPackage, int stage)
	{
		return default;
	}

	private void FieldOnCollectItem(TempleRaidingItem item)
	{
	}

	private Vector2Int[] InitItems()
	{
		return null;
	}

	private void SetPositionItems(IReadOnlyList<IDataModelTempleRaidingItem> items)
	{
	}

	private void InitTutorial()
	{
	}

	private TempleRaidingItem GetClosestItem(Vector2Int position)
	{
		return null;
	}

	private void SetLevelLabel(int stage)
	{
	}
}

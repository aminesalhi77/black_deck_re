using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TowerWindow : BaseWindow, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGoToTargetFloor_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int floor;

		public TowerWindow _003C_003E4__this;

		public CancellationToken token;

		public float offset;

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
	private struct _003CSetupAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public TowerWindow _003C_003E4__this;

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
	private struct _003CUpdateLayoutGroups_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public TowerWindow _003C_003E4__this;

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

	[SerializeField]
	[Space]
	private ImageTarget blockTap;

	[Space]
	[SerializeField]
	private RectTransform floorRoot;

	[SerializeField]
	private RectTransform linesRect;

	[Space]
	[SerializeField]
	private ScrollRect scroll;

	[SerializeField]
	private RectTransform scrollRect;

	[Space]
	[SerializeField]
	private EffectScroll scrollLoot;

	[SerializeField]
	[Space]
	private RectTransform cache;

	[SerializeField]
	[Space]
	private ParticlePlay doorLightFX;

	[SerializeField]
	private RectTransform doorLightRect;

	[SerializeField]
	[Space]
	private RectTransform lightRect;

	[SerializeField]
	private RectTransform vignetteRect;

	[Space]
	[SerializeField]
	private List<UIBehaviour> layoutGroups;

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	[Space]
	private GrowthFundWidget growthFundWidget;

	private const float FloorSize = 692f;

	private int _floor;

	private IFeatureTower _featureTower;

	private IFeatureAlerts _featureAlerts;

	private IFeatureAdRewards _featureAdRewards;

	private TowerFirstFloor _fistFloor;

	private readonly List<TowerFloor> _floors;

	private readonly List<TowerFloorLine> _lines;

	private readonly List<TowerFloor> _fakeFloors;

	private readonly List<TowerFloorLine> _fakeLines;

	private readonly List<LevelSelectLootBar> _lootBars;

	private readonly List<LevelSelectLoot> _lootType;

	private Vector2 _centerPosition;

	private bool _scrollControl;

	private bool _configured;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public void RefreshWindow()
	{
	}

	private void SetState1(int currentFloor)
	{
	}

	private void SetState2(int currentFloor)
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateLayoutGroups_003Ed__38))]
	private UniTaskVoid UpdateLayoutGroups(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGoToTargetFloor_003Ed__39))]
	private UniTask GoToTargetFloor(int floor, float offset, CancellationToken token)
	{
		return default;
	}

	private void ResetFloors()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SpawnFirstFloors()
	{
	}

	private void SpawnFloor()
	{
	}

	private void SpawnLine()
	{
	}

	private void SetupFloor(TowerFloor towerFloor, int floor, bool ignoreLayout = false)
	{
	}

	private void SetupFakeFloors()
	{
	}

	private void Update()
	{
	}

	private void SetupLoot()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__49))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void ClearLootBar()
	{
	}

	public void OnBackClick()
	{
	}

	public void OnInfoClick(RectTransform rectTransform)
	{
	}
}

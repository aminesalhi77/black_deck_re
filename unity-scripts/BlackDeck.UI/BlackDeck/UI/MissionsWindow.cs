using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class MissionsWindow : BaseWindow, ITopPanelWindow
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public string id;

		internal bool _003CScrollTo_003Eb__0(DynamicElement<MissionPanel, IDataModelMission> i)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollTo_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string id;

		public MissionsWindow _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass27_0 _003C_003E8__1;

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
	private TopPanel topPanel;

	[SerializeField]
	private MissionPanel milestoneMissionPanel;

	[SerializeField]
	private MissionsDynamicGrid missionPanelList;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private MissionRefreshHelper missionRefreshHelper;

	private IFeatureMissions _featureMissions;

	private IFeatureTutorial _featureTutorial;

	private bool _resetScroll;

	private bool _inAfterOpen;

	private bool _tutorialScrolling;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnCloseButton()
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

	private void HideOtherWindows()
	{
	}

	private void OnMissionsChanged()
	{
	}

	private void SetupMissions(bool isAnimation = false, bool resetScroll = false)
	{
	}

	private void SetupMissions(List<IDataModelMission> missions)
	{
	}

	private void SetupMission(MissionPanel missionPanel, IDataModelMission mission)
	{
	}

	private List<MissionPanel> GetMissionPanels()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__27))]
	private UniTask ScrollTo(string id, CancellationToken token)
	{
		return default;
	}

	private void CheckTutorialScroll(IFeatureTutorialStep step)
	{
	}

	private void OnStepStart(IFeatureTutorialStep step)
	{
	}
}

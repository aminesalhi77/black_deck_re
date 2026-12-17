using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class MissionRefreshHelper
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAnimationStart_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionRefreshHelper _003C_003E4__this;

		public MissionPanel hidePanel;

		public CancellationToken token;

		public MissionPanel showPanel;

		public List<MissionPanel> missionPanels;

		public IDataModelMission showMission;

		public List<IDataModelMission> missions;

		private string _003ChideMission_003E5__2;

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
	private struct _003CRefreshFinish_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public MissionRefreshHelper _003C_003E4__this;

		public List<MissionPanel> missionPanels;

		private UniTask.Awaiter _003C_003Eu__1;

		private List<MissionPanel>.Enumerator _003C_003E7__wrap1;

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
	private struct _003CRefreshStart_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MissionRefreshHelper _003C_003E4__this;

		public List<MissionPanel> missionPanels;

		public CancellationToken token;

		public List<IDataModelMission> missions;

		public Action action;

		private List<MissionPanel>.Enumerator _003C_003E7__wrap1;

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
	private MonoBehaviour panelList;

	[SerializeField]
	private CanvasGroup canvasGroup;

	private bool _isRefreshState;

	private bool _isAnimationState;

	private readonly List<Tween> _animTweens;

	private MissionPanel _animationFakePanel;

	private Action<List<IDataModelMission>> _setupListCallback;

	private Action<MissionPanel, IDataModelMission> _setupMissionCallback;

	private Func<List<MissionPanel>> _getMissionPanelsCallback;

	public bool IsActiveState => false;

	public void Setup(Action<List<IDataModelMission>> setupListCallback, Action<MissionPanel, IDataModelMission> setupMissionCallback, Func<List<MissionPanel>> getMissionPanelsCallback)
	{
	}

	public void Reset()
	{
	}

	public void Refresh(List<IDataModelMission> missions, bool isForceRefreshAnimation = false)
	{
	}

	[AsyncStateMachine(typeof(_003CRefreshStart_003Ed__14))]
	private UniTask RefreshStart(List<IDataModelMission> missions, List<MissionPanel> missionPanels, Action action, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRefreshFinish_003Ed__15))]
	private UniTask RefreshFinish(List<MissionPanel> missionPanels, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CAnimationStart_003Ed__16))]
	private UniTask AnimationStart(List<IDataModelMission> missions, List<MissionPanel> missionPanels, MissionPanel hidePanel, MissionPanel showPanel, IDataModelMission showMission, CancellationToken token)
	{
		return default;
	}
}

using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

internal sealed class ArenaPanelLeague : ArenaPanel
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public ArenaPanelLeague _003C_003E4__this;

		public int leagueIndex;

		internal void _003CScrollTo_003Eb__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollTo_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ArenaPanelLeague _003C_003E4__this;

		public int leagueIndex;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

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
	private ArenaLeaguesDynamicGrid leaguesDynamicGrid;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private Transform progressTransform;

	[SerializeField]
	private Slider cupsProgress;

	[SerializeField]
	private Transform cupsTransform;

	[SerializeField]
	private ArenaCupsPointer cupsPointer;

	[SerializeField]
	private ScrollArrows scrollArrows;

	[SerializeField]
	private float scrollMoveTime;

	private readonly List<ArenaLeaguePointsMilestone> _milestones;

	private List<ArenaLeagueController> _dynamicGridControllers;

	private Tween? _scrollTween;

	private IFeatureArena _featureArena;

	public override void OnCreate()
	{
	}

	public override void OnOpen(ITabInfoPayload payload)
	{
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__14))]
	private UniTask ScrollTo(int leagueIndex, CancellationToken token)
	{
		return default;
	}

	public override void ResetElement()
	{
	}

	public override void OnRefresh()
	{
	}

	private void SetupScrollArrows(int leagueIndex)
	{
	}

	private void PrepareDynamicControllers(IConfigPVP pvpConfig)
	{
	}
}

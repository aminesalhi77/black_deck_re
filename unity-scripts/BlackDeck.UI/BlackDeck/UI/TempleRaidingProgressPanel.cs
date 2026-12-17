using System;
using System.Collections;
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

public class TempleRaidingProgressPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class _003CGetDataCollection_003Ed__19 : IEnumerable<TempleRaidingProgressPointData>, IEnumerable, IEnumerator<TempleRaidingProgressPointData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TempleRaidingProgressPointData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IReadOnlyList<IConfigTempleRaidingStage> stages;

		public IReadOnlyList<IConfigTempleRaidingStage> _003C_003E3__stages;

		public TempleRaidingProgressPanel _003C_003E4__this;

		private int currentLevel;

		public int _003C_003E3__currentLevel;

		private int _003Clength_003E5__2;

		private int _003Ci_003E5__3;

		TempleRaidingProgressPointData IEnumerator<TempleRaidingProgressPointData>.Current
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
		public _003CGetDataCollection_003Ed__19(int _003C_003E1__state)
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

		[DebuggerHidden]
		IEnumerator<TempleRaidingProgressPointData> IEnumerable<TempleRaidingProgressPointData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CScrollTo_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public int milestoneIndex;

		public TempleRaidingProgressPanel _003C_003E4__this;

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
	private EffectScroll scrollRect;

	[SerializeField]
	private TempleRaidingProgressDynamicGrid dynamicGrid;

	[SerializeField]
	[Space]
	private Slider progressSlider;

	[SerializeField]
	private TempleRaidingProgressPoint lastReward;

	[SerializeField]
	private RectMask2D progressBarMask;

	private int _currentLevel;

	private IConfigTempleRaiding _templeRaidingConfig;

	private Vector2 _lastScreenSize;

	private List<TempleRaidingProgressPointData> _dataList;

	private TempleRaidingProgressPointData _lastData;

	private RectTransform _progressionRect;

	private IFeaturePackage _featurePackage;

	public void Setup(IConfigTempleRaiding templeRaidingConfig, int currentLevel)
	{
	}

	private void Update()
	{
	}

	public override void ResetElement()
	{
	}

	public Tween PlayToLevel(int level)
	{
		return null;
	}

	private void UpdateProgressBar()
	{
	}

	private float GetProgressBarProgress()
	{
		return 0f;
	}

	[AsyncStateMachine(typeof(_003CScrollTo_003Ed__18))]
	private UniTask ScrollTo(int milestoneIndex, CancellationToken token)
	{
		return default;
	}

	[IteratorStateMachine(typeof(_003CGetDataCollection_003Ed__19))]
	private IEnumerable<TempleRaidingProgressPointData> GetDataCollection(IReadOnlyList<IConfigTempleRaidingStage> stages, int currentLevel)
	{
		return null;
	}

	private TempleRaidingProgressPointData CreateProgressPointData(IConfigTempleRaidingStage stageConfig, int level, int currentLevel)
	{
		return null;
	}

	private TempleRaidingProgressPointData.ProgressState GetState(int stage, int currentLevel)
	{
		return TempleRaidingProgressPointData.ProgressState.None;
	}
}

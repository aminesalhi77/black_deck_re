using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using SRDebugger.Services;
using SRF.Service;
using UnityEngine;
using UnityEngine.Rendering;

namespace SRDebugger.Profiler;

public class SRPProfilerService : SRServiceBase<IProfilerService>, IProfilerService
{
	[CompilerGenerated]
	private sealed class _003CEndOfFrameCoroutine_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SRPProfilerService _003C_003E4__this;

		private WaitForEndOfFrame _003CendOfFrame_003E5__2;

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
		public _003CEndOfFrameCoroutine_003Ed__19(int _003C_003E1__state)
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

	private const int FrameBufferSize = 400;

	private readonly CircularBuffer<ProfilerFrame> _frameBuffer;

	private ProfilerLateUpdateListener _lateUpdateListener;

	private double _updateDuration;

	private double _renderStartTime;

	private double _renderDuration;

	private readonly Stopwatch _stopwatch;

	public float AverageFrameTime { get; private set; }

	public float LastFrameTime { get; private set; }

	public CircularBuffer<ProfilerFrame> FrameBuffer => null;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CEndOfFrameCoroutine_003Ed__19))]
	private IEnumerator EndOfFrameCoroutine()
	{
		return null;
	}

	protected void PushFrame(double totalTime, double updateTime, double renderTime)
	{
	}

	private void OnLateUpdate()
	{
	}

	private void RenderPipelineOnBeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
	{
	}

	private void EndFrame()
	{
	}
}

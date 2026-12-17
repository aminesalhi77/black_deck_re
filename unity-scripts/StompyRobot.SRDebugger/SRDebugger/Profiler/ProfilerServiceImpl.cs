using System.Diagnostics;
using SRDebugger.Services;
using SRF.Service;
using UnityEngine;

namespace SRDebugger.Profiler;

public class ProfilerServiceImpl : SRServiceBase<IProfilerService>, IProfilerService
{
	private const int FrameBufferSize = 400;

	private readonly CircularBuffer<ProfilerFrame> _frameBuffer;

	private ProfilerLateUpdateListener _lateUpdateListener;

	private readonly Stopwatch _stopwatch;

	private double _updateDuration;

	private double _renderStartTime;

	private double _renderDuration;

	private int _camerasThisFrame;

	public float AverageFrameTime { get; private set; }

	public float LastFrameTime { get; private set; }

	public CircularBuffer<ProfilerFrame> FrameBuffer => null;

	protected override void Awake()
	{
	}

	protected override void Update()
	{
	}

	protected void PushFrame(double totalTime, double updateTime, double renderTime)
	{
	}

	private void OnLateUpdate()
	{
	}

	private void OnCameraPreRender(Camera cam)
	{
	}

	private void OnCameraPostRender(Camera cam)
	{
	}

	private void EndFrame()
	{
	}
}

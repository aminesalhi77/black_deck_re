using System.Diagnostics;
using Unity.Collections;

namespace UnityEngine.ParticleSystemJobs;

public struct ParticleSystemJobData
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly int count;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 positions;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 velocities;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 axisOfRotations;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 rotations;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 rotationalSpeeds;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray3 sizes;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly NativeArray<Color32> startColors;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly NativeArray<float> aliveTimePercent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly NativeArray<float> inverseStartLifetimes;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly NativeArray<uint> randomSeeds;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray4 customData1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly ParticleSystemNativeArray4 customData2;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly NativeArray<int> meshIndices;
}

using System.Reflection;
using Unity.Collections;

namespace UnityEngine.ParticleSystemJobs;

[DefaultMember("Item")]
public struct ParticleSystemNativeArray4
{
	public NativeArray<float> x;

	public NativeArray<float> y;

	public NativeArray<float> z;

	public NativeArray<float> w;
}

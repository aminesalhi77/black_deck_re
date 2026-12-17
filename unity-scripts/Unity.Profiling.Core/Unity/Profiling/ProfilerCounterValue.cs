using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Unity.Profiling;

[StructLayout((LayoutKind)0, Size = 1)]
public readonly struct ProfilerCounterValue<T> where T : struct
{
	public T Value
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return default;
		}
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		set
		{
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ProfilerCounterValue(ProfilerCategory category, string name, ProfilerMarkerDataUnit dataUnit)
	{
	}
}

using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Profiling;

[UsedByNativeCode]
[MovedFrom("UnityEngine")]
[NativeHeader("Runtime/Utilities/MemoryUtilities.h")]
[NativeHeader("Runtime/ScriptingBackend/ScriptingApi.h")]
[NativeHeader("Runtime/Profiler/Profiler.h")]
[NativeHeader("Runtime/Profiler/MemoryProfiler.h")]
[NativeHeader("Runtime/Allocator/MemoryManager.h")]
[NativeHeader("Runtime/Profiler/ScriptBindings/Profiler.bindings.h")]
public sealed class Profiler
{
	public static bool supported
	{
		[NativeMethod(Name = "profiler_is_available", IsFreeFunction = true)]
		get
		{
			return false;
		}
	}

	public static bool enabled
	{
		[NativeConditional("ENABLE_PROFILER")]
		[NativeMethod(Name = "profiler_is_enabled", IsFreeFunction = true, IsThreadSafe = true)]
		get
		{
			return false;
		}
		[NativeMethod(Name = "ProfilerBindings::SetProfilerEnabled", IsFreeFunction = true)]
		set
		{
		}
	}

	[NativeMethod(Name = "ProfilerBindings::GetRuntimeMemorySizeLong", IsFreeFunction = true)]
	public static long GetRuntimeMemorySizeLong([NotNull("ArgumentNullException")] Object o)
	{
		return 0L;
	}

	[NativeMethod(Name = "scripting_gc_get_heap_size", IsFreeFunction = true)]
	public static long GetMonoHeapSizeLong()
	{
		return 0L;
	}

	[NativeMethod(Name = "scripting_gc_get_used_size", IsFreeFunction = true)]
	public static long GetMonoUsedSizeLong()
	{
		return 0L;
	}

	[NativeMethod(Name = "GetTotalAllocatedMemory")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType.Dot)]
	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	public static long GetTotalAllocatedMemoryLong()
	{
		return 0L;
	}

	[NativeMethod(Name = "GetTotalReservedMemory")]
	[NativeConditional("ENABLE_MEMORY_MANAGER")]
	[StaticAccessor("GetMemoryManager()", StaticAccessorType.Dot)]
	public static long GetTotalReservedMemoryLong()
	{
		return 0L;
	}
}

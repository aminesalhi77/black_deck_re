using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Misc/CachingManager.h")]
[StaticAccessor("GetCachingManager()", StaticAccessorType.Dot)]
public sealed class Caching
{
	public static bool compressionEnabled
	{
		set
		{
		}
	}

	public static bool ready
	{
		[NativeName("GetIsReady")]
		get
		{
			return false;
		}
	}

	[StaticAccessor("CachingManagerWrapper", StaticAccessorType.DoubleColon)]
	public static Cache defaultCache
	{
		[NativeName("Caching_GetDefaultCacheHandle")]
		get
		{
			return default;
		}
	}

	[StaticAccessor("CachingManagerWrapper", StaticAccessorType.DoubleColon)]
	public static Cache currentCacheForWriting
	{
		[NativeName("Caching_GetCurrentCacheHandle")]
		get
		{
			return default;
		}
		[NativeName("Caching_SetCurrentCacheByHandle")]
		[NativeThrows]
		set
		{
		}
	}

	public static bool ClearCache()
	{
		return false;
	}

	public static bool ClearCachedVersion(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	[NativeName("ClearCachedVersion")]
	internal static bool ClearCachedVersionInternal(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static bool ClearOtherCachedVersions(string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static bool ClearAllCachedVersions(string assetBundleName)
	{
		return false;
	}

	internal static bool ClearCachedVersions(string assetBundleName, Hash128 hash, bool keepInputVersion)
	{
		return false;
	}

	public static bool IsVersionCached(CachedAssetBundle cachedBundle)
	{
		return false;
	}

	[NativeName("IsCached")]
	internal static bool IsVersionCached(string url, string assetBundleName, Hash128 hash)
	{
		return false;
	}

	public static Cache AddCache(string cachePath)
	{
		return default;
	}

	[NativeName("AddCachePath")]
	internal static Cache AddCache(string cachePath, bool isReadonly)
	{
		return default;
	}

	[StaticAccessor("CachingManagerWrapper", StaticAccessorType.DoubleColon)]
	[NativeName("Caching_GetCacheHandleByPath")]
	[NativeThrows]
	public static Cache GetCacheByPath(string cachePath)
	{
		return default;
	}

	private static bool ClearCachedVersionInternal_Injected(string assetBundleName, ref Hash128 hash)
	{
		return false;
	}

	private static bool ClearCachedVersions_Injected(string assetBundleName, ref Hash128 hash, bool keepInputVersion)
	{
		return false;
	}

	private static bool IsVersionCached_Injected(string url, string assetBundleName, ref Hash128 hash)
	{
		return false;
	}

	private static void AddCache_Injected(string cachePath, bool isReadonly, out Cache ret)
	{
		ret = default;
	}

	private static void GetCacheByPath_Injected(string cachePath, out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_defaultCache_Injected(out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void get_currentCacheForWriting_Injected(out Cache ret)
	{
		ret = default;
	}

	[SpecialName]
	private static void set_currentCacheForWriting_Injected(ref Cache value)
	{
	}
}

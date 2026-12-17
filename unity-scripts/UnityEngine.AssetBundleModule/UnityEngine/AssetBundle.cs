using System;
using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Scripting/ScriptingUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleSaveAndLoadHelper.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetUtility.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromFileAsyncOperation.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromManagedStreamAsyncOperation.h")]
[NativeHeader("Runtime/Scripting/ScriptingExportUtility.h")]
[NativeHeader("AssetBundleScriptingClasses.h")]
[NativeHeader("Runtime/Scripting/ScriptingObjectWithIntPtrField.h")]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadAssetOperation.h")]
[ExcludeFromPreset]
[NativeHeader("Modules/AssetBundle/Public/AssetBundleLoadFromMemoryAsyncOperation.h")]
public class AssetBundle : Object
{
	private AssetBundle()
	{
	}

	[FreeFunction("GetAllAssetBundles")]
	internal static AssetBundle[] GetAllLoadedAssetBundles_Native()
	{
		return null;
	}

	public static IEnumerable<AssetBundle> GetAllLoadedAssetBundles()
	{
		return null;
	}

	[FreeFunction("LoadFromFileAsync")]
	internal static AssetBundleCreateRequest LoadFromFileAsync_Internal(string path, uint crc, ulong offset)
	{
		return null;
	}

	public static AssetBundleCreateRequest LoadFromFileAsync(string path)
	{
		return null;
	}

	public static AssetBundleCreateRequest LoadFromFileAsync(string path, uint crc)
	{
		return null;
	}

	public AssetBundleRequest LoadAssetAsync<T>(string name)
	{
		return null;
	}

	public AssetBundleRequest LoadAssetAsync(string name, Type type)
	{
		return null;
	}

	public AssetBundleRequest LoadAssetWithSubAssetsAsync(string name, Type type)
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync()
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync<T>()
	{
		return null;
	}

	public AssetBundleRequest LoadAllAssetsAsync(Type type)
	{
		return null;
	}

	[NativeThrows]
	[NativeMethod("LoadAssetAsync_Internal")]
	private AssetBundleRequest LoadAssetAsync_Internal(string name, Type type)
	{
		return null;
	}

	[NativeThrows]
	[NativeMethod("Unload")]
	public void Unload(bool unloadAllLoadedObjects)
	{
	}

	[NativeThrows]
	[NativeMethod("UnloadAsync")]
	public AssetBundleUnloadOperation UnloadAsync(bool unloadAllLoadedObjects)
	{
		return null;
	}

	[NativeMethod("GetAllScenePaths")]
	public string[] GetAllScenePaths()
	{
		return null;
	}

	[NativeMethod("LoadAssetWithSubAssetsAsync_Internal")]
	[NativeThrows]
	private AssetBundleRequest LoadAssetWithSubAssetsAsync_Internal(string name, Type type)
	{
		return null;
	}
}

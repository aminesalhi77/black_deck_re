using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.Util;

namespace UnityEngine.ResourceManagement.Profiling;

internal static class ProfilerRuntime
{
	internal static IProfilerEmitter m_profilerEmitter;

	public static readonly Guid kResourceManagerProfilerGuid;

	public const int kCatalogTag = 0;

	public const int kBundleDataTag = 1;

	public const int kAssetDataTag = 2;

	public const int kSceneDataTag = 3;

	private static ProfilerCounterValue<int> CatalogLoadCounter;

	private static ProfilerCounterValue<int> AssetBundleLoadCounter;

	private static ProfilerCounterValue<int> AssetLoadCounter;

	private static ProfilerCounterValue<int> SceneLoadCounter;

	private static ProfilerFrameData<Hash128, CatalogFrameData> m_CatalogData;

	private static ProfilerFrameData<IAsyncOperation, BundleFrameData> m_BundleData;

	private static ProfilerFrameData<IAsyncOperation, AssetFrameData> m_AssetData;

	private static ProfilerFrameData<IAsyncOperation, AssetFrameData> m_SceneData;

	private static Dictionary<string, IAsyncOperation> m_BundleNameToOperation;

	private static Dictionary<string, List<IAsyncOperation>> m_BundleNameToAssetOperations;

	private static Dictionary<IAsyncOperation, (int, float)> m_DataChange;

	public static void Initialise()
	{
	}

	private static void InstanceOnOnLateUpdateDelegate(float deltaTime)
	{
	}

	public static void AddCatalog(Hash128 buildHash)
	{
	}

	public static void AddBundleOperation(ProvideHandle handle, AssetBundleRequestOptions requestOptions, ContentStatus status, BundleSource source)
	{
	}

	public static void BundleReleased(string bundleName)
	{
	}

	public static void AddAssetOperation(ProvideHandle handle, ContentStatus status)
	{
	}

	private static string GetContainingBundleNameForLocation(IResourceLocation location)
	{
		return null;
	}

	public static void AddSceneOperation(AsyncOperationHandle<SceneInstance> handle, IResourceLocation location, ContentStatus status)
	{
	}

	public static void SceneReleased(AsyncOperationHandle<SceneInstance> handle)
	{
	}

	internal static void PushToProfilerStream()
	{
	}

	private static void RefreshChangedReferenceCounts()
	{
	}

	private static bool ShouldUpdateFrameDataWithOperationData(IAsyncOperation activeOperation, int frameReferenceCount, float framePercentComplete, out (int, float) newDataOut)
	{
		newDataOut = default;
		return false;
	}
}

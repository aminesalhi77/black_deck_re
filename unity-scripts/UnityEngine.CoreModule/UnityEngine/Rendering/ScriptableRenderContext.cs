using System;
using System.Collections.Generic;
using UnityEngine.Bindings;
using UnityEngine.Rendering.RendererUtils;

namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableDrawRenderersUtility.h")]
[NativeType("Runtime/Graphics/ScriptableRenderLoop/ScriptableRenderContext.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderContext.bindings.h")]
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Modules/UI/Canvas.h")]
public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext>
{
	private static readonly ShaderTagId kRenderTypeTag;

	private IntPtr m_Ptr = (IntPtr)0;

	[FreeFunction("InitializeSortSettings")]
	internal static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings)
	{
		sortingSettings = default;
	}

	private void GetCameras_Internal(Type listType, object resultList)
	{
	}

	[NativeThrows]
	private void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer)
	{
	}

	[NativeThrows]
	private void ExecuteCommandBufferAsync_Internal(CommandBuffer commandBuffer, ComputeQueueType queueType)
	{
	}

	private RendererList CreateRendererList_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount)
	{
		return default;
	}

	private void PrepareRendererListsAsync_Internal(object rendererLists)
	{
	}

	private RendererListStatus QueryRendererListStatus_Internal(RendererList handle)
	{
		return RendererListStatus.kRendererListEmpty;
	}

	internal ScriptableRenderContext(IntPtr ptr)
	{
	}

	internal void GetCameras(List<Camera> results)
	{
	}

	public void ExecuteCommandBuffer(CommandBuffer commandBuffer)
	{
	}

	public void ExecuteCommandBufferAsync(CommandBuffer commandBuffer, ComputeQueueType queueType)
	{
	}

	public bool Equals(ScriptableRenderContext other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public RendererList CreateRendererList(RendererListDesc desc)
	{
		return default;
	}

	public RendererList CreateRendererList(ref RendererListParams param)
	{
		return default;
	}

	public void PrepareRendererListsAsync(List<RendererList> rendererLists)
	{
	}

	public RendererListStatus QueryRendererListStatus(RendererList rendererList)
	{
		return RendererListStatus.kRendererListEmpty;
	}

	private static void GetCameras_Internal_Injected(ref ScriptableRenderContext _unity_self, Type listType, object resultList)
	{
	}

	private static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, CommandBuffer commandBuffer)
	{
	}

	private static void ExecuteCommandBufferAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, CommandBuffer commandBuffer, ComputeQueueType queueType)
	{
	}

	private static void CreateRendererList_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref ShaderTagId tagName, bool isPassTagName, IntPtr tagValues, IntPtr stateBlocks, int stateCount, out RendererList ret)
	{
		ret = default;
	}

	private static void PrepareRendererListsAsync_Internal_Injected(ref ScriptableRenderContext _unity_self, object rendererLists)
	{
	}

	private static RendererListStatus QueryRendererListStatus_Internal_Injected(ref ScriptableRenderContext _unity_self, ref RendererList handle)
	{
		return RendererListStatus.kRendererListEmpty;
	}
}

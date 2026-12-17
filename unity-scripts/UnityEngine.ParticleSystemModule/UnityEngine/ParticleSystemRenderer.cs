using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemRendererScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemRenderer.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[RequireComponent(typeof(Transform))]
public sealed class ParticleSystemRenderer : Renderer
{
	internal struct BakeTextureOutput
	{
		[NativeName("first")]
		internal Texture2D vertices;

		[NativeName("second")]
		internal Texture2D indices;
	}

	[NativeName("RenderAlignment")]
	public ParticleSystemRenderSpace alignment
	{
		get
		{
			return ParticleSystemRenderSpace.View;
		}
		set
		{
		}
	}

	public ParticleSystemRenderMode renderMode
	{
		get
		{
			return ParticleSystemRenderMode.Billboard;
		}
		set
		{
		}
	}

	public ParticleSystemMeshDistribution meshDistribution
	{
		get
		{
			return ParticleSystemMeshDistribution.UniformRandom;
		}
		set
		{
		}
	}

	public ParticleSystemSortMode sortMode
	{
		get
		{
			return ParticleSystemSortMode.None;
		}
		set
		{
		}
	}

	public float lengthScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float velocityScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float cameraVelocityScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float normalDirection
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float shadowBias
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float sortingFudge
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float minParticleSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float maxParticleSize
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 pivot
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 flip
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public SpriteMaskInteraction maskInteraction
	{
		get
		{
			return SpriteMaskInteraction.None;
		}
		set
		{
		}
	}

	public Material trailMaterial
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Material oldTrailMaterial
	{
		set
		{
		}
	}

	public bool enableGPUInstancing
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool allowRoll
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool freeformStretching
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool rotateWithStretchDirection
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Mesh mesh
	{
		[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMesh", HasExplicitThis = true)]
		get
		{
			return null;
		}
		[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMesh", HasExplicitThis = true)]
		set
		{
		}
	}

	public int meshCount => 0;

	public int activeVertexStreamsCount => 0;

	public int activeTrailVertexStreamsCount => 0;

	[Obsolete("EnableVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	public void EnableVertexStreams(ParticleSystemVertexStreams streams)
	{
	}

	[Obsolete("DisableVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	public void DisableVertexStreams(ParticleSystemVertexStreams streams)
	{
	}

	[Obsolete("AreVertexStreamsEnabled is deprecated. Use GetActiveVertexStreams instead.", false)]
	public bool AreVertexStreamsEnabled(ParticleSystemVertexStreams streams)
	{
		return false;
	}

	[Obsolete("GetEnabledVertexStreams is deprecated. Use GetActiveVertexStreams instead.", false)]
	public ParticleSystemVertexStreams GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
	{
		return ParticleSystemVertexStreams.None;
	}

	[Obsolete("Internal_SetVertexStreams is deprecated. Use SetActiveVertexStreams instead.", false)]
	internal void Internal_SetVertexStreams(ParticleSystemVertexStreams streams, bool enabled)
	{
	}

	[Obsolete("Internal_GetVertexStreams is deprecated. Use GetActiveVertexStreams instead.", false)]
	internal ParticleSystemVertexStreams Internal_GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
	{
		return ParticleSystemVertexStreams.None;
	}

	[Obsolete("BakeMesh with useTransform is deprecated. Use BakeMesh with ParticleSystemBakeMeshOptions instead.", false)]
	public void BakeMesh(Mesh mesh, bool useTransform = false)
	{
	}

	[Obsolete("BakeMesh with useTransform is deprecated. Use BakeMesh with ParticleSystemBakeMeshOptions instead.", false)]
	public void BakeMesh(Mesh mesh, Camera camera, bool useTransform = false)
	{
	}

	[Obsolete("BakeTrailsMesh with useTransform is deprecated. Use BakeTrailsMesh with ParticleSystemBakeMeshOptions instead.", false)]
	public void BakeTrailsMesh(Mesh mesh, bool useTransform = false)
	{
	}

	[Obsolete("BakeTrailsMesh with useTransform is deprecated. Use BakeTrailsMesh with ParticleSystemBakeMeshOptions instead.", false)]
	public void BakeTrailsMesh(Mesh mesh, Camera camera, bool useTransform = false)
	{
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshes", HasExplicitThis = true)]
	[RequiredByNativeCode]
	public int GetMeshes([Out][NotNull("ArgumentNullException")] Mesh[] meshes)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMeshes", HasExplicitThis = true)]
	public void SetMeshes([NotNull("ArgumentNullException")] Mesh[] meshes, int size)
	{
	}

	public void SetMeshes(Mesh[] meshes)
	{
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshWeightings", HasExplicitThis = true)]
	public int GetMeshWeightings([Out][NotNull("ArgumentNullException")] float[] weightings)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetMeshWeightings", HasExplicitThis = true)]
	public void SetMeshWeightings([NotNull("ArgumentNullException")] float[] weightings, int size)
	{
	}

	public void SetMeshWeightings(float[] weightings)
	{
	}

	public void BakeMesh(Mesh mesh, ParticleSystemBakeMeshOptions options)
	{
	}

	public void BakeMesh([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] Camera camera, ParticleSystemBakeMeshOptions options)
	{
	}

	public void BakeTrailsMesh(Mesh mesh, ParticleSystemBakeMeshOptions options)
	{
	}

	public void BakeTrailsMesh([NotNull("ArgumentNullException")] Mesh mesh, [NotNull("ArgumentNullException")] Camera camera, ParticleSystemBakeMeshOptions options)
	{
	}

	public int BakeTexture(ref Texture2D verticesTexture, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	public int BakeTexture(ref Texture2D verticesTexture, Camera camera, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTextureNoIndices", HasExplicitThis = true)]
	private Texture2D BakeTextureNoIndicesInternal(Texture2D verticesTexture, [NotNull("ArgumentNullException")] Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount)
	{
		indexCount = default;
		return null;
	}

	public int BakeTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	public int BakeTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTexture", HasExplicitThis = true)]
	private BakeTextureOutput BakeTextureInternal(Texture2D verticesTexture, Texture2D indicesTexture, [NotNull("ArgumentNullException")] Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount)
	{
		indexCount = default;
		return default;
	}

	public int BakeTrailsTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	public int BakeTrailsTexture(ref Texture2D verticesTexture, ref Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options)
	{
		return 0;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::BakeTrailsTexture", HasExplicitThis = true)]
	private BakeTextureOutput BakeTrailsTextureInternal(Texture2D verticesTexture, Texture2D indicesTexture, [NotNull("ArgumentNullException")] Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount)
	{
		indexCount = default;
		return default;
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetActiveVertexStreams", HasExplicitThis = true)]
	public void SetActiveVertexStreams([NotNull("ArgumentNullException")] List<ParticleSystemVertexStream> streams)
	{
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetActiveVertexStreams", HasExplicitThis = true)]
	public void GetActiveVertexStreams([NotNull("ArgumentNullException")] List<ParticleSystemVertexStream> streams)
	{
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::SetActiveTrailVertexStreams", HasExplicitThis = true)]
	public void SetActiveTrailVertexStreams([NotNull("ArgumentNullException")] List<ParticleSystemVertexStream> streams)
	{
	}

	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetActiveTrailVertexStreams", HasExplicitThis = true)]
	public void GetActiveTrailVertexStreams([NotNull("ArgumentNullException")] List<ParticleSystemVertexStream> streams)
	{
	}

	[SpecialName]
	private void get_pivot_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_pivot_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_flip_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_flip_Injected(ref Vector3 value)
	{
	}

	private void BakeTextureInternal_Injected(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount, out BakeTextureOutput ret)
	{
		indexCount = default;
		ret = default;
	}

	private void BakeTrailsTextureInternal_Injected(Texture2D verticesTexture, Texture2D indicesTexture, Camera camera, ParticleSystemBakeTextureOptions options, out int indexCount, out BakeTextureOutput ret)
	{
		indexCount = default;
		ret = default;
	}
}

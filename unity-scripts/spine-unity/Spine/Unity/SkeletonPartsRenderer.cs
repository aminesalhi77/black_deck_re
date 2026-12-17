using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonRenderSeparator")]
public class SkeletonPartsRenderer : MonoBehaviour
{
	public delegate void SkeletonPartsRendererDelegate(SkeletonPartsRenderer skeletonPartsRenderer);

	private MeshGenerator meshGenerator;

	private MeshRenderer meshRenderer;

	private MeshFilter meshFilter;

	[CompilerGenerated]
	private SkeletonPartsRendererDelegate m_OnMeshAndMaterialsUpdated;

	private MeshRendererBuffers buffers;

	private SkeletonRendererInstruction currentInstructions;

	public MeshGenerator MeshGenerator => null;

	public MeshRenderer MeshRenderer => null;

	public MeshFilter MeshFilter => null;

	public event SkeletonPartsRendererDelegate OnMeshAndMaterialsUpdated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void LazyIntialize()
	{
	}

	private void OnDestroy()
	{
	}

	public void ClearMesh()
	{
	}

	public void RenderParts(ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh)
	{
	}

	public void SetPropertyBlock(MaterialPropertyBlock block)
	{
	}

	public static SkeletonPartsRenderer NewPartsRendererGameObject(Transform parent, string name, int sortingOrder = 0)
	{
		return null;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Spine.Unity;

[ExecuteAlways]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonRenderSeparator")]
public class SkeletonRenderSeparator : MonoBehaviour
{
	public const int DefaultSortingOrderIncrement = 5;

	[SerializeField]
	protected SkeletonRenderer skeletonRenderer;

	private MeshRenderer mainMeshRenderer;

	public bool copyPropertyBlock;

	[Tooltip("Copies MeshRenderer flags into each parts renderer")]
	public bool copyMeshRendererFlags;

	public List<SkeletonPartsRenderer> partsRenderers;

	[CompilerGenerated]
	private SkeletonRenderer.SkeletonRendererDelegate m_OnMeshAndMaterialsUpdated;

	private MaterialPropertyBlock copiedBlock;

	public SkeletonRenderer SkeletonRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event SkeletonRenderer.SkeletonRendererDelegate OnMeshAndMaterialsUpdated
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

	public static SkeletonRenderSeparator AddToSkeletonRenderer(SkeletonRenderer skeletonRenderer, int sortingLayerID = 0, int extraPartsRenderers = 0, int sortingOrderIncrement = 5, int baseSortingOrder = 0, bool addMinimumPartsRenderers = true)
	{
		return null;
	}

	public SkeletonPartsRenderer AddPartsRenderer(int sortingOrderIncrement = 5, string name = null)
	{
		return null;
	}

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}

	private void HandleRender(SkeletonRendererInstruction instruction)
	{
	}

	protected void ClearPartsRendererMeshes()
	{
	}
}

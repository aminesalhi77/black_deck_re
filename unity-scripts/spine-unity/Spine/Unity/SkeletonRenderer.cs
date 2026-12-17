using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Spine.Unity;

[ExecuteAlways]
[RequireComponent(typeof(MeshRenderer))]
[DisallowMultipleComponent]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonRenderer-Component")]
public class SkeletonRenderer : MonoBehaviour, ISkeletonComponent, ISpineComponent, IHasSkeletonDataAsset
{
	[Serializable]
	public class SpriteMaskInteractionMaterials
	{
		public Material[] materialsMaskDisabled;

		public Material[] materialsInsideMask;

		public Material[] materialsOutsideMask;

		public bool AnyMaterialCreated => false;
	}

	public delegate void InstructionDelegate(SkeletonRendererInstruction instruction);

	public delegate void SkeletonRendererDelegate(SkeletonRenderer skeletonRenderer);

	public SkeletonDataAsset skeletonDataAsset;

	[SpineSkin(null, null, true, false, true)]
	public string initialSkinName;

	public bool initialFlipX;

	public bool initialFlipY;

	protected UpdateMode updateMode;

	public UpdateMode updateWhenInvisible;

	[SpineSlot(null, null, false, true, false)]
	[SerializeField]
	[FormerlySerializedAs("submeshSeparators")]
	protected string[] separatorSlotNames;

	[NonSerialized]
	public readonly List<Slot> separatorSlots;

	[Range(-0.1f, 0f)]
	public float zSpacing;

	public bool useClipping;

	public bool immutableTriangles;

	public bool pmaVertexColors;

	public bool clearStateOnDisable;

	public bool tintBlack;

	public bool singleSubmesh;

	public bool fixDrawOrder;

	[FormerlySerializedAs("calculateNormals")]
	public bool addNormals;

	public bool calculateTangents;

	public SpriteMaskInteraction maskInteraction;

	public SpriteMaskInteractionMaterials maskMaterials;

	public static readonly int STENCIL_COMP_PARAM_ID;

	public const CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = CompareFunction.Always;

	public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = CompareFunction.LessEqual;

	public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = CompareFunction.Greater;

	public bool disableRenderingOnOverride;

	[CompilerGenerated]
	private InstructionDelegate m_generateMeshOverride;

	[CompilerGenerated]
	private MeshGeneratorDelegate m_OnPostProcessVertices;

	[NonSerialized]
	private readonly Dictionary<Material, Material> customMaterialOverride;

	[NonSerialized]
	private readonly Dictionary<Slot, Material> customSlotMaterials;

	[NonSerialized]
	private readonly SkeletonRendererInstruction currentInstructions;

	private readonly MeshGenerator meshGenerator;

	[NonSerialized]
	private readonly MeshRendererBuffers rendererBuffers;

	private MeshRenderer meshRenderer;

	private MeshFilter meshFilter;

	[NonSerialized]
	public bool valid;

	[NonSerialized]
	public Skeleton skeleton;

	[CompilerGenerated]
	private SkeletonRendererDelegate m_OnRebuild;

	[CompilerGenerated]
	private SkeletonRendererDelegate m_OnMeshAndMaterialsUpdated;

	private MaterialPropertyBlock reusedPropertyBlock;

	public static readonly int SUBMESH_DUMMY_PARAM_ID;

	public UpdateMode UpdateMode
	{
		get
		{
			return UpdateMode.Nothing;
		}
		set
		{
		}
	}

	public Dictionary<Material, Material> CustomMaterialOverride => null;

	public Dictionary<Slot, Material> CustomSlotMaterials => null;

	public Skeleton Skeleton => null;

	public SkeletonDataAsset SkeletonDataAsset => null;

	private event InstructionDelegate generateMeshOverride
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

	public event InstructionDelegate GenerateMeshOverride
	{
		add
		{
		}
		remove
		{
		}
	}

	public event MeshGeneratorDelegate OnPostProcessVertices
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

	public event SkeletonRendererDelegate OnRebuild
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

	public event SkeletonRendererDelegate OnMeshAndMaterialsUpdated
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

	public static T NewSpineGameObject<T>(SkeletonDataAsset skeletonDataAsset, bool quiet = false) where T : notnull, SkeletonRenderer
	{
		return null;
	}

	public static T AddSpineComponent<T>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false) where T : notnull, SkeletonRenderer
	{
		return null;
	}

	public void SetMeshSettings(MeshGenerator.Settings settings)
	{
	}

	public virtual void Awake()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public virtual void ClearState()
	{
	}

	public void EnsureMeshGeneratorCapacity(int minimumVertexCount)
	{
	}

	public virtual void Initialize(bool overwrite, bool quiet = false)
	{
	}

	public virtual void LateUpdate()
	{
	}

	public virtual void LateUpdateMesh()
	{
	}

	public virtual void OnBecameVisible()
	{
	}

	public void OnBecameInvisible()
	{
	}

	public void FindAndApplySeparatorSlots(string startsWith, bool clearExistingSeparators = true, bool updateStringArray = false)
	{
	}

	public void FindAndApplySeparatorSlots(Func<string, bool> slotNamePredicate, bool clearExistingSeparators = true, bool updateStringArray = false)
	{
	}

	public void ReapplySeparatorSlotNames()
	{
	}

	private void AssignSpriteMaskMaterials()
	{
	}

	private bool InitSpriteMaskMaterialsInsideMask()
	{
		return false;
	}

	private bool InitSpriteMaskMaterialsOutsideMask()
	{
		return false;
	}

	private bool InitSpriteMaskMaterialsForMaskType(CompareFunction maskFunction, ref Material[] materialsToFill)
	{
		return false;
	}

	private void HandleOnDemandLoading()
	{
	}

	private void SetMaterialSettingsToFixDrawOrder()
	{
	}
}

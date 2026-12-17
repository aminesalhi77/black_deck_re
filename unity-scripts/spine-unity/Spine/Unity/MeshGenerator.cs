using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity;

[Serializable]
public class MeshGenerator
{
	[Serializable]
	public struct Settings
	{
		public bool useClipping;

		[Range(-0.1f, 0f)]
		[Space]
		public float zSpacing;

		[Header("Vertex Data")]
		[Space]
		public bool pmaVertexColors;

		public bool tintBlack;

		[Tooltip("Enable when using Additive blend mode at SkeletonGraphic under a CanvasGroup. When enabled, Additive alpha value is stored at uv2.g instead of color.a to capture CanvasGroup modifying color.a.")]
		public bool canvasGroupTintBlack;

		public bool calculateTangents;

		public bool addNormals;

		public bool immutableTriangles;

		public static Settings Default => default;
	}

	public Settings settings;

	private const float BoundsMinDefault = float.PositiveInfinity;

	private const float BoundsMaxDefault = float.NegativeInfinity;

	[NonSerialized]
	protected readonly ExposedList<Vector3> vertexBuffer;

	[NonSerialized]
	protected readonly ExposedList<Vector2> uvBuffer;

	[NonSerialized]
	protected readonly ExposedList<Color32> colorBuffer;

	[NonSerialized]
	protected readonly ExposedList<ExposedList<int>> submeshes;

	[NonSerialized]
	private Vector2 meshBoundsMin;

	[NonSerialized]
	private Vector2 meshBoundsMax;

	[NonSerialized]
	private float meshBoundsThickness;

	[NonSerialized]
	private int submeshIndex;

	[NonSerialized]
	private SkeletonClipping clipper;

	[NonSerialized]
	private float[] tempVerts;

	[NonSerialized]
	private int[] regionTriangles;

	[NonSerialized]
	private Vector3[] normals;

	[NonSerialized]
	private Vector4[] tangents;

	[NonSerialized]
	private Vector2[] tempTanBuffer;

	[NonSerialized]
	private ExposedList<Vector2> uv2;

	[NonSerialized]
	private ExposedList<Vector2> uv3;

	private static List<Vector3> AttachmentVerts;

	private static List<Vector2> AttachmentUVs;

	private static List<Color32> AttachmentColors32;

	private static List<int> AttachmentIndices;

	public int VertexCount => 0;

	public MeshGeneratorBuffers Buffers => default;

	public static void GenerateSingleSubmeshInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Material material)
	{
	}

	public static bool RequiresMultipleSubmeshesByDrawOrder(Skeleton skeleton)
	{
		return false;
	}

	public static void GenerateSkeletonRendererInstruction(SkeletonRendererInstruction instructionOutput, Skeleton skeleton, Dictionary<Slot, Material> customSlotMaterials, List<Slot> separatorSlots, bool generateMeshOverride, bool immutableTriangles = false)
	{
	}

	public static void TryReplaceMaterials(ExposedList<SubmeshInstruction> workingSubmeshInstructions, Dictionary<Material, Material> customMaterialOverride)
	{
	}

	public void Begin()
	{
	}

	public void AddSubmesh(SubmeshInstruction instruction, bool updateTriangles = true)
	{
	}

	public void BuildMesh(SkeletonRendererInstruction instruction, bool updateTriangles)
	{
	}

	public void BuildMeshWithArrays(SkeletonRendererInstruction instruction, bool updateTriangles)
	{
	}

	public void ScaleVertexData(float scale)
	{
	}

	public Bounds GetMeshBounds()
	{
		return default;
	}

	private void AddAttachmentTintBlack(float r2, float g2, float b2, float a, int vertexCount)
	{
	}

	public void FillVertexData(Mesh mesh)
	{
	}

	public void FillLateVertexData(Mesh mesh)
	{
	}

	public void FillTriangles(Mesh mesh)
	{
	}

	public void EnsureVertexCapacity(int minimumVertexCount, bool inlcudeTintBlack = false, bool includeTangents = false, bool includeNormals = false)
	{
	}

	internal static void SolveTangents2DEnsureSize(ref Vector4[] tangentBuffer, ref Vector2[] tempTanBuffer, int vertexCount, int vertexBufferLength)
	{
	}

	internal static void SolveTangents2DTriangles(Vector2[] tempTanBuffer, int[] triangles, int triangleCount, Vector3[] vertices, Vector2[] uvs, int vertexCount)
	{
	}

	internal static void SolveTangents2DBuffer(Vector4[] tangents, Vector2[] tempTanBuffer, int vertexCount)
	{
	}
}

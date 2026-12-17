using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[ExcludeFromPreset]
public sealed class Mesh : Object
{
	[StaticAccessor("MeshDataBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
	public struct MeshData
	{
		[NativeDisableUnsafePtrRestriction]
		internal IntPtr m_Ptr;
	}

	[NativeContainerSupportsMinMaxWriteRestriction]
	[NativeContainer]
	[DefaultMember("Item")]
	[StaticAccessor("MeshDataArrayBindings", StaticAccessorType.DoubleColon)]
	public struct MeshDataArray : IDisposable
	{
		[NativeDisableUnsafePtrRestriction]
		internal unsafe IntPtr* m_Ptrs = null;

		internal int m_Length = 0;

		public int Length => 0;

		private unsafe static void AcquireReadOnlyMeshData([NotNull("ArgumentNullException")] Mesh mesh, IntPtr* datas)
		{
		}

		private unsafe static void AcquireReadOnlyMeshDatas([NotNull("ArgumentNullException")] Mesh[] meshes, IntPtr* datas, int count)
		{
		}

		private unsafe static void ReleaseMeshDatas(IntPtr* datas, int count)
		{
		}

		private unsafe static void CreateNewMeshDatas(IntPtr* datas, int count)
		{
		}

		[NativeThrows]
		private unsafe static void ApplyToMeshesImpl([NotNull("ArgumentNullException")] Mesh[] meshes, IntPtr* datas, int count, MeshUpdateFlags flags)
		{
		}

		[NativeThrows]
		private static void ApplyToMeshImpl([NotNull("ArgumentNullException")] Mesh mesh, IntPtr data, MeshUpdateFlags flags)
		{
		}

		public void Dispose()
		{
		}

		internal void ApplyToMeshAndDispose(Mesh mesh, MeshUpdateFlags flags)
		{
		}

		internal void ApplyToMeshesAndDispose(Mesh[] meshes, MeshUpdateFlags flags)
		{
		}

		internal unsafe MeshDataArray(Mesh mesh, bool checkReadWrite = true)
		{
		}

		internal unsafe MeshDataArray(Mesh[] meshes, int meshesCount, bool checkReadWrite = true)
		{
		}

		internal unsafe MeshDataArray(int meshesCount)
		{
		}
	}

	public IndexFormat indexFormat
	{
		get
		{
			return IndexFormat.UInt16;
		}
		set
		{
		}
	}

	public int vertexBufferCount
	{
		[FreeFunction(Name = "MeshScripting::GetVertexBufferCount", HasExplicitThis = true)]
		get
		{
			return 0;
		}
	}

	public GraphicsBuffer.Target vertexBufferTarget
	{
		get
		{
			return (GraphicsBuffer.Target)0;
		}
		set
		{
		}
	}

	public GraphicsBuffer.Target indexBufferTarget
	{
		get
		{
			return (GraphicsBuffer.Target)0;
		}
		set
		{
		}
	}

	public int blendShapeCount
	{
		[NativeMethod(Name = "GetBlendShapeChannelCount")]
		get
		{
			return 0;
		}
	}

	public int bindposeCount => 0;

	[NativeName("BindPosesFromScript")]
	public Matrix4x4[] bindposes
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool isReadable
	{
		[NativeMethod("GetIsReadable")]
		get
		{
			return false;
		}
	}

	internal bool canAccess
	{
		[NativeMethod("CanAccessFromScript")]
		get
		{
			return false;
		}
	}

	public int vertexCount
	{
		[NativeMethod("GetVertexCount")]
		get
		{
			return 0;
		}
	}

	public int subMeshCount
	{
		[NativeMethod(Name = "GetSubMeshCount")]
		get
		{
			return 0;
		}
		[FreeFunction(Name = "MeshScripting::SetSubMeshCount", HasExplicitThis = true)]
		set
		{
		}
	}

	public Bounds bounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3[] vertices
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector3[] normals
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector4[] tangents
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv2
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv3
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv4
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv5
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv6
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv7
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector2[] uv8
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color[] colors
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Color32[] colors32
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int vertexAttributeCount => 0;

	public int[] triangles
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public BoneWeight[] boneWeights
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SkinWeights skinWeightBufferLayout => SkinWeights.None;

	[FreeFunction("MeshScripting::CreateMesh")]
	private static void Internal_Create([Writable] Mesh mono)
	{
	}

	[RequiredByNativeCode]
	public Mesh()
	{
	}

	[FreeFunction("MeshScripting::MeshFromInstanceId")]
	internal static Mesh FromInstanceID(int id)
	{
		return null;
	}

	internal uint GetTotalIndexCount()
	{
		return 0u;
	}

	[FreeFunction(Name = "MeshScripting::SetIndexBufferParams", HasExplicitThis = true, ThrowsException = true)]
	public void SetIndexBufferParams(int indexCount, IndexFormat format)
	{
	}

	[FreeFunction(Name = "MeshScripting::InternalSetIndexBufferData", HasExplicitThis = true, ThrowsException = true)]
	private void InternalSetIndexBufferData(IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "MeshScripting::InternalSetIndexBufferDataFromArray", HasExplicitThis = true, ThrowsException = true)]
	private void InternalSetIndexBufferDataFromArray(Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "MeshScripting::SetVertexBufferParamsFromPtr", HasExplicitThis = true, ThrowsException = true)]
	private void SetVertexBufferParamsFromPtr(int vertexCount, IntPtr attributesPtr, int attributesCount)
	{
	}

	[FreeFunction(Name = "MeshScripting::SetVertexBufferParamsFromArray", HasExplicitThis = true, ThrowsException = true)]
	private void SetVertexBufferParamsFromArray(int vertexCount, [Unmarshalled] params VertexAttributeDescriptor[] attributes)
	{
	}

	[FreeFunction(Name = "MeshScripting::InternalSetVertexBufferData", HasExplicitThis = true)]
	private void InternalSetVertexBufferData(int stream, IntPtr data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "MeshScripting::InternalSetVertexBufferDataFromArray", HasExplicitThis = true)]
	private void InternalSetVertexBufferDataFromArray(int stream, Array data, int dataStart, int meshBufferStart, int count, int elemSize, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesAlloc", HasExplicitThis = true)]
	private Array GetVertexAttributesAlloc()
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesArray", HasExplicitThis = true)]
	private int GetVertexAttributesArray([Unmarshalled][NotNull("ArgumentNullException")] VertexAttributeDescriptor[] attributes)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesList", HasExplicitThis = true)]
	private int GetVertexAttributesList([NotNull("ArgumentNullException")] List<VertexAttributeDescriptor> attributes)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetVertexAttributesCount", HasExplicitThis = true)]
	private int GetVertexAttributeCountImpl()
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetVertexAttributeByIndex", HasExplicitThis = true, ThrowsException = true)]
	public VertexAttributeDescriptor GetVertexAttribute(int index)
	{
		return default;
	}

	[FreeFunction(Name = "MeshScripting::GetIndexStart", HasExplicitThis = true)]
	private uint GetIndexStartImpl(int submesh)
	{
		return 0u;
	}

	[FreeFunction(Name = "MeshScripting::GetIndexCount", HasExplicitThis = true)]
	private uint GetIndexCountImpl(int submesh)
	{
		return 0u;
	}

	[FreeFunction(Name = "MeshScripting::GetTrianglesCount", HasExplicitThis = true)]
	private uint GetTrianglesCountImpl(int submesh)
	{
		return 0u;
	}

	[FreeFunction(Name = "MeshScripting::GetBaseVertex", HasExplicitThis = true)]
	private uint GetBaseVertexImpl(int submesh)
	{
		return 0u;
	}

	[FreeFunction(Name = "MeshScripting::GetTriangles", HasExplicitThis = true)]
	private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetIndices", HasExplicitThis = true)]
	private int[] GetIndicesImpl(int submesh, bool applyBaseVertex)
	{
		return null;
	}

	[FreeFunction(Name = "SetMeshIndicesFromScript", HasExplicitThis = true, ThrowsException = true)]
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
	{
	}

	[FreeFunction(Name = "SetMeshIndicesFromNativeArray", HasExplicitThis = true, ThrowsException = true)]
	private void SetIndicesNativeArrayImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, IntPtr indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
	{
	}

	[FreeFunction(Name = "MeshScripting::ExtractTrianglesToArray", HasExplicitThis = true)]
	private void GetTrianglesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex)
	{
	}

	[FreeFunction(Name = "MeshScripting::ExtractTrianglesToArray16", HasExplicitThis = true)]
	private void GetTrianglesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex)
	{
	}

	[FreeFunction(Name = "MeshScripting::ExtractIndicesToArray", HasExplicitThis = true)]
	private void GetIndicesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex)
	{
	}

	[FreeFunction(Name = "MeshScripting::ExtractIndicesToArray16", HasExplicitThis = true)]
	private void GetIndicesNonAllocImpl16([Out] ushort[] values, int submesh, bool applyBaseVertex)
	{
	}

	[FreeFunction(Name = "MeshScripting::PrintErrorCantAccessChannel", HasExplicitThis = true)]
	private void PrintErrorCantAccessChannel(VertexAttribute ch)
	{
	}

	[FreeFunction(Name = "MeshScripting::HasChannel", HasExplicitThis = true)]
	public bool HasVertexAttribute(VertexAttribute attr)
	{
		return false;
	}

	[FreeFunction(Name = "MeshScripting::GetChannelDimension", HasExplicitThis = true)]
	public int GetVertexAttributeDimension(VertexAttribute attr)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetChannelFormat", HasExplicitThis = true)]
	public VertexAttributeFormat GetVertexAttributeFormat(VertexAttribute attr)
	{
		return VertexAttributeFormat.Float32;
	}

	[FreeFunction(Name = "MeshScripting::GetChannelStream", HasExplicitThis = true)]
	public int GetVertexAttributeStream(VertexAttribute attr)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetChannelOffset", HasExplicitThis = true)]
	public int GetVertexAttributeOffset(VertexAttribute attr)
	{
		return 0;
	}

	[FreeFunction(Name = "SetMeshComponentFromArrayFromScript", HasExplicitThis = true)]
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "SetMeshComponentFromNativeArrayFromScript", HasExplicitThis = true)]
	private void SetNativeArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int arraySize, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	[FreeFunction(Name = "AllocExtractMeshComponentFromScript", HasExplicitThis = true)]
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim)
	{
		return null;
	}

	[FreeFunction(Name = "ExtractMeshComponentFromScript", HasExplicitThis = true)]
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values)
	{
	}

	[FreeFunction(Name = "MeshScripting::GetVertexBufferStride", HasExplicitThis = true)]
	public int GetVertexBufferStride(int stream)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetNativeVertexBufferPtr", HasExplicitThis = true)]
	[NativeThrows]
	public IntPtr GetNativeVertexBufferPtr(int index)
	{
		return (IntPtr)0;
	}

	[FreeFunction(Name = "MeshScripting::GetNativeIndexBufferPtr", HasExplicitThis = true)]
	public IntPtr GetNativeIndexBufferPtr()
	{
		return (IntPtr)0;
	}

	[FreeFunction(Name = "MeshScripting::GetVertexBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	private GraphicsBuffer GetVertexBufferImpl(int index)
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetIndexBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	private GraphicsBuffer GetIndexBufferImpl()
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetBoneWeightBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	private GraphicsBuffer GetBoneWeightBufferImpl(int bonesPerVertex)
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeBufferPtr", HasExplicitThis = true, ThrowsException = true)]
	private GraphicsBuffer GetBlendShapeBufferImpl(int layout)
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::ClearBlendShapes", HasExplicitThis = true)]
	public void ClearBlendShapes()
	{
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeName", HasExplicitThis = true, ThrowsException = true)]
	public string GetBlendShapeName(int shapeIndex)
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeIndex", HasExplicitThis = true, ThrowsException = true)]
	public int GetBlendShapeIndex(string blendShapeName)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeFrameCount", HasExplicitThis = true, ThrowsException = true)]
	public int GetBlendShapeFrameCount(int shapeIndex)
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeFrameWeight", HasExplicitThis = true, ThrowsException = true)]
	public float GetBlendShapeFrameWeight(int shapeIndex, int frameIndex)
	{
		return 0f;
	}

	[FreeFunction(Name = "GetBlendShapeFrameVerticesFromScript", HasExplicitThis = true, ThrowsException = true)]
	public void GetBlendShapeFrameVertices(int shapeIndex, int frameIndex, [Unmarshalled] Vector3[] deltaVertices, [Unmarshalled] Vector3[] deltaNormals, [Unmarshalled] Vector3[] deltaTangents)
	{
	}

	[FreeFunction(Name = "AddBlendShapeFrameFromScript", HasExplicitThis = true, ThrowsException = true)]
	public void AddBlendShapeFrame(string shapeName, float frameWeight, [Unmarshalled] Vector3[] deltaVertices, [Unmarshalled] Vector3[] deltaNormals, [Unmarshalled] Vector3[] deltaTangents)
	{
	}

	[FreeFunction(Name = "MeshScripting::GetBlendShapeOffset", HasExplicitThis = true)]
	private BlendShape GetBlendShapeOffsetInternal(int index)
	{
		return default;
	}

	[NativeMethod("HasBoneWeights")]
	private bool HasBoneWeights()
	{
		return false;
	}

	[FreeFunction(Name = "MeshScripting::GetBoneWeights", HasExplicitThis = true)]
	private BoneWeight[] GetBoneWeightsImpl()
	{
		return null;
	}

	[FreeFunction(Name = "MeshScripting::SetBoneWeights", HasExplicitThis = true)]
	private void SetBoneWeightsImpl(BoneWeight[] weights)
	{
	}

	public void SetBoneWeights(NativeArray<byte> bonesPerVertex, NativeArray<BoneWeight1> weights)
	{
	}

	[FreeFunction(Name = "MeshScripting::SetBoneWeights", HasExplicitThis = true)]
	private void InternalSetBoneWeights(IntPtr bonesPerVertex, int bonesPerVertexSize, IntPtr weights, int weightsSize)
	{
	}

	public NativeArray<BoneWeight1> GetAllBoneWeights()
	{
		return default;
	}

	public NativeArray<byte> GetBonesPerVertex()
	{
		return default;
	}

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArraySize", HasExplicitThis = true)]
	private int GetAllBoneWeightsArraySize()
	{
		return 0;
	}

	[NativeMethod("GetBoneWeightBufferDimension")]
	private int GetBoneWeightBufferLayoutInternal()
	{
		return 0;
	}

	[FreeFunction(Name = "MeshScripting::GetAllBoneWeightsArray", HasExplicitThis = true)]
	private IntPtr GetAllBoneWeightsArray()
	{
		return (IntPtr)0;
	}

	[FreeFunction(Name = "MeshScripting::GetBonesPerVertexArray", HasExplicitThis = true)]
	private IntPtr GetBonesPerVertexArray()
	{
		return (IntPtr)0;
	}

	public NativeArray<Matrix4x4> GetBindposes()
	{
		return default;
	}

	[FreeFunction(Name = "MeshScripting::GetBindposesArray", HasExplicitThis = true)]
	private IntPtr GetBindposesArray()
	{
		return (IntPtr)0;
	}

	[FreeFunction(Name = "MeshScripting::ExtractBoneWeightsIntoArray", HasExplicitThis = true)]
	private void GetBoneWeightsNonAllocImpl([Out] BoneWeight[] values)
	{
	}

	[FreeFunction(Name = "MeshScripting::ExtractBindPosesIntoArray", HasExplicitThis = true)]
	private void GetBindposesNonAllocImpl([Out] Matrix4x4[] values)
	{
	}

	[FreeFunction("MeshScripting::SetSubMesh", HasExplicitThis = true, ThrowsException = true)]
	public void SetSubMesh(int index, SubMeshDescriptor desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[FreeFunction("MeshScripting::GetSubMesh", HasExplicitThis = true, ThrowsException = true)]
	public SubMeshDescriptor GetSubMesh(int index)
	{
		return default;
	}

	[FreeFunction("MeshScripting::SetAllSubMeshesAtOnceFromArray", HasExplicitThis = true, ThrowsException = true)]
	private void SetAllSubMeshesAtOnceFromArray(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[FreeFunction("MeshScripting::SetAllSubMeshesAtOnceFromNativeArray", HasExplicitThis = true, ThrowsException = true)]
	private void SetAllSubMeshesAtOnceFromNativeArray(IntPtr desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	[NativeMethod("Clear")]
	private void ClearImpl(bool keepVertexLayout)
	{
	}

	[NativeMethod("RecalculateBounds")]
	private void RecalculateBoundsImpl(MeshUpdateFlags flags)
	{
	}

	[NativeMethod("RecalculateNormals")]
	private void RecalculateNormalsImpl(MeshUpdateFlags flags)
	{
	}

	[NativeMethod("RecalculateTangents")]
	private void RecalculateTangentsImpl(MeshUpdateFlags flags)
	{
	}

	[NativeMethod("MarkDynamic")]
	private void MarkDynamicImpl()
	{
	}

	[NativeMethod("MarkModified")]
	public void MarkModified()
	{
	}

	[NativeMethod("UploadMeshData")]
	private void UploadMeshDataImpl(bool markNoLongerReadable)
	{
	}

	[FreeFunction(Name = "MeshScripting::GetPrimitiveType", HasExplicitThis = true)]
	private MeshTopology GetTopologyImpl(int submesh)
	{
		return MeshTopology.Triangles;
	}

	[NativeMethod("RecalculateMeshMetric")]
	private void RecalculateUVDistributionMetricImpl(int uvSetIndex, float uvAreaThreshold)
	{
	}

	[NativeMethod("RecalculateMeshMetrics")]
	private void RecalculateUVDistributionMetricsImpl(float uvAreaThreshold)
	{
	}

	[NativeMethod("GetMeshMetric")]
	public float GetUVDistributionMetric(int uvSetIndex)
	{
		return 0f;
	}

	[NativeMethod(Name = "MeshScripting::CombineMeshes", IsFreeFunction = true, ThrowsException = true, HasExplicitThis = true)]
	private void CombineMeshesImpl(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData)
	{
	}

	[NativeMethod("Optimize")]
	private void OptimizeImpl()
	{
	}

	[NativeMethod("OptimizeIndexBuffers")]
	private void OptimizeIndexBuffersImpl()
	{
	}

	[NativeMethod("OptimizeReorderVertexBuffer")]
	private void OptimizeReorderVertexBufferImpl()
	{
	}

	internal static VertexAttribute GetUVChannel(int uvIndex)
	{
		return VertexAttribute.Position;
	}

	internal static int DefaultDimensionForChannel(VertexAttribute channel)
	{
		return 0;
	}

	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim)
	{
		return null;
	}

	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel)
	{
		return null;
	}

	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	private void SetSizedNativeArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, IntPtr values, int valuesArrayLength, int valuesStart, int valuesCount, MeshUpdateFlags flags)
	{
	}

	private void SetArrayForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void SetArrayForChannel<T>(VertexAttribute channel, T[] values, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void SetListForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length, MeshUpdateFlags flags)
	{
	}

	private void SetListForChannel<T>(VertexAttribute channel, List<T> values, int start, int length, MeshUpdateFlags flags)
	{
	}

	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim)
	{
	}

	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType)
	{
	}

	public void GetVertices(List<Vector3> vertices)
	{
	}

	public void SetVertices(List<Vector3> inVertices)
	{
	}

	[ExcludeFromDocs]
	public void SetVertices(List<Vector3> inVertices, int start, int length)
	{
	}

	public void SetVertices(List<Vector3> inVertices, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetVertices(Vector3[] inVertices)
	{
	}

	[ExcludeFromDocs]
	public void SetVertices(Vector3[] inVertices, int start, int length)
	{
	}

	public void SetVertices(Vector3[] inVertices, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetVertices<T>(NativeArray<T> inVertices) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length) where T : struct
	{
	}

	public void SetVertices<T>(NativeArray<T> inVertices, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetNormals(List<Vector3> normals)
	{
	}

	public void SetNormals(List<Vector3> inNormals)
	{
	}

	[ExcludeFromDocs]
	public void SetNormals(List<Vector3> inNormals, int start, int length)
	{
	}

	public void SetNormals(List<Vector3> inNormals, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetNormals(Vector3[] inNormals)
	{
	}

	[ExcludeFromDocs]
	public void SetNormals(Vector3[] inNormals, int start, int length)
	{
	}

	public void SetNormals(Vector3[] inNormals, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetNormals<T>(NativeArray<T> inNormals) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length) where T : struct
	{
	}

	public void SetNormals<T>(NativeArray<T> inNormals, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetTangents(List<Vector4> tangents)
	{
	}

	public void SetTangents(List<Vector4> inTangents)
	{
	}

	[ExcludeFromDocs]
	public void SetTangents(List<Vector4> inTangents, int start, int length)
	{
	}

	public void SetTangents(List<Vector4> inTangents, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetTangents(Vector4[] inTangents)
	{
	}

	[ExcludeFromDocs]
	public void SetTangents(Vector4[] inTangents, int start, int length)
	{
	}

	public void SetTangents(Vector4[] inTangents, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetTangents<T>(NativeArray<T> inTangents) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length) where T : struct
	{
	}

	public void SetTangents<T>(NativeArray<T> inTangents, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags) where T : struct
	{
	}

	public void GetColors(List<Color> colors)
	{
	}

	public void SetColors(List<Color> inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(List<Color> inColors, int start, int length)
	{
	}

	public void SetColors(List<Color> inColors, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetColors(Color[] inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(Color[] inColors, int start, int length)
	{
	}

	public void SetColors(Color[] inColors, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void GetColors(List<Color32> colors)
	{
	}

	public void SetColors(List<Color32> inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(List<Color32> inColors, int start, int length)
	{
	}

	public void SetColors(List<Color32> inColors, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetColors(Color32[] inColors)
	{
	}

	[ExcludeFromDocs]
	public void SetColors(Color32[] inColors, int start, int length)
	{
	}

	public void SetColors(Color32[] inColors, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetColors<T>(NativeArray<T> inColors) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetColors<T>(NativeArray<T> inColors, int start, int length) where T : struct
	{
	}

	public void SetColors<T>(NativeArray<T> inColors, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags) where T : struct
	{
	}

	private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length, MeshUpdateFlags flags)
	{
	}

	public void SetUVs(int channel, List<Vector2> uvs)
	{
	}

	public void SetUVs(int channel, List<Vector3> uvs)
	{
	}

	public void SetUVs(int channel, List<Vector4> uvs)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector2> uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector3> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector3> uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, List<Vector4> uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	private void SetUvsImpl(int uvIndex, int dim, Array uvs, int arrayStart, int arraySize, MeshUpdateFlags flags)
	{
	}

	public void SetUVs(int channel, Vector2[] uvs)
	{
	}

	public void SetUVs(int channel, Vector3[] uvs)
	{
	}

	public void SetUVs(int channel, Vector4[] uvs)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector2[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector2[] uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector3[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector3[] uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	[ExcludeFromDocs]
	public void SetUVs(int channel, Vector4[] uvs, int start, int length)
	{
	}

	public void SetUVs(int channel, Vector4[] uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void SetUVs<T>(int channel, NativeArray<T> uvs) where T : struct
	{
	}

	[ExcludeFromDocs]
	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length) where T : struct
	{
	}

	public void SetUVs<T>(int channel, NativeArray<T> uvs, int start, int length, [DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags) where T : struct
	{
	}

	private void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim)
	{
	}

	public void GetUVs(int channel, List<Vector2> uvs)
	{
	}

	public void GetUVs(int channel, List<Vector3> uvs)
	{
	}

	public void GetUVs(int channel, List<Vector4> uvs)
	{
	}

	public VertexAttributeDescriptor[] GetVertexAttributes()
	{
		return null;
	}

	public int GetVertexAttributes(VertexAttributeDescriptor[] attributes)
	{
		return 0;
	}

	public int GetVertexAttributes(List<VertexAttributeDescriptor> attributes)
	{
		return 0;
	}

	public void SetVertexBufferParams(int vertexCount, params VertexAttributeDescriptor[] attributes)
	{
	}

	public void SetVertexBufferParams(int vertexCount, NativeArray<VertexAttributeDescriptor> attributes)
	{
	}

	public void SetVertexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetVertexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetVertexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, int stream = 0, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public static MeshDataArray AcquireReadOnlyMeshData(Mesh mesh)
	{
		return default;
	}

	public static MeshDataArray AcquireReadOnlyMeshData(Mesh[] meshes)
	{
		return default;
	}

	public static MeshDataArray AcquireReadOnlyMeshData(List<Mesh> meshes)
	{
		return default;
	}

	public static MeshDataArray AllocateWritableMeshData(int meshCount)
	{
		return default;
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, Mesh mesh, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, Mesh[] meshes, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public static void ApplyAndDisposeWritableMeshData(MeshDataArray data, List<Mesh> meshes, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public GraphicsBuffer GetVertexBuffer(int index)
	{
		return null;
	}

	public GraphicsBuffer GetIndexBuffer()
	{
		return null;
	}

	public GraphicsBuffer GetBoneWeightBuffer(SkinWeights layout)
	{
		return null;
	}

	public GraphicsBuffer GetBlendShapeBuffer(BlendShapeBufferLayout layout)
	{
		return null;
	}

	public GraphicsBuffer GetBlendShapeBuffer()
	{
		return null;
	}

	public BlendShapeBufferRange GetBlendShapeBufferRange(int blendShapeIndex)
	{
		return default;
	}

	private void PrintErrorCantAccessIndices()
	{
	}

	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshTriangles(int submesh)
	{
		return false;
	}

	private bool CheckCanAccessSubmeshIndices(int submesh)
	{
		return false;
	}

	public int[] GetTriangles(int submesh)
	{
		return null;
	}

	public int[] GetTriangles(int submesh, [DefaultValue("true")] bool applyBaseVertex)
	{
		return null;
	}

	public void GetTriangles(List<int> triangles, int submesh)
	{
	}

	public void GetTriangles(List<int> triangles, int submesh, [DefaultValue("true")] bool applyBaseVertex)
	{
	}

	public void GetTriangles(List<ushort> triangles, int submesh, bool applyBaseVertex = true)
	{
	}

	[ExcludeFromDocs]
	public int[] GetIndices(int submesh)
	{
		return null;
	}

	public int[] GetIndices(int submesh, [DefaultValue("true")] bool applyBaseVertex)
	{
		return null;
	}

	[ExcludeFromDocs]
	public void GetIndices(List<int> indices, int submesh)
	{
	}

	public void GetIndices(List<int> indices, int submesh, [DefaultValue("true")] bool applyBaseVertex)
	{
	}

	public void GetIndices(List<ushort> indices, int submesh, bool applyBaseVertex = true)
	{
	}

	public void SetIndexBufferData<T>(NativeArray<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetIndexBufferData<T>(T[] data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetIndexBufferData<T>(List<T> data, int dataStart, int meshBufferStart, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public uint GetIndexStart(int submesh)
	{
		return 0u;
	}

	public uint GetIndexCount(int submesh)
	{
		return 0u;
	}

	public uint GetBaseVertex(int submesh)
	{
		return 0u;
	}

	private void CheckIndicesArrayRange(int valuesLength, int start, int length)
	{
	}

	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(int[] triangles, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds)
	{
	}

	public void SetTriangles(int[] triangles, int submesh, [DefaultValue("true")] bool calculateBounds, [DefaultValue("0")] int baseVertex)
	{
	}

	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(ushort[] triangles, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(ushort[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds)
	{
	}

	public void SetTriangles(List<int> triangles, int submesh, [DefaultValue("true")] bool calculateBounds, [DefaultValue("0")] int baseVertex)
	{
	}

	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(List<ushort> triangles, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetTriangles(List<ushort> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh)
	{
	}

	[ExcludeFromDocs]
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds)
	{
	}

	public void SetIndices(int[] indices, MeshTopology topology, int submesh, [DefaultValue("true")] bool calculateBounds, [DefaultValue("0")] int baseVertex)
	{
	}

	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(ushort[] indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(ushort[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices<T>(NativeArray<T> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : struct
	{
	}

	public void SetIndices<T>(NativeArray<T> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0) where T : struct
	{
	}

	public void SetIndices(List<int> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<int> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<ushort> indices, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetIndices(List<ushort> indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
	{
	}

	public void SetSubMeshes(SubMeshDescriptor[] desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(SubMeshDescriptor[] desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(List<SubMeshDescriptor> desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes(List<SubMeshDescriptor> desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	public void SetSubMeshes<T>(NativeArray<T> desc, int start, int count, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void SetSubMeshes<T>(NativeArray<T> desc, MeshUpdateFlags flags = MeshUpdateFlags.Default) where T : struct
	{
	}

	public void GetBindposes(List<Matrix4x4> bindposes)
	{
	}

	public void GetBoneWeights(List<BoneWeight> boneWeights)
	{
	}

	public void Clear([DefaultValue("true")] bool keepVertexLayout)
	{
	}

	[ExcludeFromDocs]
	public void Clear()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateBounds()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateNormals()
	{
	}

	[ExcludeFromDocs]
	public void RecalculateTangents()
	{
	}

	public void RecalculateBounds([DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void RecalculateNormals([DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void RecalculateTangents([DefaultValue("MeshUpdateFlags.Default")] MeshUpdateFlags flags)
	{
	}

	public void RecalculateUVDistributionMetric(int uvSetIndex, float uvAreaThreshold = 1E-09f)
	{
	}

	public void RecalculateUVDistributionMetrics(float uvAreaThreshold = 1E-09f)
	{
	}

	public void MarkDynamic()
	{
	}

	public void UploadMeshData(bool markNoLongerReadable)
	{
	}

	public void Optimize()
	{
	}

	public void OptimizeIndexBuffers()
	{
	}

	public void OptimizeReorderVertexBuffer()
	{
	}

	public MeshTopology GetTopology(int submesh)
	{
		return MeshTopology.Triangles;
	}

	public void CombineMeshes(CombineInstance[] combine, [DefaultValue("true")] bool mergeSubMeshes, [DefaultValue("true")] bool useMatrices, [DefaultValue("false")] bool hasLightmapData)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes)
	{
	}

	[ExcludeFromDocs]
	public void CombineMeshes(CombineInstance[] combine)
	{
	}

	private void GetVertexAttribute_Injected(int index, out VertexAttributeDescriptor ret)
	{
		ret = default;
	}

	private void GetBlendShapeOffsetInternal_Injected(int index, out BlendShape ret)
	{
		ret = default;
	}

	private void SetSubMesh_Injected(int index, ref SubMeshDescriptor desc, MeshUpdateFlags flags = MeshUpdateFlags.Default)
	{
	}

	private void GetSubMesh_Injected(int index, out SubMeshDescriptor ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_bounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_bounds_Injected(ref Bounds value)
	{
	}
}

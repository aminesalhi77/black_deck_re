namespace UnityEngine.Rendering;

[UsedByNativeCode]
public struct ScriptableCullingParameters : IEquatable<ScriptableCullingParameters>
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <m_CullingPlanes>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <m_LayerFarCullDistances>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public static readonly int maximumCullingPlaneCount; //Field offset: 0x0
	public static readonly int layerCount; //Field offset: 0x4
	private int m_IsOrthographic; //Field offset: 0x0
	private LODParameters m_LODParameters; //Field offset: 0x4
	[FixedBuffer(typeof(byte), 160)]
	internal <m_CullingPlanes>e__FixedBuffer m_CullingPlanes; //Field offset: 0x20
	private int m_CullingPlaneCount; //Field offset: 0xC0
	private uint m_CullingMask; //Field offset: 0xC4
	private ulong m_SceneMask; //Field offset: 0xC8
	private ulong m_ViewID; //Field offset: 0xD0
	[FixedBuffer(typeof(float), 32)]
	internal <m_LayerFarCullDistances>e__FixedBuffer m_LayerFarCullDistances; //Field offset: 0xD8
	private int m_LayerCull; //Field offset: 0x158
	private Matrix4x4 m_CullingMatrix; //Field offset: 0x15C
	private Vector3 m_Origin; //Field offset: 0x19C
	private float m_ShadowDistance; //Field offset: 0x1A8
	private float m_ShadowNearPlaneOffset; //Field offset: 0x1AC
	private CullingOptions m_CullingOptions; //Field offset: 0x1B0
	private ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria; //Field offset: 0x1B4
	private CameraProperties m_CameraProperties; //Field offset: 0x1B8
	private float m_AccurateOcclusionThreshold; //Field offset: 0x598
	private int m_MaximumPortalCullingJobs; //Field offset: 0x59C
	private Matrix4x4 m_StereoViewMatrix; //Field offset: 0x5A0
	private Matrix4x4 m_StereoProjectionMatrix; //Field offset: 0x5E0
	private float m_StereoSeparationDistance; //Field offset: 0x620
	private int m_maximumVisibleLights; //Field offset: 0x624
	private bool m_ConservativeEnclosingSphere; //Field offset: 0x628
	private int m_NumIterationsEnclosingSphere; //Field offset: 0x62C

	public CullingOptions cullingOptions
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int cullingPlaneCount
	{
		 get { } //Length: 8
	}

	private static ScriptableCullingParameters() { }

	public override bool Equals(ScriptableCullingParameters other) { }

	public virtual bool Equals(object obj) { }

	public CullingOptions get_cullingOptions() { }

	public int get_cullingPlaneCount() { }

	public Plane GetCullingPlane(int index) { }

	public virtual int GetHashCode() { }

	public float GetLayerCullingDistance(int layerIndex) { }

	public void set_cullingOptions(CullingOptions value) { }

}


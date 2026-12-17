namespace Coffee.UIExtensions;

[ExecuteAlways]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasRenderer))]
public class UIParticle : MaskableGraphic
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__49_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__50_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__51_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__52_0; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__63_0; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ParticleSystem> <>9__64_1; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Predicate<ParticleSystem> <>9__64_0; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<ParticleSystem> <>9__65_0; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal void <Clear>b__52_0(ParticleSystem p) { }

		internal void <OnDisable>b__65_0(ParticleSystem p) { }

		internal void <OnEnable>b__63_0(ParticleSystem p) { }

		internal void <Pause>b__50_0(ParticleSystem p) { }

		internal void <Play>b__49_0(ParticleSystem p) { }

		internal bool <Start>b__64_0(ParticleSystem ps) { }

		internal bool <Start>b__64_1(ParticleSystem p) { }

		internal void <Stop>b__51_0(ParticleSystem p) { }

	}

	[CompilerGenerated]
	private sealed class <Start>d__64 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public UIParticle <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <Start>d__64(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly List<Material> s_TempMaterials; //Field offset: 0x0
	private static MaterialPropertyBlock s_Mpb; //Field offset: 0x8
	private static readonly List<Material> s_PrevMaskMaterials; //Field offset: 0x10
	private static readonly List<Material> s_PrevModifiedMaterials; //Field offset: 0x18
	private static readonly List<Component> s_Components; //Field offset: 0x20
	private static readonly List<ParticleSystem> s_ParticleSystems; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	internal bool m_IsTrail; //Field offset: 0xD8
	[FormerlySerializedAs("m_IgnoreParent")]
	[SerializeField]
	[Tooltip("Ignore canvas scaler")]
	private bool m_IgnoreCanvasScaler; //Field offset: 0xD9
	[SerializeField]
	[Tooltip("Particle effect scale")]
	private float m_Scale; //Field offset: 0xDC
	[SerializeField]
	[Tooltip("Particle effect scale")]
	private Vector3 m_Scale3D; //Field offset: 0xE0
	[SerializeField]
	[Tooltip("Animatable material properties. If you want to change the material properties of the ParticleSystem in Animation, enable it.")]
	internal AnimatableProperty[] m_AnimatableProperties; //Field offset: 0xF0
	[SerializeField]
	[Tooltip("Particles")]
	private List<ParticleSystem> m_Particles; //Field offset: 0xF8
	[SerializeField]
	[Tooltip("Shrink rendering by material on refresh.\nNOTE: Performance will be improved, but in some cases the rendering is not correct.")]
	private bool m_ShrinkByMaterial; //Field offset: 0x100
	private bool _shouldBeRemoved; //Field offset: 0x101
	private DrivenRectTransformTracker _tracker; //Field offset: 0x102
	private Mesh _bakedMesh; //Field offset: 0x108
	private readonly List<Material> _modifiedMaterials; //Field offset: 0x110
	private readonly List<Material> _maskMaterials; //Field offset: 0x118
	private readonly List<Boolean> _activeMeshIndices; //Field offset: 0x120
	private Vector3 _cachedPosition; //Field offset: 0x128

	public List<Boolean> activeMeshIndices
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	internal Mesh bakedMesh
	{
		internal get { } //Length: 8
	}

	internal Vector3 cachedPosition
	{
		internal get { } //Length: 16
		internal set { } //Length: 16
	}

	public bool ignoreCanvasScaler
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	public virtual Material materialForRendering
	{
		 get { } //Length: 36
	}

	public IEnumerable<Material> materials
	{
		 get { } //Length: 8
	}

	public List<ParticleSystem> particles
	{
		 get { } //Length: 8
	}

	public virtual bool raycastTarget
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public float scale
	{
		 get { } //Length: 8
		 set { } //Length: 24
	}

	public Vector3 scale3D
	{
		 get { } //Length: 12
		 set { } //Length: 88
	}

	public bool shrinkByMaterial
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	private static UIParticle() { }

	public UIParticle() { }

	[CompilerGenerated]
	private bool <RefreshParticles>b__57_0(ParticleSystem x) { }

	[CompilerGenerated]
	private void <RefreshParticles>b__57_1(ParticleSystem p) { }

	public void Clear() { }

	private void ClearPreviousMaterials() { }

	public List<Boolean> get_activeMeshIndices() { }

	internal Mesh get_bakedMesh() { }

	internal Vector3 get_cachedPosition() { }

	public bool get_ignoreCanvasScaler() { }

	public virtual Material get_materialForRendering() { }

	public IEnumerable<Material> get_materials() { }

	public List<ParticleSystem> get_particles() { }

	public virtual bool get_raycastTarget() { }

	public float get_scale() { }

	public Vector3 get_scale3D() { }

	public bool get_shrinkByMaterial() { }

	private Material GetModifiedMaterial(Material baseMaterial, Texture2D texture) { }

	private void InitializeIfNeeded() { }

	protected virtual void OnDidApplyAnimationProperties() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void Pause() { }

	public void Play() { }

	public void RefreshParticles(GameObject root) { }

	public void RefreshParticles() { }

	public void set_activeMeshIndices(List<Boolean> value) { }

	internal void set_cachedPosition(Vector3 value) { }

	public void set_ignoreCanvasScaler(bool value) { }

	public virtual void set_raycastTarget(bool value) { }

	public void set_scale(float value) { }

	public void set_scale3D(Vector3 value) { }

	public void set_shrinkByMaterial(bool value) { }

	public void SetParticleSystemInstance(GameObject instance, bool destroyOldParticles) { }

	public void SetParticleSystemInstance(GameObject instance) { }

	public void SetParticleSystemPrefab(GameObject prefab) { }

	[IteratorStateMachine(typeof(<Start>d__64))]
	private IEnumerator Start() { }

	public void Stop() { }

	protected virtual void UpdateGeometry() { }

	protected virtual void UpdateMaterial() { }

	internal void UpdateMaterialProperties(Renderer r, int index) { }

	internal void UpdateMaterialProperties() { }

}


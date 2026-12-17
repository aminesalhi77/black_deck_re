namespace Spine.Unity;

[AddComponentMenu("Spine/SkeletonGraphic (Unity UI Canvas)")]
[DisallowMultipleComponent]
[ExecuteAlways]
[HelpURL("http://esotericsoftware.com/spine-unity#SkeletonGraphic-Component")]
[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(CanvasRenderer), typeof(RectTransform))]
public class SkeletonGraphic : MaskableGraphic, ISkeletonComponent, ISpineComponent, IAnimationStateComponent, ISkeletonAnimation, IHasSkeletonDataAsset
{
	[NullableContext(0)]
	internal sealed class InstructionDelegate : MulticastDelegate
	{

		public InstructionDelegate(object object, IntPtr method) { }

		[NullableContext(1)]
		public override void Invoke(SkeletonRendererInstruction instruction) { }

	}

	[NullableContext(0)]
	internal enum LayoutMode
	{
		None = 0,
		WidthControlsHeight = 1,
		HeightControlsWidth = 2,
		FitInParent = 3,
		EnvelopeParent = 4,
	}

	[NullableContext(0)]
	internal sealed class MeshAssignmentDelegateMultiple : MulticastDelegate
	{

		public MeshAssignmentDelegateMultiple(object object, IntPtr method) { }

		[NullableContext(1)]
		public override void Invoke(int meshCount, Mesh[] meshes, Material[] graphicMaterials, Texture[] textures) { }

	}

	[NullableContext(0)]
	internal sealed class MeshAssignmentDelegateSingle : MulticastDelegate
	{

		public MeshAssignmentDelegateSingle(object object, IntPtr method) { }

		[NullableContext(1)]
		public override void Invoke(Mesh mesh, Material graphicMaterial, Texture texture) { }

	}

	[NullableContext(0)]
	internal sealed class SkeletonRendererDelegate : MulticastDelegate
	{

		public SkeletonRendererDelegate(object object, IntPtr method) { }

		[NullableContext(1)]
		public override void Invoke(SkeletonGraphic skeletonGraphic) { }

	}

	public const string SeparatorPartGameObjectName = "Part"; //Field offset: 0x0
	protected const bool EditReferenceRect = False; //Field offset: 0x0
	public SkeletonDataAsset skeletonDataAsset; //Field offset: 0xD8
	public Material additiveMaterial; //Field offset: 0xE0
	public Material multiplyMaterial; //Field offset: 0xE8
	public Material screenMaterial; //Field offset: 0xF0
	[SpineSkin(null, "skeletonDataAsset", True, False, True)]
	public string initialSkinName; //Field offset: 0xF8
	public bool initialFlipX; //Field offset: 0x100
	public bool initialFlipY; //Field offset: 0x101
	[SpineAnimation(null, "skeletonDataAsset", True, False)]
	public string startingAnimation; //Field offset: 0x108
	public bool startingLoop; //Field offset: 0x110
	public float timeScale; //Field offset: 0x114
	public bool freeze; //Field offset: 0x118
	protected float meshScale; //Field offset: 0x11C
	public LayoutMode layoutScaleMode; //Field offset: 0x120
	[SerializeField]
	protected Vector2 referenceSize; //Field offset: 0x124
	[SerializeField]
	protected float referenceScale; //Field offset: 0x12C
	protected UpdateMode updateMode; //Field offset: 0x130
	public UpdateMode updateWhenInvisible; //Field offset: 0x134
	public bool allowMultipleCanvasRenderers; //Field offset: 0x138
	public List<CanvasRenderer> canvasRenderers; //Field offset: 0x140
	protected List<SkeletonSubmeshGraphic> submeshGraphics; //Field offset: 0x148
	protected int usedRenderersCount; //Field offset: 0x150
	[SerializeField]
	[SpineSlot(null, null, False, True, False)]
	protected String[] separatorSlotNames; //Field offset: 0x158
	public readonly List<Slot> separatorSlots; //Field offset: 0x160
	public bool enableSeparatorSlots; //Field offset: 0x168
	[SerializeField]
	protected List<Transform> separatorParts; //Field offset: 0x170
	public bool updateSeparatorPartLocation; //Field offset: 0x178
	public bool updateSeparatorPartScale; //Field offset: 0x179
	private bool wasUpdatedAfterInit; //Field offset: 0x17A
	private Texture baseTexture; //Field offset: 0x180
	public bool disableMeshAssignmentOnOverride; //Field offset: 0x188
	[CompilerGenerated]
	private MeshAssignmentDelegateSingle assignMeshOverrideSingle; //Field offset: 0x190
	[CompilerGenerated]
	private MeshAssignmentDelegateMultiple assignMeshOverrideMultiple; //Field offset: 0x198
	private readonly Dictionary<Texture, Texture> customTextureOverride; //Field offset: 0x1A0
	private readonly Dictionary<Texture, Material> customMaterialOverride; //Field offset: 0x1A8
	private Texture overrideTexture; //Field offset: 0x1B0
	protected Skeleton skeleton; //Field offset: 0x1B8
	[CompilerGenerated]
	private SkeletonRendererDelegate OnRebuild; //Field offset: 0x1C0
	[CompilerGenerated]
	private InstructionDelegate OnInstructionsPrepared; //Field offset: 0x1C8
	[CompilerGenerated]
	private SkeletonRendererDelegate OnMeshAndMaterialsUpdated; //Field offset: 0x1D0
	protected AnimationState state; //Field offset: 0x1D8
	[SerializeField]
	protected MeshGenerator meshGenerator; //Field offset: 0x1E0
	private DoubleBuffered<SmartMesh> meshBuffers; //Field offset: 0x1E8
	private SkeletonRendererInstruction currentInstructions; //Field offset: 0x1F0
	private readonly ExposedList<Mesh> meshes; //Field offset: 0x1F8
	private readonly ExposedList<Material> usedMaterials; //Field offset: 0x200
	private readonly ExposedList<Texture> usedTextures; //Field offset: 0x208
	[CompilerGenerated]
	private ISkeletonAnimationDelegate OnAnimationRebuild; //Field offset: 0x210
	[CompilerGenerated]
	private UpdateBonesDelegate BeforeApply; //Field offset: 0x218
	[CompilerGenerated]
	private UpdateBonesDelegate UpdateLocal; //Field offset: 0x220
	[CompilerGenerated]
	private UpdateBonesDelegate UpdateWorld; //Field offset: 0x228
	[CompilerGenerated]
	private UpdateBonesDelegate UpdateComplete; //Field offset: 0x230
	[SerializeField]
	protected UpdateTiming updateTiming; //Field offset: 0x238
	[SerializeField]
	protected bool unscaledTime; //Field offset: 0x23C
	[CompilerGenerated]
	private MeshGeneratorDelegate OnPostProcessVertices; //Field offset: 0x240

	private event MeshAssignmentDelegateMultiple assignMeshOverrideMultiple
	{
		[CompilerGenerated]
		private add { } //Length: 160
		[CompilerGenerated]
		private remove { } //Length: 160
	}

	public event MeshAssignmentDelegateMultiple AssignMeshOverrideMultipleRenderers
	{
		 add { } //Length: 52
		 remove { } //Length: 52
	}

	private event MeshAssignmentDelegateSingle assignMeshOverrideSingle
	{
		[CompilerGenerated]
		private add { } //Length: 160
		[CompilerGenerated]
		private remove { } //Length: 160
	}

	public event MeshAssignmentDelegateSingle AssignMeshOverrideSingleRenderer
	{
		 add { } //Length: 52
		 remove { } //Length: 52
	}

	public event UpdateBonesDelegate BeforeApply
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public override event ISkeletonAnimationDelegate OnAnimationRebuild
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event InstructionDelegate OnInstructionsPrepared
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event SkeletonRendererDelegate OnMeshAndMaterialsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event MeshGeneratorDelegate OnPostProcessVertices
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public event SkeletonRendererDelegate OnRebuild
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public override event UpdateBonesDelegate UpdateComplete
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public override event UpdateBonesDelegate UpdateLocal
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public override event UpdateBonesDelegate UpdateWorld
	{
		[CompilerGenerated]
		 add { } //Length: 160
		[CompilerGenerated]
		 remove { } //Length: 160
	}

	public override AnimationState AnimationState
	{
		 get { } //Length: 28
	}

	public Dictionary<Texture, Material> CustomMaterialOverride
	{
		 get { } //Length: 8
	}

	public Dictionary<Texture, Texture> CustomTextureOverride
	{
		 get { } //Length: 8
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	public virtual Texture mainTexture
	{
		 get { } //Length: 120
	}

	public ExposedList<Material> MaterialsMultipleCanvasRenderers
	{
		 get { } //Length: 8
	}

	public ExposedList<Mesh> MeshesMultipleCanvasRenderers
	{
		 get { } //Length: 8
	}

	public MeshGenerator MeshGenerator
	{
		 get { } //Length: 8
	}

	public float MeshScale
	{
		 get { } //Length: 8
	}

	public Texture OverrideTexture
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public List<Transform> SeparatorParts
	{
		 get { } //Length: 8
	}

	public override Skeleton Skeleton
	{
		 get { } //Length: 28
		 set { } //Length: 16
	}

	public SkeletonData SkeletonData
	{
		 get { } //Length: 44
	}

	public override SkeletonDataAsset SkeletonDataAsset
	{
		 get { } //Length: 8
	}

	public ExposedList<Texture> TexturesMultipleCanvasRenderers
	{
		 get { } //Length: 8
	}

	public override bool UnscaledTime
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public UpdateMode UpdateMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override UpdateTiming UpdateTiming
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SkeletonGraphic() { }

	[CompilerGenerated]
	private void add_assignMeshOverrideMultiple(MeshAssignmentDelegateMultiple value) { }

	public void add_AssignMeshOverrideMultipleRenderers(MeshAssignmentDelegateMultiple value) { }

	[CompilerGenerated]
	private void add_assignMeshOverrideSingle(MeshAssignmentDelegateSingle value) { }

	public void add_AssignMeshOverrideSingleRenderer(MeshAssignmentDelegateSingle value) { }

	[CompilerGenerated]
	public void add_BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void add_OnAnimationRebuild(ISkeletonAnimationDelegate value) { }

	[CompilerGenerated]
	public void add_OnInstructionsPrepared(InstructionDelegate value) { }

	[CompilerGenerated]
	public void add_OnMeshAndMaterialsUpdated(SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	public void add_OnPostProcessVertices(MeshGeneratorDelegate value) { }

	[CompilerGenerated]
	public void add_OnRebuild(SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	public override void add_UpdateComplete(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void add_UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void add_UpdateWorld(UpdateBonesDelegate value) { }

	public static SkeletonGraphic AddSkeletonGraphicComponent(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, Material material) { }

	public void AfterAnimationApplied() { }

	protected void ApplyAnimation() { }

	protected virtual void Awake() { }

	public void Clear() { }

	protected void DestroyMeshes() { }

	protected void DisableUnusedCanvasRenderers(int usedCount, bool isInRebuild = false) { }

	protected void DisposeMeshBuffers() { }

	protected void EnsureCanvasRendererCount(int targetCount) { }

	protected void EnsureMeshesCount(int targetCount) { }

	protected void EnsureSeparatorPartCount() { }

	protected void EnsureUsedTexturesAndMaterialsCount(int targetCount) { }

	protected override void FixedUpdate() { }

	public override AnimationState get_AnimationState() { }

	public Dictionary<Texture, Material> get_CustomMaterialOverride() { }

	public Dictionary<Texture, Texture> get_CustomTextureOverride() { }

	public bool get_IsValid() { }

	public virtual Texture get_mainTexture() { }

	public ExposedList<Material> get_MaterialsMultipleCanvasRenderers() { }

	public ExposedList<Mesh> get_MeshesMultipleCanvasRenderers() { }

	public MeshGenerator get_MeshGenerator() { }

	public float get_MeshScale() { }

	public Texture get_OverrideTexture() { }

	public List<Transform> get_SeparatorParts() { }

	public override Skeleton get_Skeleton() { }

	public SkeletonData get_SkeletonData() { }

	public override SkeletonDataAsset get_SkeletonDataAsset() { }

	public ExposedList<Texture> get_TexturesMultipleCanvasRenderers() { }

	public override bool get_UnscaledTime() { }

	public UpdateMode get_UpdateMode() { }

	public override UpdateTiming get_UpdateTiming() { }

	private Vector2 GetCurrentRectSize() { }

	public Mesh GetLastMesh() { }

	protected float GetLayoutScale(LayoutMode mode) { }

	private void HandleOnDemandLoading() { }

	public bool HasMultipleSubmeshInstructions() { }

	public void Initialize(bool overwrite) { }

	protected void InitMeshBuffers() { }

	public void LateUpdate() { }

	protected bool MatchRectTransformMultipleRenderers() { }

	protected bool MatchRectTransformSingleRenderer() { }

	public bool MatchRectTransformWithBounds() { }

	public static SkeletonGraphic NewSkeletonGraphicGameObject(SkeletonDataAsset skeletonDataAsset, Transform parent, Material material) { }

	public void OnBecameInvisible() { }

	public void OnBecameVisible() { }

	protected void OnCullStateChanged(bool culled) { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	public void PrepareInstructionsAndRenderers(bool isInRebuild = false) { }

	protected void PrepareRendererGameObjects(SkeletonRendererInstruction currentInstructions, bool isInRebuild = false) { }

	public void ReapplySeparatorSlotNames() { }

	public virtual void Rebuild(CanvasUpdate update) { }

	[CompilerGenerated]
	private void remove_assignMeshOverrideMultiple(MeshAssignmentDelegateMultiple value) { }

	public void remove_AssignMeshOverrideMultipleRenderers(MeshAssignmentDelegateMultiple value) { }

	[CompilerGenerated]
	private void remove_assignMeshOverrideSingle(MeshAssignmentDelegateSingle value) { }

	public void remove_AssignMeshOverrideSingleRenderer(MeshAssignmentDelegateSingle value) { }

	[CompilerGenerated]
	public void remove_BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void remove_OnAnimationRebuild(ISkeletonAnimationDelegate value) { }

	[CompilerGenerated]
	public void remove_OnInstructionsPrepared(InstructionDelegate value) { }

	[CompilerGenerated]
	public void remove_OnMeshAndMaterialsUpdated(SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	public void remove_OnPostProcessVertices(MeshGeneratorDelegate value) { }

	[CompilerGenerated]
	public void remove_OnRebuild(SkeletonRendererDelegate value) { }

	[CompilerGenerated]
	public override void remove_UpdateComplete(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void remove_UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	public override void remove_UpdateWorld(UpdateBonesDelegate value) { }

	public void set_OverrideTexture(Texture value) { }

	public void set_Skeleton(Skeleton value) { }

	public override void set_UnscaledTime(bool value) { }

	public void set_UpdateMode(UpdateMode value) { }

	public override void set_UpdateTiming(UpdateTiming value) { }

	private void SetRectTransformBounds(Bounds combinedBounds) { }

	public static void SetRectTransformSize(Graphic target, Vector2 size) { }

	public static void SetRectTransformSize(RectTransform targetRectTransform, Vector2 size) { }

	protected void SyncSubmeshGraphicsWithCanvasRenderers() { }

	public void TrimRenderers() { }

	public override void Update() { }

	public override void Update(float deltaTime) { }

	protected void UpdateAnimationStatus(float deltaTime) { }

	protected void UpdateMaterialsMultipleCanvasRenderers(SkeletonRendererInstruction currentInstructions) { }

	public void UpdateMesh() { }

	protected void UpdateMeshMultipleCanvasRenderers(SkeletonRendererInstruction currentInstructions) { }

	protected void UpdateMeshSingleCanvasRenderer(SkeletonRendererInstruction currentInstructions) { }

	public void UpdateMeshToInstructions() { }

	protected void UpdateSeparatorPartParents() { }

}


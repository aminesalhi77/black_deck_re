namespace UnityEngine.Experimental.Rendering;

[Nullable(0)]
[NullableContext(1)]
public static class XRSystem
{
	private static XRLayout s_Layout; //Field offset: 0x0
	private static Func<XRPassCreateInfo, XRPass> s_PassAllocator; //Field offset: 0x8
	private static MSAASamples s_MSAASamples; //Field offset: 0x10
	private static Material s_OcclusionMeshMaterial; //Field offset: 0x18
	private static Material s_MirrorViewMaterial; //Field offset: 0x20
	private static Action<XRLayout, Camera> s_LayoutOverride; //Field offset: 0x28
	public static readonly XRPass emptyPass; //Field offset: 0x30
	[CompilerGenerated]
	private static bool <singlePassAllowed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static FoveatedRenderingCaps <foveatedRenderingCaps>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private static bool <dumpDebugInfo>k__BackingField; //Field offset: 0x40

	public static bool displayActive
	{
		 get { } //Length: 8
	}

	public static bool dumpDebugInfo
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 92
	}

	public static bool isHDRDisplayOutputActive
	{
		 get { } //Length: 8
	}

	public static bool singlePassAllowed
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static XRSystem() { }

	internal static void CreateDefaultLayout(Camera camera) { }

	public static void Dispose() { }

	public static void EndLayout() { }

	public static bool get_displayActive() { }

	[CompilerGenerated]
	public static bool get_dumpDebugInfo() { }

	[CompilerGenerated]
	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	public static bool get_isHDRDisplayOutputActive() { }

	[CompilerGenerated]
	public static bool get_singlePassAllowed() { }

	public static MSAASamples GetDisplayMSAASamples() { }

	public static void Initialize(Func<XRPassCreateInfo, XRPass> passAllocator, Shader occlusionMeshPS, Shader mirrorViewPS) { }

	public static XRLayout NewLayout() { }

	internal static void ReconfigurePass(XRPass xrPass, Camera camera) { }

	private static void RefreshDeviceInfo() { }

	public static void RenderMirrorView(CommandBuffer cmd, Camera camera) { }

	[CompilerGenerated]
	public static void set_dumpDebugInfo(bool value) { }

	[CompilerGenerated]
	public static void set_foveatedRenderingCaps(FoveatedRenderingCaps value) { }

	[CompilerGenerated]
	public static void set_singlePassAllowed(bool value) { }

	public static void SetDisplayMSAASamples(MSAASamples msaaSamples) { }

	internal static void SetDisplayZRange(float zNear, float zFar) { }

	private static void SetLayoutOverride(Action<XRLayout, Camera> action) { }

	public static void SetRenderScale(float renderScale) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSplashScreen (3))]
	private static void XRSystemInit() { }

}


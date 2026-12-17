namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
internal class UIManager : MonoBehaviour
{
	private static bool _isInitializationRequired; //Field offset: 0x0
	[CompilerGenerated]
	private static UIManager <Instance>k__BackingField; //Field offset: 0x8

	public private static UIManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	public UIManager() { }

	[CompilerGenerated]
	public static UIManager get_Instance() { }

	internal static void Init() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	private static void OnAfterSceneLoad() { }

	private void OnApplicationPause(bool pauseStatus) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private static void set_Instance(UIManager value) { }

	private void Update() { }

}


namespace CodeStage.AntiCheat.Common;

[Nullable(0)]
[NullableContext(1)]
public abstract class KeepAliveBehaviour : MonoBehaviour
{
	[CompilerGenerated]
	private static T <Instance>k__BackingField; //Field offset: 0x0
	protected int instancesInScene; //Field offset: 0x0
	[Tooltip("Detector will survive new level (scene) load if checked.")]
	public bool keepAlive; //Field offset: 0x0

	protected static T GetOrCreateInstance
	{
		 get { } //Length: 588
	}

	public static T Instance
	{
		[CompilerGenerated]
		 get { } //Length: 56
		[CompilerGenerated]
		 set { } //Length: 124
	}

	protected KeepAliveBehaviour`1() { }

	protected override void Awake() { }

	protected override void DisposeInternal() { }

	protected static T get_GetOrCreateInstance() { }

	[CompilerGenerated]
	public static T get_Instance() { }

	protected abstract string GetComponentName() { }

	protected override bool Init(T instance, string detectorName) { }

	protected override void OnDestroy() { }

	protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	[CompilerGenerated]
	protected static void set_Instance(T value) { }

	protected override void Start() { }

}


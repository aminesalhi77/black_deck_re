namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public class PlatformController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GameObject, Boolean> <>9__8_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<MonoBehaviour, Boolean> <>9__9_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <activateGameObjects>b__8_0(GameObject go) { }

		[NullableContext(0)]
		internal bool <activateScripts>b__9_0(MonoBehaviour script) { }

	}

	[Header("Configuration")]
	[Tooltip("Selected platforms for the controller.")]
	public List<Platform> Platforms; //Field offset: 0x20
	[Tooltip("Enable or disable the 'Objects' for the selected 'Platforms' (default: true).")]
	public bool Active; //Field offset: 0x28
	[Header("GameObjects")]
	[Tooltip("Selected objects for the controller.")]
	public GameObject[] Objects; //Field offset: 0x30
	[Header("MonoBehaviour Scripts")]
	[Tooltip("Selected scripts for the controller.")]
	public MonoBehaviour[] Scripts; //Field offset: 0x38
	protected Platform currentPlatform; //Field offset: 0x40

	public PlatformController() { }

	protected void activateGameObjects() { }

	protected void activateScripts() { }

	protected override void Awake() { }

	protected void selectPlatform() { }

	private void Start() { }

}


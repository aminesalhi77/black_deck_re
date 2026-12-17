namespace TapjoyUnity.Internal;

public sealed class TapjoyUnityInit : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static UnityAction<Scene, Scene> <>9__1_0; //Field offset: 0x8
		public static UnityAction<Scene, LoadSceneMode> <>9__1_1; //Field offset: 0x10
		public static UnityAction<Scene> <>9__1_2; //Field offset: 0x18
		public static TapjoyFunc<Int32> <>9__1_3; //Field offset: 0x20
		public static TapjoyFunc<SceneCompat> <>9__1_4; //Field offset: 0x28
		public static TapjoyFunc<Int32, SceneCompat> <>9__1_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal void <Awake>b__1_0(Scene oldScene, Scene newScene) { }

		internal void <Awake>b__1_1(Scene scene, LoadSceneMode mode) { }

		internal void <Awake>b__1_2(Scene scene) { }

		internal int <Awake>b__1_3() { }

		internal SceneCompat <Awake>b__1_4() { }

		internal SceneCompat <Awake>b__1_5(int index) { }

	}

	private static bool initialized; //Field offset: 0x0

	public TapjoyUnityInit() { }

	private void Awake() { }

	private static SceneCompat Wrap(Scene scene) { }

}


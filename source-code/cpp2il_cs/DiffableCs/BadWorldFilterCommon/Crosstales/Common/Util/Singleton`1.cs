namespace Crosstales.Common.Util;

[DisallowMultipleComponent]
[Nullable(0)]
[NullableContext(1)]
public abstract class Singleton : MonoBehaviour
{
	public static string PrefabPath; //Field offset: 0x0
	public static string GameObjectName; //Field offset: 0x0
	protected static T instance; //Field offset: 0x0
	private static readonly object lockObj; //Field offset: 0x0
	[SerializeField]
	[Tooltip("Don't destroy gameobject during scene switches (default: false).")]
	private bool dontDestroy; //Field offset: 0x0

	public bool DontDestroy
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	public static T Instance
	{
		 get { } //Length: 748
		 set { } //Length: 428
	}

	private static Singleton`1() { }

	protected Singleton`1() { }

	protected override void Awake() { }

	public static void CreateInstance(bool searchExistingGameObject = true, bool deleteExistingInstance = false) { }

	public static void DeleteInstance() { }

	public bool get_DontDestroy() { }

	public static T get_Instance() { }

	protected override void OnApplicationQuit() { }

	protected override void OnDestroy() { }

	public void set_DontDestroy(bool value) { }

	protected static void set_Instance(T value) { }

}


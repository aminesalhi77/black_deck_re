namespace SRF.Components;

[Nullable(0)]
[NullableContext(1)]
public abstract class SRAutoSingleton : SRMonoBehaviour
{
	private static T _instance; //Field offset: 0x0

	public static bool HasInstance
	{
		 get { } //Length: 140
	}

	public static T Instance
	{
		[DebuggerStepThrough]
		 get { } //Length: 464
	}

	protected SRAutoSingleton`1() { }

	protected override void Awake() { }

	public static bool get_HasInstance() { }

	[DebuggerStepThrough]
	public static T get_Instance() { }

	private void OnApplicationQuit() { }

	protected override void OnEnable() { }

}


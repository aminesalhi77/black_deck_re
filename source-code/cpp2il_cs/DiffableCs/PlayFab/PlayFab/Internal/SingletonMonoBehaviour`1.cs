namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public class SingletonMonoBehaviour : MonoBehaviour
{
	private static T _instance; //Field offset: 0x0
	protected bool initialized; //Field offset: 0x0

	public static T instance
	{
		 get { } //Length: 88
	}

	public SingletonMonoBehaviour`1() { }

	public override void Awake() { }

	public static void CreateInstance() { }

	public static T get_instance() { }

	protected override void Initialize() { }

}


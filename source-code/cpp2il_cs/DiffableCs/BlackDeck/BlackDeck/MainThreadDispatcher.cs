namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class MainThreadDispatcher : MonoBehaviour
{
	[CompilerGenerated]
	private static int <ThreadId>k__BackingField; //Field offset: 0x0
	private static readonly Queue<Action> _queue; //Field offset: 0x8
	private static readonly object _lock; //Field offset: 0x10

	public private static int ThreadId
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	private static MainThreadDispatcher() { }

	public MainThreadDispatcher() { }

	private void Awake() { }

	public static void Enqueue(Action action) { }

	[CompilerGenerated]
	public static int get_ThreadId() { }

	[CompilerGenerated]
	private static void set_ThreadId(int value) { }

	private void Update() { }

}


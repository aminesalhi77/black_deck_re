//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftEventLoggerScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<String, Int32, String> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <UpdateStatusUI>b__6_0(string msg, int index) { }

	}

	private static List<String> eventMessages; //Field offset: 0x0
	private const int maxMessages = 50; //Field offset: 0x0
	private static string storedText; //Field offset: 0x8

	private static HelpshiftEventLoggerScript() { }

	public HelpshiftEventLoggerScript() { }

	public static void AddEventMessage(string message) { }

	public void CloseEventLogger() { }

	private void OnEnable() { }

	public static void UpdateEventData() { }

	private static void UpdateStatusUI() { }

}


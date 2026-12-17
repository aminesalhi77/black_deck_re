namespace UnityEngine.ResourceManagement.Diagnostics;

[Nullable(0)]
[NullableContext(1)]
public class DiagnosticEventCollector : MonoBehaviour
{
	private static DiagnosticEventCollector s_Collector; //Field offset: 0x0

	public static Guid PlayerConnectionGuid
	{
		 get { } //Length: 8
	}

	public DiagnosticEventCollector() { }

	public static DiagnosticEventCollector FindOrCreateGlobalInstance() { }

	public static Guid get_PlayerConnectionGuid() { }

	public void PostEvent(DiagnosticEvent diagnosticEvent) { }

	public static bool RegisterEventHandler(Action<DiagnosticEvent> handler, bool register, bool create) { }

	public void UnregisterEventHandler(Action<DiagnosticEvent> handler) { }

}


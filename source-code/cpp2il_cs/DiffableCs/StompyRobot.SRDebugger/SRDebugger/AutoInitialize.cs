namespace SRDebugger;

public static class AutoInitialize
{
	private const RuntimeInitializeLoadType InitializeLoadType = 4; //Field offset: 0x0

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterSceneLoad (0))]
	public static void OnLoad() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	public static void OnLoadBeforeScene() { }

}


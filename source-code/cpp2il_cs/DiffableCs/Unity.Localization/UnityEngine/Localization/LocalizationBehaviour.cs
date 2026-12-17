namespace UnityEngine.Localization;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class LocalizationBehaviour : ComponentSingleton<LocalizationBehaviour>
{
	private const long k_MaxMsPerUpdate = 10; //Field offset: 0x0
	private const bool k_DisableThrottling = False; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"frame", "handle"})]
	private Queue<ValueTuple`2<Int32, AsyncOperationHandle>> m_ReleaseQueue; //Field offset: 0x20

	public LocalizationBehaviour() { }

	private void DoReleaseNextFrame(AsyncOperationHandle handle) { }

	public static void ForceRelease() { }

	protected virtual string GetGameObjectName() { }

	private void LateUpdate() { }

	public static void ReleaseNextFrame(AsyncOperationHandle handle) { }

	private static long TimeSinceStartupMs() { }

}


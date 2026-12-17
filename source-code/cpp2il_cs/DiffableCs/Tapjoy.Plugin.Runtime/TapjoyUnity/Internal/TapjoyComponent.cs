namespace TapjoyUnity.Internal;

[Nullable(0)]
[NullableContext(1)]
public class TapjoyComponent : MonoBehaviour
{
	[Nullable(0)]
	private struct InternalEvent
	{
		public InternalEventType type; //Field offset: 0x0
		public string data; //Field offset: 0x8

		public InternalEvent(InternalEventType _type, string _data) { }

	}

	[NullableContext(0)]
	private enum InternalEventType
	{
		RemovePlacement = 0,
		RemoveActionRequest = 1,
	}

	private const string GAME_OBJECT_NAME = "TapjoyUnity"; //Field offset: 0x0
	private const string DISABLE_ADVERTISING_ID_CHECK = "TJC_OPTION_DISABLE_ADVERTISING_ID_CHECK"; //Field offset: 0x0
	private static bool applicationPaused; //Field offset: 0x0
	private static bool isConnecting; //Field offset: 0x1
	private static bool triedConnecting; //Field offset: 0x2
	private static PlatformSettings app; //Field offset: 0x8
	private static GameObject singletonGameObject; //Field offset: 0x10
	private static Queue events; //Field offset: 0x18
	private Dictionary<String, Object> lastConnectFlags; //Field offset: 0x20
	[HideInInspector]
	public TapjoySettings settings; //Field offset: 0x28

	private static TapjoyComponent() { }

	public TapjoyComponent() { }

	private void Awake() { }

	private bool ConnectInternal(Dictionary<String, Object> connectFlags) { }

	internal bool ConnectManually() { }

	internal bool ConnectManually(string sdkKey) { }

	internal bool ConnectManually(string sdkKey, Dictionary<String, Object> flags) { }

	private void EnsureSingleton() { }

	public static TapjoyComponent FindInstance() { }

	private void HandleOnConnectFailed(int code, string message) { }

	private void HandleOnConnectSuccess() { }

	private void HandleOnConnectWarning(int code, string message) { }

	private void OnApiBindingSet() { }

	private void OnApplicationPause(bool paused) { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	private void OnNativeConnectCallback(string commaDelimitedMessage) { }

	private void OnNativeCurrencyCallback(string commaDelimitedMessage) { }

	private void OnNativeOfferwallDiscoverCallback(string commaDelimitedMessage) { }

	private void OnNativePlacementCallback(string commaDelimitedMessage) { }

	private void OnNativeSetUserIDCallback(string commaDelimitedMessage) { }

	internal void Reconnect() { }

	public static void RemoveActionRequest(string requestID) { }

	public static void RemovePlacement(string placementID) { }

	private void Start() { }

	private void Update() { }

}


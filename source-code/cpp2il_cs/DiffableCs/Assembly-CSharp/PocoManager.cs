//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class PocoManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public TcpClientState internalClient; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal TcpClientState <server_Received>b__0(string n, TcpClientState o) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		[Nullable(0)]
		public TcpClientState client; //Field offset: 0x10
		[Nullable(0)]
		public PocoManager <>4__this; //Field offset: 0x18

		public <>c__DisplayClass26_0() { }

		internal void <Update>b__0(string msg) { }

	}

	[NullableContext(0)]
	private class RPC : Attribute
	{

		public RPC() { }

	}

	public const int versionCode = 6; //Field offset: 0x0
	[CompilerGenerated]
	private Action<String> MessageReceived; //Field offset: 0x20
	public int port; //Field offset: 0x28
	private bool mRunning; //Field offset: 0x2C
	public AsyncTcpServer server; //Field offset: 0x30
	public PocoListenersBase pocoListenersBase; //Field offset: 0x38
	private RPCParser rpc; //Field offset: 0x40
	private SimpleProtocolFilter prot; //Field offset: 0x48
	private UnityDumper dumper; //Field offset: 0x50
	private ConcurrentDictionary<String, TcpClientState> inbox; //Field offset: 0x58
	private Dictionary<String, Int64> debugProfilingData; //Field offset: 0x60

	public event Action<String> MessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	public PocoManager() { }

	[CompilerGenerated]
	public void add_MessageReceived(Action<String> value) { }

	private void Awake() { }

	[RPC]
	private object Dump(List<Object> param) { }

	[RPC]
	private object GetDebugProfilingData(List<Object> param) { }

	[RPC]
	private object GetScreenSize(List<Object> param) { }

	[RPC]
	private object GetSDKVersion(List<Object> param) { }

	private void OnApplicationQuit() { }

	private void OnDestroy() { }

	[CompilerGenerated]
	public void remove_MessageReceived(Action<String> value) { }

	[RPC]
	private object Screenshot(List<Object> param) { }

	[RPC]
	private object SendMessage(List<Object> param) { }

	private static void server_ClientConnected(object sender, TcpClientConnectedEventArgs e) { }

	private static void server_ClientDisconnected(object sender, TcpClientDisconnectedEventArgs e) { }

	private void server_Received(object sender, TcpDatagramReceivedEventArgs<Byte[]> e) { }

	[RPC]
	private object SetText(List<Object> param) { }

	public void stopListening() { }

	private void Update() { }

}


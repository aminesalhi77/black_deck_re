namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class LiveRequestManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<LiveRequestPayerPrediction> onRequestResult; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <RequestPayerPrediction>b__0(string requestResult) { }

	}

	[CompilerGenerated]
	private static readonly LiveRequestManager <Instance>k__BackingField; //Field offset: 0x0

	public static LiveRequestManager Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static LiveRequestManager() { }

	public LiveRequestManager() { }

	[CompilerGenerated]
	public static LiveRequestManager get_Instance() { }

	public void RequestLiveServer(string requestName, string requestData, Action<String> onRequestResult) { }

	public void RequestPayerPrediction(Action<LiveRequestPayerPrediction> onRequestResult) { }

}


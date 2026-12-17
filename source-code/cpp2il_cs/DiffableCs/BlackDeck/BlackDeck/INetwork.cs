namespace BlackDeck;

[NullableContext(1)]
public interface INetwork : IModuleInitialize, IModule
{

	public event Action<NetworkEventType, IError> OnNetworkEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[NotNull]
	public NetworkBackendApi API
	{
		 get { } //Length: 0
	}

	public NetworkContext Context
	{
		 get { } //Length: 0
	}

	[NotNull]
	public NetworkBackendApi Nakama
	{
		 get { } //Length: 0
	}

	[NotNull]
	public NetworkBackendApi PlayFab
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnNetworkEvent(Action<NetworkEventType, IError> value) { }

	public NetworkBackendApi get_API() { }

	public NetworkContext get_Context() { }

	public NetworkBackendApi get_Nakama() { }

	public NetworkBackendApi get_PlayFab() { }

	[CompilerGenerated]
	public void remove_OnNetworkEvent(Action<NetworkEventType, IError> value) { }

	public UniTask<TRequest> RequestStart(TRequest request, CancellationToken token) { }

	public UniTask<TRequest> RequestStartNoQueue(TRequest request, CancellationToken token) { }

	public void SetContext(NetworkContext context) { }

	public void Setup() { }

}


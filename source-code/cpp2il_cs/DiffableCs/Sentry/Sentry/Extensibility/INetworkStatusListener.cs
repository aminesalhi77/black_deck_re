namespace Sentry.Extensibility;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[NullableContext(1)]
public interface INetworkStatusListener
{

	public bool Online
	{
		 get { } //Length: 0
	}

	public bool get_Online() { }

	public Task WaitForNetworkOnlineAsync(CancellationToken cancellationToken) { }

}


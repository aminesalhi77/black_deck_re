using System.Collections.Generic;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Features;

internal abstract class AuthProvider : IAuthProvider
{
	public abstract ConfigEnums.LoginProviderType Type { get; }

	public bool IsMain => false;

	public string LastToken { get; protected set; }

	public virtual string Icon => null;

	public abstract bool IsInit { get; }

	public abstract bool IsAuth { get; }

	public NetworkError Error { get; protected set; }

	public virtual bool IsCanceled => false;

	public Dictionary<string, object> AnalyticsValue { get; }

	public abstract UniTask<string> GetToken(CancellationToken cancellationToken);

	public abstract void Init(bool force);

	public abstract UniTask Auth(bool force, CancellationToken token);

	internal virtual void Logout()
	{
	}

	internal virtual void Cancel()
	{
	}

	internal void Accept()
	{
	}

	public bool HasLinked(NetworkPlayer accountInfo)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

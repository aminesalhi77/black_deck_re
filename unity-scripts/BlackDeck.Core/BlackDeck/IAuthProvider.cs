using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;

namespace BlackDeck;

public interface IAuthProvider
{
	ConfigEnums.LoginProviderType Type { get; }

	bool IsInit { get; }

	bool IsAuth { get; }

	bool IsCanceled { get; }

	string LastToken { get; }

	string Icon { get; }

	[NotNull]
	Dictionary<string, object> AnalyticsValue { get; }

	UniTask<string> GetToken(CancellationToken cancellationToken);
}

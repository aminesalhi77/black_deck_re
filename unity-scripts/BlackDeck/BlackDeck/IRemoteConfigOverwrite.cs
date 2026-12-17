using System.Collections.Generic;

namespace BlackDeck;

public interface IRemoteConfigOverwrite : IModule
{
	string OverwriteIdPrefsKey { get; }

	IEnumerable<string> ConfigsName { get; }

	string? GetOverwriteId(int index);

	void Apply(SayKitRemoteConfig remoteConfig);
}

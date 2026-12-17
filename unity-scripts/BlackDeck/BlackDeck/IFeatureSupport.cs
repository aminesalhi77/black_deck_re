using System;

namespace BlackDeck;

public interface IFeatureSupport : IFeature
{
	int NewMessageCounter { get; }

	event Action OnNewMessageCounterChanged;

	void Initialize();

	void ShowSupport(string reason = null, string description = null);
}

using System.Collections.Generic;
using BlackDeck.UI;
using Sentry;

namespace BlackDeck;

public interface IFeatureSentry : IFeature
{
	void Init();

	void AddShownPopup(string type);

	void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows);

	void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows);

	ITransactionTracer StartTrace(string stepName);

	void TrySendError(string message);

	void SendButtonClick(string buttonName);
}

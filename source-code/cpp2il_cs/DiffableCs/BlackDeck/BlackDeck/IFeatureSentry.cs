namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureSentry : IFeature
{

	public void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public void AddShownPopup(string type) { }

	public void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows) { }

	public void Init() { }

	public void SendButtonClick(string buttonName) { }

	public ITransactionTracer StartTrace(string stepName) { }

	public void TrySendError(string message) { }

}


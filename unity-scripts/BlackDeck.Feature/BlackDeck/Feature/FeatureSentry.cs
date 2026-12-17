using System.Collections.Generic;
using BlackDeck.Features;
using BlackDeck.UI;
using Sentry;

namespace BlackDeck.Feature;

public sealed class FeatureSentry : FeatureBase, IFeatureSentry, IFeature
{
	private const string SENTRY_DNS = "https://bb0c8ab88460693d928caa61bda177b2@o4509071602024448.ingest.us.sentry.io/4509072196894720";

	private IFeatureTutorial _featureTutorial;

	private IFeatureGuilds _featureGuild;

	private IFeatureGuildWar _featureGuildWar;

	private IFeatureTimer _featureTimer;

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void Init()
	{
	}

	public void AddShownPopup(string type)
	{
	}

	public void AddShownScreen(IReadOnlyList<ICleanNameProvider> openedWindows)
	{
	}

	public void AddClosedScreen(IReadOnlyList<ICleanNameProvider> openedWindows)
	{
	}

	public ITransactionTracer StartTrace(string stepName)
	{
		return null;
	}

	public void TrySendError(string message)
	{
	}

	public void SendButtonClick(string buttonName)
	{
	}

	private void ConfigureOpenedWindowsContext(List<string> openedWindows)
	{
	}

	private void InvokeOnLogin(IEventBase eventBase)
	{
	}

	private void InvokeOnMissionsChanged(IEventBase eventBase)
	{
	}

	private void ConfigGuildContext()
	{
	}

	private void InvokeOnTimerUpdated()
	{
	}

	private void InvokeOnResourceChanged(IEventBase eventBase)
	{
	}

	private void ToggleSdk(bool enabled)
	{
	}

	private void InitSdk(string dsn)
	{
	}
}

using System.Collections.Generic;
using BlackDeck.UI;

namespace BlackDeck.Features;

public sealed class FeatureDeepLink : FeatureBase, IFeatureDeepLink, IFeature
{
	private IFeatureTutorial _featureTutorial;

	private IFeatureMainMenu _featureMainMenu;

	private DeepLinkDispatcher _dispatcher;

	private string _pendingDeepLink;

	private HashSet<string> _lockWindows;

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	public void ProcessDeepLink()
	{
	}

	public void ProcessDeepLink(string deepLink)
	{
	}

	private void OnDeepLinkActivated(string url)
	{
	}

	private void OnAfterCloseWindow(IBaseWindow window)
	{
	}
}

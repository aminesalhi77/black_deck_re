namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
public sealed class FeatureDeepLink : FeatureBase, IFeatureDeepLink, IFeature
{
	private IFeatureTutorial _featureTutorial; //Field offset: 0x10
	private IFeatureMainMenu _featureMainMenu; //Field offset: 0x18
	private DeepLinkDispatcher _dispatcher; //Field offset: 0x20
	private string _pendingDeepLink; //Field offset: 0x28
	private HashSet<String> _lockWindows; //Field offset: 0x30

	public FeatureDeepLink() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <ProcessDeepLink>b__8_0(IBaseWindow window) { }

	private void OnAfterCloseWindow(IBaseWindow window) { }

	private void OnDeepLinkActivated(string url) { }

	public virtual void OnDispose() { }

	public virtual void OnInitialized() { }

	public override void ProcessDeepLink() { }

	public override void ProcessDeepLink(string deepLink) { }

}


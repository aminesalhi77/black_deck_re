namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class ViewHierarchyEventProcessor : ISentryEventProcessorWithHint, ISentryEventProcessor
{
	private readonly SentryUnityOptions _options; //Field offset: 0x10

	public ViewHierarchyEventProcessor(SentryUnityOptions sentryOptions) { }

	internal Byte[] CaptureViewHierarchy() { }

	internal void CreateNode(int remainingDepth, int maxChildCount, ViewHierarchyNode parentNode, Transform transform) { }

	internal ViewHierarchy CreateViewHierarchy(int maxRootGameObjectCount, int maxChildCount, int maxDepth) { }

	public override SentryEvent Process(SentryEvent event) { }

	public override SentryEvent Process(SentryEvent event, SentryHint hint) { }

}


namespace System.Diagnostics;

[EventSource(Name = "Microsoft-Diagnostics-DiagnosticSource")]
[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2113:ReflectionToRequiresUnreferencedCode", Justification = "In EventSource, EnsureDescriptorsInitialized's use of GetType preserves methods on Delegate and MulticastDelegate because the nested type OverrideEventProvider's base type EventProvider defines a delegate. This includes Delegate and MulticastDelegate methods which require unreferenced code, but EnsureDescriptorsInitialized does not access these members and is safe to call.")]
[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2115:ReflectionToDynamicallyAccessedMembers", Justification = "In EventSource, EnsureDescriptorsInitialized's use of GetType preserves methods on Delegate and MulticastDelegate because the nested type OverrideEventProvider's base type EventProvider defines a delegate. This includes Delegate and MulticastDelegate methods which have dynamically accessed members requirements, but EnsureDescriptorsInitialized does not access these members and is safe to call.")]
internal sealed class DiagnosticSourceEventSource : EventSource
{
	internal static class Keywords
	{
		public const EventKeywords Messages = 1; //Field offset: 0x0
		public const EventKeywords Events = 2; //Field offset: 0x0
		public const EventKeywords IgnoreShortCutKeywords = 2048; //Field offset: 0x0
		public const EventKeywords AspNetCoreHosting = 4096; //Field offset: 0x0
		public const EventKeywords EntityFrameworkCoreCommands = 8192; //Field offset: 0x0

	}

	public static DiagnosticSourceEventSource Log; //Field offset: 0x0
	private readonly string AspNetCoreHostingKeywordValue; //Field offset: 0x20
	private readonly string EntityFrameworkCoreCommandsKeywordValue; //Field offset: 0x28

	private static DiagnosticSourceEventSource() { }

	private DiagnosticSourceEventSource() { }

}


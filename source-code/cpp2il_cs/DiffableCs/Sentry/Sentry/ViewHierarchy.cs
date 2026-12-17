namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public sealed class ViewHierarchy : ISentryJsonSerializable
{
	[CompilerGenerated]
	private string <RenderingSystem>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<ViewHierarchyNode> <Windows>k__BackingField; //Field offset: 0x18

	public string RenderingSystem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public List<ViewHierarchyNode> Windows
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ViewHierarchy(string renderingSystem) { }

	[CompilerGenerated]
	public string get_RenderingSystem() { }

	[CompilerGenerated]
	public List<ViewHierarchyNode> get_Windows() { }

	[CompilerGenerated]
	public void set_RenderingSystem(string value) { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}


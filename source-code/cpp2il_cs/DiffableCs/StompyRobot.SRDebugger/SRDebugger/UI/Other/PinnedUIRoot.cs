namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class PinnedUIRoot : SRMonoBehaviourEx
{
	[RequiredField]
	public Canvas Canvas; //Field offset: 0x30
	[RequiredField]
	public RectTransform Container; //Field offset: 0x38
	[RequiredField]
	public DockConsoleController DockConsoleController; //Field offset: 0x40
	[RequiredField]
	public GameObject Options; //Field offset: 0x48
	[RequiredField]
	public FlowLayoutGroup OptionsLayoutGroup; //Field offset: 0x50
	[RequiredField]
	public GameObject Profiler; //Field offset: 0x58
	[RequiredField]
	public HandleManager ProfilerHandleManager; //Field offset: 0x60
	[RequiredField]
	public VerticalLayoutGroup ProfilerVerticalLayoutGroup; //Field offset: 0x68

	public PinnedUIRoot() { }

}


namespace SRDebugger.UI;

[Nullable(0)]
[NullableContext(1)]
public class DebugPanelRoot : SRMonoBehaviourEx
{
	[RequiredField]
	public Canvas Canvas; //Field offset: 0x30
	[RequiredField]
	public CanvasGroup CanvasGroup; //Field offset: 0x38
	[RequiredField]
	public DebuggerTabController TabController; //Field offset: 0x40

	public DebugPanelRoot() { }

	public void Close() { }

	public void CloseAndDestroy() { }

}


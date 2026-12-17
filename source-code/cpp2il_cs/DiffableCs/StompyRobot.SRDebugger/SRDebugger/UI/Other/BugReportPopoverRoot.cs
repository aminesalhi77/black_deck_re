namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class BugReportPopoverRoot : SRMonoBehaviourEx
{
	[RequiredField]
	public CanvasGroup CanvasGroup; //Field offset: 0x30
	[RequiredField]
	public RectTransform Container; //Field offset: 0x38

	public BugReportPopoverRoot() { }

}


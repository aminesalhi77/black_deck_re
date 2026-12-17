namespace SRDebugger.UI.Tabs;

public class BugReportTabController : SRMonoBehaviourEx, IEnableTab
{
	[Nullable(1)]
	[RequiredField]
	public BugReportSheetController BugReportSheetPrefab; //Field offset: 0x30
	[Nullable(1)]
	[RequiredField]
	public RectTransform Container; //Field offset: 0x38

	public override bool IsEnabled
	{
		 get { } //Length: 220
	}

	public BugReportTabController() { }

	public override bool get_IsEnabled() { }

	private void ScreenshotComplete() { }

	protected virtual void Start() { }

	private void TakingScreenshot() { }

}


namespace SRDebugger.UI.Tabs;

[Nullable(0)]
[NullableContext(1)]
public class InfoTabController : SRMonoBehaviourEx
{
	public const char Tick = '\u2713'; //Field offset: 0x0
	public const char Cross = '\uD7'; //Field offset: 0x0
	public const string NameColor = "#BCBCBC"; //Field offset: 0x0
	private Dictionary<String, InfoBlock> _infoBlocks; //Field offset: 0x30
	[RequiredField]
	public InfoBlock InfoBlockPrefab; //Field offset: 0x38
	[RequiredField]
	public RectTransform LayoutContainer; //Field offset: 0x40
	[RequiredField]
	public FlashGraphic ToggleButton; //Field offset: 0x48
	private bool _updateEveryFrame; //Field offset: 0x50

	public InfoTabController() { }

	public void ActivateRefreshEveryFrame() { }

	private InfoBlock CreateBlock(string title) { }

	private void FillInfoBlock(InfoBlock block, IList<InfoEntry> info) { }

	private void InternalRefresh() { }

	protected virtual void OnEnable() { }

	public void Refresh() { }

	protected virtual void Update() { }

}


namespace SRDebugger.UI.Controls;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ConsoleEntryView : SRMonoBehaviourEx, IVirtualView
{
	public const string ConsoleBlobInfo = "Console_Info_Blob"; //Field offset: 0x0
	public const string ConsoleBlobWarning = "Console_Warning_Blob"; //Field offset: 0x0
	public const string ConsoleBlobError = "Console_Error_Blob"; //Field offset: 0x0
	private int _count; //Field offset: 0x30
	private bool _hasCount; //Field offset: 0x34
	private ConsoleEntry _prevData; //Field offset: 0x38
	private RectTransform _rectTransform; //Field offset: 0x40
	[RequiredField]
	public Text Count; //Field offset: 0x48
	[RequiredField]
	public CanvasGroup CountContainer; //Field offset: 0x50
	[RequiredField]
	public StyleComponent ImageStyle; //Field offset: 0x58
	[RequiredField]
	public Text Message; //Field offset: 0x60
	[RequiredField]
	public Text StackTrace; //Field offset: 0x68

	public ConsoleEntryView() { }

	protected virtual void Awake() { }

	public override void SetDataContext(object data) { }

}


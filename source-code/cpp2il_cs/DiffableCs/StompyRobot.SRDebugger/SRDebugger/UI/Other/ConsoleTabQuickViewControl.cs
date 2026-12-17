namespace SRDebugger.UI.Other;

[Nullable(0)]
[NullableContext(1)]
public class ConsoleTabQuickViewControl : SRMonoBehaviourEx
{
	private const int Max = 1000; //Field offset: 0x0
	private static readonly string MaxString; //Field offset: 0x0
	private int _prevErrorCount; //Field offset: 0x30
	private int _prevInfoCount; //Field offset: 0x34
	private int _prevWarningCount; //Field offset: 0x38
	[Import]
	public IConsoleService ConsoleService; //Field offset: 0x40
	[RequiredField]
	public Text ErrorCountText; //Field offset: 0x48
	[RequiredField]
	public Text InfoCountText; //Field offset: 0x50
	[RequiredField]
	public Text WarningCountText; //Field offset: 0x58

	private static ConsoleTabQuickViewControl() { }

	public ConsoleTabQuickViewControl() { }

	protected virtual void Awake() { }

	private static bool HasChanged(int newCount, ref int oldCount, int max) { }

	protected virtual void Update() { }

}


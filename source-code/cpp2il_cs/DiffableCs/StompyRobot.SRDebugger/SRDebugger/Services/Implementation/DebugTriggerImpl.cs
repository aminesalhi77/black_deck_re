namespace SRDebugger.Services.Implementation;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Service(typeof(IDebugTriggerService))]
public class DebugTriggerImpl : SRServiceBase<IDebugTriggerService>, IDebugTriggerService
{
	private PinAlignment _position; //Field offset: 0x30
	private TriggerRoot _trigger; //Field offset: 0x38
	private IConsoleService _consoleService; //Field offset: 0x40
	private bool _showErrorNotification; //Field offset: 0x48

	public override bool IsEnabled
	{
		 get { } //Length: 148
		 set { } //Length: 216
	}

	public override PinAlignment Position
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public override bool ShowErrorNotification
	{
		 get { } //Length: 8
		 set { } //Length: 620
	}

	public DebugTriggerImpl() { }

	protected virtual void Awake() { }

	private void CreateTrigger() { }

	public override bool get_IsEnabled() { }

	public override PinAlignment get_Position() { }

	public override bool get_ShowErrorNotification() { }

	private static void OnActiveSceneChanged(Scene s1, Scene s2) { }

	protected virtual void OnDestroy() { }

	private void OnError(IConsoleService console) { }

	private void OnTriggerButtonClick() { }

	public override void set_IsEnabled(bool value) { }

	public override void set_Position(PinAlignment value) { }

	public override void set_ShowErrorNotification(bool value) { }

	private static void SetTriggerPosition(RectTransform t, PinAlignment position) { }

}


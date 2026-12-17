namespace SRDebugger.Services.Implementation;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Service(typeof(IPinEntryService))]
public class PinEntryServiceImpl : SRServiceBase<IPinEntryService>, IPinEntryService
{
	private PinEntryCompleteCallback _callback; //Field offset: 0x30
	private bool _isVisible; //Field offset: 0x38
	private PinEntryControl _pinControl; //Field offset: 0x40
	private readonly List<Int32> _requiredPin; //Field offset: 0x48

	public override bool IsShowingKeypad
	{
		 get { } //Length: 8
	}

	public PinEntryServiceImpl() { }

	protected virtual void Awake() { }

	public override bool get_IsShowingKeypad() { }

	private void Load() { }

	private void PinControlOnComplete(IList<Int32> result, bool didCancel) { }

	public override void ShowPinEntry(IReadOnlyList<Int32> requiredPin, string message, PinEntryCompleteCallback callback, bool allowCancel = true) { }

	private void VerifyPin(IReadOnlyList<Int32> pin) { }

}


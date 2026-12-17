namespace SRDebugger.Services;

[NullableContext(1)]
public interface IPinEntryService
{

	public bool IsShowingKeypad
	{
		 get { } //Length: 0
	}

	public bool get_IsShowingKeypad() { }

	public void ShowPinEntry(IReadOnlyList<Int32> requiredPin, string message, PinEntryCompleteCallback callback, bool allowCancel = true) { }

}


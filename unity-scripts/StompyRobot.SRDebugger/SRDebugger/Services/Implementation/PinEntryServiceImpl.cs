using System.Collections.Generic;
using SRDebugger.UI.Controls;
using SRF.Service;

namespace SRDebugger.Services.Implementation;

[Service(typeof(IPinEntryService))]
public class PinEntryServiceImpl : SRServiceBase<IPinEntryService>, IPinEntryService
{
	private PinEntryCompleteCallback _callback;

	private bool _isVisible;

	private PinEntryControl _pinControl;

	private readonly List<int> _requiredPin;

	public bool IsShowingKeypad => false;

	public void ShowPinEntry(IReadOnlyList<int> requiredPin, string message, PinEntryCompleteCallback callback, bool allowCancel = true)
	{
	}

	protected override void Awake()
	{
	}

	private void Load()
	{
	}

	private void PinControlOnComplete(IList<int> result, bool didCancel)
	{
	}

	private void VerifyPin(IReadOnlyList<int> pin)
	{
	}
}

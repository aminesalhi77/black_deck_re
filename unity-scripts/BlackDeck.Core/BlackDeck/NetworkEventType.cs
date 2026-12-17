using System;

namespace BlackDeck;

[Serializable]
public enum NetworkEventType
{
	WaitShow = 0,
	WaitHide = 1,
	ErrorUpdate = 2,
	ErrorReLogin = 3,
	ErrorInfo = 4,
	ErrorRetry = 5,
	CanIgnoreError = 6,
	RequestIsOk = 7
}

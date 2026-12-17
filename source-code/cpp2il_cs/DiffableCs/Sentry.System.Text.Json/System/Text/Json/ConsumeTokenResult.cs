namespace System.Text.Json;

internal enum ConsumeTokenResult
{
	Success = 0,
	NotEnoughDataRollBackState = 1,
	IncompleteNoRollBackNecessary = 2,
}


using System.Threading;
using UnityEngine;

namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncAudioFilterReadTrigger : AsyncTriggerBase<(float[] data, int channels)>
{
	private void OnAudioFilterRead(float[] data, int channels)
	{
	}

	public IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler()
	{
		return null;
	}

	public IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler(CancellationToken cancellationToken)
	{
		return null;
	}

	public UniTask<(float[], int)> OnAudioFilterReadAsync()
	{
		return default;
	}

	public UniTask<(float[], int)> OnAudioFilterReadAsync(CancellationToken cancellationToken)
	{
		return default;
	}
}

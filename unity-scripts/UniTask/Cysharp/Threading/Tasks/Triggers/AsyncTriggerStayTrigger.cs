using System.Threading;
using UnityEngine;

namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncTriggerStayTrigger : AsyncTriggerBase<Collider>
{
	private void OnTriggerStay(Collider other)
	{
	}

	public IAsyncOnTriggerStayHandler GetOnTriggerStayAsyncHandler()
	{
		return null;
	}

	public IAsyncOnTriggerStayHandler GetOnTriggerStayAsyncHandler(CancellationToken cancellationToken)
	{
		return null;
	}

	public UniTask<Collider> OnTriggerStayAsync()
	{
		return default;
	}

	public UniTask<Collider> OnTriggerStayAsync(CancellationToken cancellationToken)
	{
		return default;
	}
}

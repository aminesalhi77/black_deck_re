using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Cysharp.Threading.Tasks.Triggers;

[DisallowMultipleComponent]
public sealed class AsyncScrollTrigger : AsyncTriggerBase<PointerEventData>, IScrollHandler, IEventSystemHandler
{
	void IScrollHandler.OnScroll(PointerEventData eventData)
	{
	}

	public IAsyncOnScrollHandler GetOnScrollAsyncHandler()
	{
		return null;
	}

	public IAsyncOnScrollHandler GetOnScrollAsyncHandler(CancellationToken cancellationToken)
	{
		return null;
	}

	public UniTask<PointerEventData> OnScrollAsync()
	{
		return default;
	}

	public UniTask<PointerEventData> OnScrollAsync(CancellationToken cancellationToken)
	{
		return default;
	}
}

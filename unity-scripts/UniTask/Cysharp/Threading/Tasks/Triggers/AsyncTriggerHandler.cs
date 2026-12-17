using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks.Sources;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.ParticleSystemJobs;

namespace Cysharp.Threading.Tasks.Triggers;

public sealed class AsyncTriggerHandler<T> : IAsyncOneShotTrigger, IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, ITriggerHandler<T>, IDisposable, IAsyncFixedUpdateHandler, IAsyncLateUpdateHandler, IAsyncOnAnimatorIKHandler, IAsyncOnAnimatorMoveHandler, IAsyncOnApplicationFocusHandler, IAsyncOnApplicationPauseHandler, IAsyncOnApplicationQuitHandler, IAsyncOnAudioFilterReadHandler, IAsyncOnBecameInvisibleHandler, IAsyncOnBecameVisibleHandler, IAsyncOnBeforeTransformParentChangedHandler, IAsyncOnCanvasGroupChangedHandler, IAsyncOnCollisionEnterHandler, IAsyncOnCollisionEnter2DHandler, IAsyncOnCollisionExitHandler, IAsyncOnCollisionExit2DHandler, IAsyncOnCollisionStayHandler, IAsyncOnCollisionStay2DHandler, IAsyncOnControllerColliderHitHandler, IAsyncOnDisableHandler, IAsyncOnDrawGizmosHandler, IAsyncOnDrawGizmosSelectedHandler, IAsyncOnEnableHandler, IAsyncOnGUIHandler, IAsyncOnJointBreakHandler, IAsyncOnJointBreak2DHandler, IAsyncOnParticleCollisionHandler, IAsyncOnParticleSystemStoppedHandler, IAsyncOnParticleTriggerHandler, IAsyncOnParticleUpdateJobScheduledHandler, IAsyncOnPostRenderHandler, IAsyncOnPreCullHandler, IAsyncOnPreRenderHandler, IAsyncOnRectTransformDimensionsChangeHandler, IAsyncOnRectTransformRemovedHandler, IAsyncOnRenderImageHandler, IAsyncOnRenderObjectHandler, IAsyncOnServerInitializedHandler, IAsyncOnTransformChildrenChangedHandler, IAsyncOnTransformParentChangedHandler, IAsyncOnTriggerEnterHandler, IAsyncOnTriggerEnter2DHandler, IAsyncOnTriggerExitHandler, IAsyncOnTriggerExit2DHandler, IAsyncOnTriggerStayHandler, IAsyncOnTriggerStay2DHandler, IAsyncOnValidateHandler, IAsyncOnWillRenderObjectHandler, IAsyncResetHandler, IAsyncUpdateHandler, IAsyncOnBeginDragHandler, IAsyncOnCancelHandler, IAsyncOnDeselectHandler, IAsyncOnDragHandler, IAsyncOnDropHandler, IAsyncOnEndDragHandler, IAsyncOnInitializePotentialDragHandler, IAsyncOnMoveHandler, IAsyncOnPointerClickHandler, IAsyncOnPointerDownHandler, IAsyncOnPointerEnterHandler, IAsyncOnPointerExitHandler, IAsyncOnPointerUpHandler, IAsyncOnScrollHandler, IAsyncOnSelectHandler, IAsyncOnSubmitHandler, IAsyncOnUpdateSelectedHandler
{
	private static Action<object> cancellationCallback;

	private readonly AsyncTriggerBase<T> trigger;

	private CancellationToken cancellationToken;

	private CancellationTokenRegistration registration;

	private bool isDisposed;

	private bool callOnce;

	private UniTaskCompletionSourceCore<T> core;

	ITriggerHandler<T> ITriggerHandler<T>.Prev
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
		[CompilerGenerated]
		set
		{
		}
	}

	ITriggerHandler<T> ITriggerHandler<T>.Next
	{
		[CompilerGenerated]
		get
		{
			return null;
		}
		[CompilerGenerated]
		set
		{
		}
	}

	UniTask IAsyncOneShotTrigger.OneShotAsync()
	{
		return default;
	}

	internal AsyncTriggerHandler(AsyncTriggerBase<T> trigger, bool callOnce)
	{
	}

	internal AsyncTriggerHandler(AsyncTriggerBase<T> trigger, CancellationToken cancellationToken, bool callOnce)
	{
	}

	private static void CancellationCallback(object state)
	{
	}

	public void Dispose()
	{
	}

	T IUniTaskSource<T>.GetResult(short token)
	{
		return default;
	}

	void ITriggerHandler<T>.OnNext(T value)
	{
	}

	void ITriggerHandler<T>.OnCompleted()
	{
	}

	void IUniTaskSource.GetResult(short token)
	{
	}

	UniTaskStatus IUniTaskSource.GetStatus(short token)
	{
		return UniTaskStatus.Pending;
	}

	UniTaskStatus IUniTaskSource.UnsafeGetStatus()
	{
		return UniTaskStatus.Pending;
	}

	void IUniTaskSource.OnCompleted(Action<object> continuation, object state, short token)
	{
	}

	UniTask IAsyncFixedUpdateHandler.FixedUpdateAsync()
	{
		return default;
	}

	UniTask IAsyncLateUpdateHandler.LateUpdateAsync()
	{
		return default;
	}

	UniTask<int> IAsyncOnAnimatorIKHandler.OnAnimatorIKAsync()
	{
		return default;
	}

	UniTask IAsyncOnAnimatorMoveHandler.OnAnimatorMoveAsync()
	{
		return default;
	}

	UniTask<bool> IAsyncOnApplicationFocusHandler.OnApplicationFocusAsync()
	{
		return default;
	}

	UniTask<bool> IAsyncOnApplicationPauseHandler.OnApplicationPauseAsync()
	{
		return default;
	}

	UniTask IAsyncOnApplicationQuitHandler.OnApplicationQuitAsync()
	{
		return default;
	}

	UniTask<(float[], int)> IAsyncOnAudioFilterReadHandler.OnAudioFilterReadAsync()
	{
		return default;
	}

	UniTask IAsyncOnBecameInvisibleHandler.OnBecameInvisibleAsync()
	{
		return default;
	}

	UniTask IAsyncOnBecameVisibleHandler.OnBecameVisibleAsync()
	{
		return default;
	}

	UniTask IAsyncOnBeforeTransformParentChangedHandler.OnBeforeTransformParentChangedAsync()
	{
		return default;
	}

	UniTask IAsyncOnCanvasGroupChangedHandler.OnCanvasGroupChangedAsync()
	{
		return default;
	}

	UniTask<Collision> IAsyncOnCollisionEnterHandler.OnCollisionEnterAsync()
	{
		return default;
	}

	UniTask<Collision2D> IAsyncOnCollisionEnter2DHandler.OnCollisionEnter2DAsync()
	{
		return default;
	}

	UniTask<Collision> IAsyncOnCollisionExitHandler.OnCollisionExitAsync()
	{
		return default;
	}

	UniTask<Collision2D> IAsyncOnCollisionExit2DHandler.OnCollisionExit2DAsync()
	{
		return default;
	}

	UniTask<Collision> IAsyncOnCollisionStayHandler.OnCollisionStayAsync()
	{
		return default;
	}

	UniTask<Collision2D> IAsyncOnCollisionStay2DHandler.OnCollisionStay2DAsync()
	{
		return default;
	}

	UniTask<ControllerColliderHit> IAsyncOnControllerColliderHitHandler.OnControllerColliderHitAsync()
	{
		return default;
	}

	UniTask IAsyncOnDisableHandler.OnDisableAsync()
	{
		return default;
	}

	UniTask IAsyncOnDrawGizmosHandler.OnDrawGizmosAsync()
	{
		return default;
	}

	UniTask IAsyncOnDrawGizmosSelectedHandler.OnDrawGizmosSelectedAsync()
	{
		return default;
	}

	UniTask IAsyncOnEnableHandler.OnEnableAsync()
	{
		return default;
	}

	UniTask IAsyncOnGUIHandler.OnGUIAsync()
	{
		return default;
	}

	UniTask<float> IAsyncOnJointBreakHandler.OnJointBreakAsync()
	{
		return default;
	}

	UniTask<Joint2D> IAsyncOnJointBreak2DHandler.OnJointBreak2DAsync()
	{
		return default;
	}

	UniTask<GameObject> IAsyncOnParticleCollisionHandler.OnParticleCollisionAsync()
	{
		return default;
	}

	UniTask IAsyncOnParticleSystemStoppedHandler.OnParticleSystemStoppedAsync()
	{
		return default;
	}

	UniTask IAsyncOnParticleTriggerHandler.OnParticleTriggerAsync()
	{
		return default;
	}

	UniTask<ParticleSystemJobData> IAsyncOnParticleUpdateJobScheduledHandler.OnParticleUpdateJobScheduledAsync()
	{
		return default;
	}

	UniTask IAsyncOnPostRenderHandler.OnPostRenderAsync()
	{
		return default;
	}

	UniTask IAsyncOnPreCullHandler.OnPreCullAsync()
	{
		return default;
	}

	UniTask IAsyncOnPreRenderHandler.OnPreRenderAsync()
	{
		return default;
	}

	UniTask IAsyncOnRectTransformDimensionsChangeHandler.OnRectTransformDimensionsChangeAsync()
	{
		return default;
	}

	UniTask IAsyncOnRectTransformRemovedHandler.OnRectTransformRemovedAsync()
	{
		return default;
	}

	UniTask<(RenderTexture, RenderTexture)> IAsyncOnRenderImageHandler.OnRenderImageAsync()
	{
		return default;
	}

	UniTask IAsyncOnRenderObjectHandler.OnRenderObjectAsync()
	{
		return default;
	}

	UniTask IAsyncOnServerInitializedHandler.OnServerInitializedAsync()
	{
		return default;
	}

	UniTask IAsyncOnTransformChildrenChangedHandler.OnTransformChildrenChangedAsync()
	{
		return default;
	}

	UniTask IAsyncOnTransformParentChangedHandler.OnTransformParentChangedAsync()
	{
		return default;
	}

	UniTask<Collider> IAsyncOnTriggerEnterHandler.OnTriggerEnterAsync()
	{
		return default;
	}

	UniTask<Collider2D> IAsyncOnTriggerEnter2DHandler.OnTriggerEnter2DAsync()
	{
		return default;
	}

	UniTask<Collider> IAsyncOnTriggerExitHandler.OnTriggerExitAsync()
	{
		return default;
	}

	UniTask<Collider2D> IAsyncOnTriggerExit2DHandler.OnTriggerExit2DAsync()
	{
		return default;
	}

	UniTask<Collider> IAsyncOnTriggerStayHandler.OnTriggerStayAsync()
	{
		return default;
	}

	UniTask<Collider2D> IAsyncOnTriggerStay2DHandler.OnTriggerStay2DAsync()
	{
		return default;
	}

	UniTask IAsyncOnValidateHandler.OnValidateAsync()
	{
		return default;
	}

	UniTask IAsyncOnWillRenderObjectHandler.OnWillRenderObjectAsync()
	{
		return default;
	}

	UniTask IAsyncResetHandler.ResetAsync()
	{
		return default;
	}

	UniTask IAsyncUpdateHandler.UpdateAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnBeginDragHandler.OnBeginDragAsync()
	{
		return default;
	}

	UniTask<BaseEventData> IAsyncOnCancelHandler.OnCancelAsync()
	{
		return default;
	}

	UniTask<BaseEventData> IAsyncOnDeselectHandler.OnDeselectAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnDragHandler.OnDragAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnDropHandler.OnDropAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnEndDragHandler.OnEndDragAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnInitializePotentialDragHandler.OnInitializePotentialDragAsync()
	{
		return default;
	}

	UniTask<AxisEventData> IAsyncOnMoveHandler.OnMoveAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnPointerClickHandler.OnPointerClickAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnPointerDownHandler.OnPointerDownAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnPointerEnterHandler.OnPointerEnterAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnPointerExitHandler.OnPointerExitAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnPointerUpHandler.OnPointerUpAsync()
	{
		return default;
	}

	UniTask<PointerEventData> IAsyncOnScrollHandler.OnScrollAsync()
	{
		return default;
	}

	UniTask<BaseEventData> IAsyncOnSelectHandler.OnSelectAsync()
	{
		return default;
	}

	UniTask<BaseEventData> IAsyncOnSubmitHandler.OnSubmitAsync()
	{
		return default;
	}

	UniTask<BaseEventData> IAsyncOnUpdateSelectedHandler.OnUpdateSelectedAsync()
	{
		return default;
	}
}

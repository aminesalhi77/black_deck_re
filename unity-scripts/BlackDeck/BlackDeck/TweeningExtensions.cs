using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck;

public static class TweeningExtensions
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAsyncWaitForCompletion_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Tween t;

		public CancellationToken token;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public static TweenerCore<Color, Color, ColorOptions> Fade(this Image target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<float, float, FloatOptions> Fade(this CanvasGroup target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Color, Color, ColorOptions> Fade(this Graphic target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(this Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> Scale(this Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> Move(this Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMove(this Transform target, Vector3 endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector2, Vector2, VectorOptions> AnchorPosY(this RectTransform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3, VectorOptions> LocalMoveY(this Transform target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> Rotate(this Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Quaternion, Vector3, QuaternionOptions> LocalRotate(this Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakeRotation(this Transform target, float duration, float strength = 90f, int vibrato = 10, float randomness = 90f, bool fadeOut = true, bool ignoreZAxis = false, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> ShakePosition(this Transform target, float duration, float strength = 1f, int vibrato = 10, float randomness = 90f, TweenCallback action = null, bool ignoreZAxis = true, bool fadeOut = true, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<float, float, FloatOptions> Float(this Material target, float endValue, string property, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<float, float, FloatOptions> Value(this Slider target, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static TweenerCore<float, float, FloatOptions> Float(DOGetter<float> getter, DOSetter<float> setter, float endValue, float duration, TweenCallback action = null, bool animation = true)
	{
		return null;
	}

	public static Tween DelayedCall(float delay, TweenCallback callback, bool ignoreTimeScale)
	{
		return null;
	}

	public static bool IsTweenActive(this Tween tween)
	{
		return false;
	}

	public static void TryKill(this Tween tween)
	{
	}

	[AsyncStateMachine(typeof(_003CAsyncWaitForCompletion_003Ed__19))]
	public static UniTask AsyncWaitForCompletion(this Tween t, CancellationToken token)
	{
		return default;
	}
}

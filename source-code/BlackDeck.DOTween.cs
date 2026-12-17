using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace DG.Tweening
{
	public static class DOTweenModuleAudio
	{
		public static TweenerCore<float, float, FloatOptions> DOFade(AudioSource target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> DOPitch(AudioSource target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> DOSetFloat(AudioMixer target, string floatName, float endValue, float duration)
		{
			throw null;
		}

		public static int DOComplete(AudioMixer target, bool withCallbacks = false)
		{
			throw null;
		}

		public static int DOKill(AudioMixer target, bool complete = false)
		{
			throw null;
		}

		public static int DOFlip(AudioMixer target)
		{
			throw null;
		}

		public static int DOGoto(AudioMixer target, float to, bool andPlay = false)
		{
			throw null;
		}

		public static int DOPause(AudioMixer target)
		{
			throw null;
		}

		public static int DOPlay(AudioMixer target)
		{
			throw null;
		}

		public static int DOPlayBackwards(AudioMixer target)
		{
			throw null;
		}

		public static int DOPlayForward(AudioMixer target)
		{
			throw null;
		}

		public static int DORestart(AudioMixer target)
		{
			throw null;
		}

		public static int DORewind(AudioMixer target)
		{
			throw null;
		}

		public static int DOSmoothRewind(AudioMixer target)
		{
			throw null;
		}

		public static int DOTogglePause(AudioMixer target)
		{
			throw null;
		}
	}
	public static class DOTweenModuleUI
	{
		public static class Utils
		{
			public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
			{
				throw null;
			}
		}

		public static TweenerCore<float, float, FloatOptions> DOFade(CanvasGroup target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(Graphic target, Color endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(Graphic target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(Image target, Color endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(Image target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> DOFillAmount(Image target, float endValue, float duration)
		{
			throw null;
		}

		public static Sequence DOGradientColor(Image target, Gradient gradient, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOFlexibleSize(LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOMinSize(LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPreferredSize(LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(Outline target, Color endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(Outline target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOScale(Outline target, Vector2 endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPos(RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosX(RectTransform target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorPosY(RectTransform target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3D(RectTransform target, Vector3 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DX(RectTransform target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DY(RectTransform target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOAnchorPos3DZ(RectTransform target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMax(RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOAnchorMin(RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivot(RectTransform target, Vector2 endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotX(RectTransform target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOPivotY(RectTransform target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOSizeDelta(RectTransform target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static Tweener DOPunchAnchorPos(RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
		{
			throw null;
		}

		public static Tweener DOShakeAnchorPos(RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			throw null;
		}

		public static Tweener DOShakeAnchorPos(RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
		{
			throw null;
		}

		public static Sequence DOJumpAnchorPos(RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
		{
			throw null;
		}

		public static Tweener DONormalizedPos(ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static Tweener DOHorizontalNormalizedPos(ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static Tweener DOVerticalNormalizedPos(ScrollRect target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<float, float, FloatOptions> DOValue(Slider target, float endValue, float duration, bool snapping = false)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOColor(Text target, Color endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<int, int, NoOptions> DOCounter(Text target, int fromValue, int endValue, float duration, bool addThousandsSeparator = true, CultureInfo culture = null)
		{
			throw null;
		}

		public static TweenerCore<Color, Color, ColorOptions> DOFade(Text target, float endValue, float duration)
		{
			throw null;
		}

		public static TweenerCore<string, string, StringOptions> DOText(Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = null)
		{
			throw null;
		}

		public static Tweener DOBlendableColor(Graphic target, Color endValue, float duration)
		{
			throw null;
		}

		public static Tweener DOBlendableColor(Image target, Color endValue, float duration)
		{
			throw null;
		}

		public static Tweener DOBlendableColor(Text target, Color endValue, float duration)
		{
			throw null;
		}
	}
	public static class DOTweenModuleUnityVersion
	{
		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForCompletion>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForElapsedLoops>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			public int elapsedLoops;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForKill>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForPosition>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			public float position;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForRewind>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <AsyncWaitForStart>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder <>t__builder;

			public Tween t;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static Sequence DOGradientColor(Material target, Gradient gradient, float duration)
		{
			throw null;
		}

		public static Sequence DOGradientColor(Material target, Gradient gradient, string property, float duration)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForCompletion(Tween t, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForRewind(Tween t, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForKill(Tween t, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForElapsedLoops(Tween t, int elapsedLoops, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForPosition(Tween t, float position, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static CustomYieldInstruction WaitForStart(Tween t, bool returnCustomYieldInstruction)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOOffset(Material target, Vector2 endValue, int propertyID, float duration)
		{
			throw null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> DOTiling(Material target, Vector2 endValue, int propertyID, float duration)
		{
			throw null;
		}

		public static Task AsyncWaitForCompletion(Tween t)
		{
			throw null;
		}

		public static Task AsyncWaitForRewind(Tween t)
		{
			throw null;
		}

		public static Task AsyncWaitForKill(Tween t)
		{
			throw null;
		}

		public static Task AsyncWaitForElapsedLoops(Tween t, int elapsedLoops)
		{
			throw null;
		}

		public static Task AsyncWaitForPosition(Tween t, float position)
		{
			throw null;
		}

		public static Task AsyncWaitForStart(Tween t)
		{
			throw null;
		}
	}
	public static class DOTweenCYInstruction
	{
		public class WaitForCompletion : CustomYieldInstruction
		{
			private readonly Tween t;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForCompletion(Tween tween)
			{
				throw null;
			}
		}

		public class WaitForRewind : CustomYieldInstruction
		{
			private readonly Tween t;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForRewind(Tween tween)
			{
				throw null;
			}
		}

		public class WaitForKill : CustomYieldInstruction
		{
			private readonly Tween t;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForKill(Tween tween)
			{
				throw null;
			}
		}

		public class WaitForElapsedLoops : CustomYieldInstruction
		{
			private readonly Tween t;

			private readonly int elapsedLoops;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForElapsedLoops(Tween tween, int elapsedLoops)
			{
				throw null;
			}
		}

		public class WaitForPosition : CustomYieldInstruction
		{
			private readonly Tween t;

			private readonly float position;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForPosition(Tween tween, float position)
			{
				throw null;
			}
		}

		public class WaitForStart : CustomYieldInstruction
		{
			private readonly Tween t;

			public override bool keepWaiting
			{
				get
				{
					throw null;
				}
			}

			public WaitForStart(Tween tween)
			{
				throw null;
			}
		}
	}
	public static class DOTweenModuleUtils
	{
		public static class Physics
		{
			public static void SetOrientationOnPath(PathOptions options, Tween t, Quaternion newRot, Transform trans)
			{
				throw null;
			}

			public static bool HasRigidbody2D(Component target)
			{
				throw null;
			}

			public static bool HasRigidbody(Component target)
			{
				throw null;
			}

			public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
			{
				throw null;
			}
		}

		private static bool _initialized;

		public static void Init()
		{
			throw null;
		}

		private static void Preserver()
		{
			throw null;
		}
	}
}

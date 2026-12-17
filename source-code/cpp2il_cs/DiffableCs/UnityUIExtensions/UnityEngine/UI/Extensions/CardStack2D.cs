namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class CardStack2D : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <ButtonCooldown>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(0)]
		private object <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public CardStack2D <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		[DebuggerHidden]
		public <ButtonCooldown>d__14(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public static bool canUseHorizontalAxis; //Field offset: 0x0
	[SerializeField]
	private float cardMoveSpeed; //Field offset: 0x20
	[SerializeField]
	private float buttonCooldownTime; //Field offset: 0x24
	[SerializeField]
	private int cardZMultiplier; //Field offset: 0x28
	[SerializeField]
	private bool useDefaultUsedXPos; //Field offset: 0x2C
	[SerializeField]
	private int usedCardXPos; //Field offset: 0x30
	[SerializeField]
	private KeyCode leftButton; //Field offset: 0x34
	[SerializeField]
	private KeyCode rightButton; //Field offset: 0x38
	[SerializeField]
	private Transform[] cards; //Field offset: 0x40
	private int cardArrayOffset; //Field offset: 0x48
	private Vector3[] cardPositions; //Field offset: 0x50
	private int xPowerDifference; //Field offset: 0x58

	private static CardStack2D() { }

	public CardStack2D() { }

	[IteratorStateMachine(typeof(<ButtonCooldown>d__14))]
	private IEnumerator ButtonCooldown() { }

	private void Start() { }

	private void Update() { }

}


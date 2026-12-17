namespace BlackDeck.UI;

public class CardAnimationSpeedController : IDisposable
{
	internal sealed class SetAnimationSpeed : MulticastDelegate
	{

		public SetAnimationSpeed(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(float animationSpeed, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke(float animationSpeed) { }

	}

	[Nullable(1)]
	private IFeatureBattle _featureBattle; //Field offset: 0x10
	[Nullable(1)]
	private SetAnimationSpeed _setAnimationSpeed; //Field offset: 0x18

	public CardAnimationSpeedController() { }

	public override void Dispose() { }

	[NullableContext(1)]
	public void Init(SetAnimationSpeed setAnimationSpeed) { }

	private void SetAnimationSpeedInternal(float animationSpeed) { }

	private void UpdateAnimationSpeed() { }

}


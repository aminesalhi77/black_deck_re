namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SpineAnimationCard : PoolElement
{
	[SerializeField]
	private SkeletonGraphic skeleton; //Field offset: 0x50
	[SerializeField]
	private string animationIdle; //Field offset: 0x58
	[SerializeField]
	private string animationAttackIn; //Field offset: 0x60
	[SerializeField]
	private string animationAttackLoop; //Field offset: 0x68
	[SerializeField]
	private string animationAttackOut; //Field offset: 0x70
	private CardAnimationSpeedController _animationSpeedController; //Field offset: 0x78

	public SpineAnimationCard() { }

	private void OnAttackInComplete(TrackEntry trackEntry) { }

	private void OnAttackOutComplete(TrackEntry trackEntry) { }

	public virtual void OnCreate() { }

	public virtual void OnGetInPool() { }

	public void PlayAttackIn() { }

	private void PlayAttackLoop() { }

	public void PlayAttackOut() { }

	private void PlayIdle() { }

	public virtual void ResetElement() { }

	private void SetAnimationSpeed(float animationSpeed) { }

}


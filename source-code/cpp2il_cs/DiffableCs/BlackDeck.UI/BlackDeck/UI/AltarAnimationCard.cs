namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AltarAnimationCard : PoolElement
{
	[SerializeField]
	private Animator animator; //Field offset: 0x50
	private CardAnimationSpeedController _animationSpeedController; //Field offset: 0x58

	public AltarAnimationCard() { }

	public virtual void OnCreate() { }

	public virtual void OnGetInPool() { }

	public virtual void ResetElement() { }

	private void SetAnimationSpeed(float animationSpeed) { }

}


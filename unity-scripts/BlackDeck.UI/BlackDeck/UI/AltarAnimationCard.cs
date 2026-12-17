using UnityEngine;

namespace BlackDeck.UI;

public class AltarAnimationCard : PoolElement
{
	[SerializeField]
	private Animator animator;

	private CardAnimationSpeedController _animationSpeedController;

	public override void OnCreate()
	{
	}

	public override void OnGetInPool()
	{
	}

	public override void ResetElement()
	{
	}

	private void SetAnimationSpeed(float animationSpeed)
	{
	}
}

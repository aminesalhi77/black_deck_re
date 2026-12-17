using Spine;
using Spine.Unity;
using UnityEngine;

namespace BlackDeck.UI;

public class SpineAnimationCard : PoolElement
{
	[SerializeField]
	private SkeletonGraphic skeleton;

	[SerializeField]
	private string animationIdle;

	[SerializeField]
	private string animationAttackIn;

	[SerializeField]
	private string animationAttackLoop;

	[SerializeField]
	private string animationAttackOut;

	private CardAnimationSpeedController _animationSpeedController;

	public override void OnCreate()
	{
	}

	public override void OnGetInPool()
	{
	}

	private void SetAnimationSpeed(float animationSpeed)
	{
	}

	public override void ResetElement()
	{
	}

	private void PlayIdle()
	{
	}

	public void PlayAttackIn()
	{
	}

	private void OnAttackInComplete(TrackEntry trackEntry)
	{
	}

	private void PlayAttackLoop()
	{
	}

	public void PlayAttackOut()
	{
	}

	private void OnAttackOutComplete(TrackEntry trackEntry)
	{
	}
}

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattleCardUIDaggerEffect : BaseElement
{
	[SerializeField]
	private RectTransform daggerImageRect;

	[SerializeField]
	private Image daggerImage;

	[SerializeField]
	private FixDirectionShadow fixDirectionShadow;

	[SerializeField]
	[Space]
	private float swingAngle;

	[SerializeField]
	private float swingDuration;

	[SerializeField]
	private float appearDuration;

	[SerializeField]
	private float rotateDuration;

	private Tween _rotationTween;

	private Tween _swingTween;

	public void StartSwing(ConfigEnums.BattleTeamType selfTeamType, RectTransform target)
	{
	}

	public void StopSwing()
	{
	}

	public override void ResetElement()
	{
	}

	private void ResetSwing(bool force = true)
	{
	}

	private void StartRotateAnimation(float angleZ, bool shouldScale)
	{
	}

	private void StartSwingAnimation(float angleZ)
	{
	}
}

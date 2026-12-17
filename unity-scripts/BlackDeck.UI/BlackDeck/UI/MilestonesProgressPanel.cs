using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class MilestonesProgressPanel<TMilestonePoint> : BaseElement where TMilestonePoint : notnull, MilestonePoint
{
	[SerializeField]
	protected EffectScroll scrollRect;

	[SerializeField]
	protected HorizontalLayoutGroup layoutGroup;

	[SerializeField]
	[Space]
	protected RectTransform pointsContainer;

	[SerializeField]
	[Space]
	protected Slider progressSlider;

	[SerializeField]
	[Space]
	protected float progressSliderMinSize;

	[SerializeField]
	protected float progressSliderMinStepSize;

	private bool _isScrollRect;

	protected readonly List<TMilestonePoint> milestonePoints;

	protected float progressSliderSize;

	protected abstract string ElementPoolTag { get; }

	public override void OnCreate()
	{
	}

	public virtual void Setup(IEnumerable<IDataModelMission> milestones)
	{
	}

	public new virtual void ResetElement()
	{
	}

	protected TMilestonePoint AddMilestonePoint(IDataModelMission mission, float progress)
	{
		return null;
	}

	protected void ScrollTo(int milestoneIndex)
	{
	}
}

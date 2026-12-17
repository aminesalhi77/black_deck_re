using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class AbilityProgressPanel : BaseElement
{
	[SerializeField]
	private RectTransform progressRect;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject activeState;

	[SerializeField]
	private ParticlePlay fx;

	[SerializeField]
	private float border;

	[SerializeField]
	private float space;

	private readonly List<ProgressFill> _progresses;

	public void SetProgress(int counter, int totalCount)
	{
	}

	private void ResetProgress()
	{
	}

	public override void ResetElement()
	{
	}
}

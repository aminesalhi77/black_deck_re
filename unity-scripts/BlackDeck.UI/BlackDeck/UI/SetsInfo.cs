using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class SetsInfo : BaseElement
{
	[SerializeField]
	private Transform setInfoIconsRoot;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject noneState;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureRank _featureRank;

	private IDeckCard _deckCard;

	private readonly List<SetInfoIcon> _setInfoIcons;

	private bool _isArtifactsLocked;

	private bool _isNoneState;

	private Tween _animationTween;

	private int _animationIndex;

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}

	public void Refresh()
	{
	}

	public void OnInfoTap()
	{
	}

	public void StartAnimation(int index)
	{
	}

	private void ProcessAnimation()
	{
	}

	private void ResetAnimation()
	{
	}
}

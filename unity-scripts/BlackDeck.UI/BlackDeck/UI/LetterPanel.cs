using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class LetterPanel : PoolElement
{
	[SerializeField]
	private GameObject iconReadState;

	[SerializeField]
	private GameObject iconUnreadState;

	[SerializeField]
	private GameObject rewardsState;

	[SerializeField]
	private GameObject disabledState;

	[SerializeField]
	private GameObject newState;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TimerBarUI timerBar;

	[SerializeField]
	private Transform rewardsRoot;

	[SerializeField]
	private int maxRewards;

	private IFeatureMail _featureMail;

	private IFeatureTimer _featureTimer;

	private IFeatureRewards _featureRewards;

	private IFeatureLiveOps _featureLiveOps;

	private IDataModelLetter _dataLetter;

	private readonly List<GameItem> _items;

	public string LetterId => null;

	public void Setup(IDataModelLetter dataLetter)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnTap()
	{
	}

	private void UpdateInfo(IDataModelLetter dataLetter)
	{
	}

	private void UpdateTimer()
	{
	}
}

using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class SegmentAction : ISegmentAction
{
	[SerializeField]
	private ESegmentActionType actionType;

	[SerializeField]
	private string modifierID;

	[SerializeField]
	private string offerName;

	[SerializeField]
	private float weightModifier;

	[SerializeField]
	private int delay;

	[SerializeField]
	private string triggerID;

	[SerializeField]
	private string statistic;

	[SerializeField]
	private int statisitcValue;

	[SerializeField]
	private string offerGroup;

	public ESegmentActionType ActionType => ESegmentActionType.ScheduleStatisticReset;

	public string ModifierID => null;

	public string OfferName => null;

	public float WeightModifier => 0f;

	public int Delay => 0;

	public string TriggerID => null;

	public string Statistic => null;

	public int StatisticValue => 0;

	public string OfferGroup => null;
}

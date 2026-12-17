using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSegment : IDataSegment
{
	[SerializeField]
	private string id;

	[SerializeField]
	private List<DataSegmentConditionsGroup> groups;

	[SerializeField]
	private List<SegmentAction> onSegmetnEnterActions;

	[SerializeField]
	private List<SegmentAction> onSegmetnLeftActions;

	[SerializeField]
	private bool isPaymentSegment;

	public string ID => null;

	public IReadOnlyList<IDataSegmentConditionsGroup> Groups => null;

	public IReadOnlyList<ISegmentAction> OnSegmetnEnterActions => null;

	public IReadOnlyList<ISegmentAction> OnSegmetnLeftActions => null;

	public bool IsPaymentSegment => false;
}

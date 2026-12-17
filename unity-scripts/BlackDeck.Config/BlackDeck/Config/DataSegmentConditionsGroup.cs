using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSegmentConditionsGroup : IDataSegmentConditionsGroup
{
	[SerializeField]
	private List<DataSegmentCondition> conditionsions;

	public IReadOnlyList<IDataSegmentCondition> Conditionsions => null;
}

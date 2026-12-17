using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DataSegmentsConfig", menuName = "ScriptableObject/DataSegmentsConfig")]
public class DataSegmentsConfig : BaseConfig, IConfigDataSegments
{
	[SerializeField]
	private List<DataSegment> segments;

	public IReadOnlyList<IDataSegment> Segments => null;
}

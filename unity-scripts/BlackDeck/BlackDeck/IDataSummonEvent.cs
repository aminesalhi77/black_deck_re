using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IDataSummonEvent
{
	string ID { get; }

	string AbsStartDateStr { get; }

	int CycleHrs { get; }

	int DurationHrs { get; }

	string LocalizeKeyName { get; }

	string BannerImageID { get; }

	Color DescriptionColor { get; }

	IReadOnlyList<IDataSummonCard> SummonCard { get; }

	IReadOnlyList<IDataSummonItem> SummonWeights { get; }

	IDataPrice PriceX1 { get; }

	IDataPrice PriceX10 { get; }

	IReadOnlyList<double> GroupChances { get; }

	IReadOnlyList<string> GroupChancesID { get; }
}

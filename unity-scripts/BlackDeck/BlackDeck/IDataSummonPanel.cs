using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IDataSummonPanel
{
	string NamePanel { get; }

	Color BackgroundColor { get; }

	Color ShadowColor { get; }

	Color ImageShadowColor { get; }

	ConfigEnums.TimerStyleType TimerStyleType { get; }

	IReadOnlyList<IDataSummonCard> SummonCards { get; }
}

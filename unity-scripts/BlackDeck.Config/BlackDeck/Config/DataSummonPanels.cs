using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class DataSummonPanels : IDataSummonPanel
{
	[SerializeField]
	private string namePanel;

	[Space]
	[SerializeField]
	private Color backgroundColor;

	[SerializeField]
	private Color shadowColor;

	[SerializeField]
	private Color imageShadowColor;

	[Space]
	[SerializeField]
	private ConfigEnums.TimerStyleType timerStyleType;

	[SerializeField]
	[Space]
	private List<DataSummonCard> summonCards;

	public string NamePanel => null;

	public Color BackgroundColor => default;

	public Color ShadowColor => default;

	public Color ImageShadowColor => default;

	public ConfigEnums.TimerStyleType TimerStyleType => ConfigEnums.TimerStyleType.TypeGray;

	public IReadOnlyList<IDataSummonCard> SummonCards => null;

	internal void SetSummonCards(IEnumerable<DataSummonCard> cards)
	{
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataSummonEvent : IDataSummonEvent
{
	[SerializeField]
	private string id;

	[Space]
	[SerializeField]
	private string absStartDateStr;

	[SerializeField]
	private int cycleHrs;

	[SerializeField]
	private int durationHrs;

	[Space]
	[SerializeField]
	private string localizeKeyName;

	[SerializeField]
	private string bannerImageID;

	[SerializeField]
	private Color descriptionColor;

	[SerializeField]
	[Space]
	private List<DataSummonCard> summonCard;

	[SerializeField]
	[Space]
	private List<DataSummonItem> summonWeights;

	[Space]
	[SerializeField]
	private DataPrice priceX1;

	[SerializeField]
	private DataPrice priceX10;

	[SerializeField]
	[Space]
	private List<double> groupChances;

	[SerializeField]
	private List<string> groupChancesID;

	public string ID => null;

	public string AbsStartDateStr => null;

	public int CycleHrs => 0;

	public int DurationHrs => 0;

	public string LocalizeKeyName => null;

	public string BannerImageID => null;

	public Color DescriptionColor => default;

	public IReadOnlyList<IDataSummonCard> SummonCard => null;

	public IReadOnlyList<IDataSummonItem> SummonWeights => null;

	public IDataPrice PriceX1 => null;

	public IDataPrice PriceX10 => null;

	public IReadOnlyList<double> GroupChances => null;

	public IReadOnlyList<string> GroupChancesID => null;

	public DataSummonEvent(string id, string absStartDateStr, int cycleHrs, int durationHrs, string localizeKeyName, string bannerImageID, Color descriptionColor, List<DataSummonCard> summonCard, List<DataSummonItem> summonWeights, DataPrice priceX1, DataPrice priceX10, List<double> groupChances, List<string> groupChancesID)
	{
	}
}

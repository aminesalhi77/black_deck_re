using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonNotEnoughPopUp : BaseWindowWithData<SummonNotEnoughPopUpData>, ITopPanelWindow
{
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage chipIcon;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private TMP_Text buttonText;

	private int _priceGem;

	private bool _isChipSummon;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void OnOpen()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnSummonTap()
	{
	}
}

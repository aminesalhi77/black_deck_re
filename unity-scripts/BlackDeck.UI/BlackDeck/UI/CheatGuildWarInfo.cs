using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CheatGuildWarInfo : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text warIdText;

	[SerializeField]
	private TMP_Text dateText;

	[SerializeField]
	private TMP_Text guildIdText;

	private string _warId;

	private string _guildId;

	private IFeatureCheats _featureCheats;

	private IFeatureGuilds _featureGuilds;

	public override void OnCreate()
	{
	}

	public void Setup(NetworkGuildWarInfo warInfo)
	{
	}

	public override void ResetElement()
	{
	}

	public void CopyGuildId()
	{
	}

	public void SelectGuildId()
	{
	}

	public void CopyWarId()
	{
	}

	public void SelectWarId()
	{
	}
}

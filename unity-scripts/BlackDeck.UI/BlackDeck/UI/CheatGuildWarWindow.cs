using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CheatGuildWarWindow : BaseWindow
{
	[SerializeField]
	[Space]
	private TMP_Text guildIdText;

	[SerializeField]
	[Space]
	private ScrollRect scroll;

	private List<CheatGuildWarInfo> _cheatGuildWarInfos;

	private string _guildId;

	private IFeatureGuilds _featureGuilds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void CopyGuildId()
	{
	}
}

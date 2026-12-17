using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ArenaPanelPlayerInfo : BaseElement
{
	[SerializeField]
	private TMP_Text playerPosition;

	[SerializeField]
	private ArenaPlayerInfo playerInfo;

	[Space]
	[SerializeField]
	private List<GameObject> panelObjects;

	public override void OnCreate()
	{
	}

	public void Setup(IDataModelArenaPlayer profile, NetworkGuildInfo guildInfo, bool isPlayer = false)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetActive(bool b)
	{
	}
}

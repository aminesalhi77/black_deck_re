using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildPlayerOnlineInfo : MonoBehaviour
{
	[SerializeField]
	private TMP_Text orangeStateLabel;

	[SerializeField]
	private TMP_Text redStateLabel;

	[SerializeField]
	[Space]
	private GameObject greenState;

	[SerializeField]
	private GameObject orangeState;

	[SerializeField]
	private GameObject redState;

	public void Setup(IDataModelArenaPlayer data)
	{
	}

	private string GetLabel(int days)
	{
		return null;
	}
}

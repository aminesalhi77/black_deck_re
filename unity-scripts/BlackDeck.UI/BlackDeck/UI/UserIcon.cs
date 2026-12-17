using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UserIcon : BaseElement
{
	[SerializeField]
	private DownloadImage icon;

	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private GameObject rankState;

	public void Setup(NetworkUserInfo userInfo)
	{
	}

	public void Setup(int avatarIndex, int rank)
	{
	}

	public override void ResetElement()
	{
	}
}

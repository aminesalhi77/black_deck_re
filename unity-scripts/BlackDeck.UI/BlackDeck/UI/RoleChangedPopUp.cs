using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class RoleChangedPopUp : BaseWindowWithData<RoleChangedWindowData>, IGuildWindow
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private GameObject promotedState;

	[SerializeField]
	private GameObject demotedState;

	private IFeatureGuilds _featureGuilds;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}
}

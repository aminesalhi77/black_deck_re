using UnityEngine;

namespace BlackDeck.UI;

public class GuildBossUnlockedPopUp : UnlockedPopUp, IGuildWindow
{
	[SerializeField]
	private StaticButton bgButton;

	[SerializeField]
	private GameObject closeButtonState;

	[SerializeField]
	private GuildBossPanel guildBossPanel;

	private IFeatureGuildBoss _featureGuildBoss;

	private bool _isUnlockCloseButton;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	public override void OnBack()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnPageChanged()
	{
	}
}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class AccountTabContent : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	[Space]
	private TMP_Text rankValue;

	[SerializeField]
	private TMP_Text experienceValue;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	private EffectGradientText goldenNameEffect;

	[Space]
	[SerializeField]
	private Slider expSlider;

	[SerializeField]
	private DownloadImage playerAvatar;

	[SerializeField]
	private Transform avatarsRoot;

	[SerializeField]
	private GameObject editBtnGo;

	[SerializeField]
	private GameObject editNotification;

	[SerializeField]
	private EffectScroll avatarsScroll;

	[SerializeField]
	private GuildIconName guildIconName;

	private IFeatureGuilds _featureGuilds;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureCardSkins _featureCardSkins;

	private readonly List<AccountAvatar> _avatarsList;

	private readonly List<AccountAvatarsGroup> _avatarsGroupList;

	private readonly HashSet<int> _availableAvatars;

	private AccountAvatar _currentAvatar;

	private bool _avatarChanged;

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void Setup(IDataPlayer dataPlayer)
	{
	}

	public void Close()
	{
	}

	private void SetRank(string rank)
	{
	}

	private void SetExperience(string exp)
	{
	}

	private void SetupAvatars(bool isBetaTest)
	{
	}

	private void AddAvailableAvatars(IEnumerable<int> avatarsIds)
	{
	}

	private void CreateAvatarGroup(IAvatarGroup group)
	{
	}

	private AccountAvatar GetAvatarById(int id)
	{
		return null;
	}

	private void AddAvatars(IEnumerable<AccountAvatar> avatars)
	{
	}

	private bool IsAvatarActive(int avatarId)
	{
		return false;
	}

	private void OnAvatarClicked(int newIndex)
	{
	}

	private void UpdateNotification()
	{
	}

	public void OnEditButtonClicked()
	{
	}
}

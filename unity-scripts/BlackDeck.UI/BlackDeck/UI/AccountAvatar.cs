using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class AccountAvatar : PoolElement
{
	public delegate void AvatarSelectedDelegate(int index);

	[CompilerGenerated]
	private AvatarSelectedDelegate m_OnSelected;

	[SerializeField]
	private DownloadImage avatarImage;

	[SerializeField]
	private GameObject avatartPickGo;

	[SerializeField]
	private Material grayScaleMaterial;

	private bool _selected;

	private bool _isActive;

	private string _disableTooltip;

	private AvatarGroupType _avatarGroupType;

	private IFeatureCardSkins _featureCardSkins;

	public bool IsActive
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int Index { get; set; }

	public event AvatarSelectedDelegate OnSelected
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void SetSelected(bool bSelected)
	{
	}

	public void SetAvatarSprite(string spriteName)
	{
	}

	public void SetDisableTooltip(string tooltip)
	{
	}

	public void SetAvatarGroupType(AvatarGroupType avatarGroupType)
	{
	}

	public void OnClicked()
	{
	}

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	private void SetActive(bool value)
	{
	}
}

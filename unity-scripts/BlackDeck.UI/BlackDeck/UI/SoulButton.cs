using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class SoulButton : BaseElement
{
	[CompilerGenerated]
	private static Action<SoulButton> m_OnTap;

	[SerializeField]
	private ResourceView normalResourceView;

	[SerializeField]
	private ResourceView disabledResourceView;

	[SerializeField]
	private SwapStateButton button;

	[SerializeField]
	private CanvasGroup selectState;

	private IFeatureCardAscension _featureCardAscension;

	private ConfigEnums.ResourceType _resourceType;

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	public static event Action<SoulButton> OnTap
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

	public void Setup(IResourceItem resource)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetSelectState(bool isSelectState)
	{
	}

	public void OnButtonTap()
	{
	}
}

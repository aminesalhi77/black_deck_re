using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SoulStatic : BaseElement
{
	[SerializeField]
	private ResourceView resourceView;

	[SerializeField]
	private TMP_Text nameText;

	[SerializeField]
	protected ParticlePlay appendFx;

	private ConfigEnums.ResourceType _resourceType;

	public ConfigEnums.ResourceType ResourceType => ConfigEnums.ResourceType.Experience;

	public void Setup(IResourceItem resource, int amount = -1)
	{
	}

	public override void ResetElement()
	{
	}

	public void PlayAnimation()
	{
	}
}

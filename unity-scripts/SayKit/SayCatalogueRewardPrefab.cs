using System;
using UnityEngine;
using UnityEngine.UI;

public class SayCatalogueRewardPrefab : MonoBehaviour
{
	[SerializeField]
	private GameObject defaultSayCatalogue;

	[SerializeField]
	private GameObject rewardSayCatalogue;

	[SerializeField]
	private Button sayCatalogueButtonDefault;

	[SerializeField]
	private Button sayCatalogueButtonReward;

	[SerializeField]
	private Image rewardImage;

	[SerializeField]
	private Sprite rewardSprite;

	[SerializeField]
	private Text rewardLabel;

	[SerializeField]
	private string rewardText;

	private const string SAYCATALOGUE_REWARD = "SAYCATALOGUE_REWARD_UNITY";

	private const string SOURCE_TYPE_BUTTON_REWARD = "button_reward";

	private const string SOURCE_TYPE_BUTTON = "button";

	private const string EVENT_CLICK = "sk_catalogue_click";

	private const string EVENT_OFFER = "sk_catalogue_offer";

	private const string EVENT_REWARD = "sk_catalogue_reward";

	public static Action<string> CatalogueRewardUser;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void OpenSayCatalogue()
	{
	}

	private static int GetSayCatalogueReward()
	{
		return 0;
	}

	private void UpdatePrefabState()
	{
	}

	private void RewardUser(string placement)
	{
	}
}

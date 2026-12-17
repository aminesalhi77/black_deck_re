using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigNotification : IConfigNotification
{
	[SerializeField]
	private ConfigEnums.NotificationType notificationType;

	[SerializeField]
	private string localizeKey;

	[SerializeField]
	private int param;

	[SerializeField]
	private ConfigEnums.NotificationMorningAddiction morningAddiction;

	[SerializeField]
	private ConfigEnums.LockFeature lockFeature;

	public ConfigEnums.NotificationType NotificationType => ConfigEnums.NotificationType.None;

	public string LocalizeKey => null;

	public int Param => 0;

	public ConfigEnums.NotificationMorningAddiction MorningAddiction => ConfigEnums.NotificationMorningAddiction.None;

	public ConfigEnums.LockFeature LockFeature => ConfigEnums.LockFeature.None;
}

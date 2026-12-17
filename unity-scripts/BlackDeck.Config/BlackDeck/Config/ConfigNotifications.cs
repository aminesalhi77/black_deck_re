using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "ConfigNotifications", menuName = "ScriptableObject/ConfigNotifications", order = 103)]
internal class ConfigNotifications : BaseConfig, IConfigNotifications
{
	[SerializeField]
	private ConfigNotification[] morningNotifications;

	[SerializeField]
	private ConfigNotification[] eveningNotifications;

	[SerializeField]
	private ConfigNotification[] timerNotifications;

	public IReadOnlyList<IConfigNotification> MorningNotifications => null;

	public IReadOnlyList<IConfigNotification> EveningNotifications => null;

	public IReadOnlyList<IConfigNotification> TimerNotifications => null;

	public IEnumerable<IConfigNotification> AllNotifications => null;
}

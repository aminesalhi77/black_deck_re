using System;
using UnityEngine;

namespace BlackDeck.Notifications;

[Serializable]
public sealed class NotificationBehavior : MonoBehaviour
{
	private bool _isPaused;

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}
}

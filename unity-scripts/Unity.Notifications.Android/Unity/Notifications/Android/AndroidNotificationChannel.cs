namespace Unity.Notifications.Android;

public struct AndroidNotificationChannel
{
	public string Id { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public string Group { get; }

	public Importance Importance { get; set; }

	public bool CanBypassDnd { get; }

	public bool CanShowBadge { get; }

	public bool EnableLights { get; }

	public bool EnableVibration { get; }

	public long[] VibrationPattern { get; }

	public LockScreenVisibility LockScreenVisibility { get; }
}

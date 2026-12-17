namespace BlackDeck.Notifications;

[Nullable(0)]
[NullableContext(1)]
public class AndroidService : NotificationService
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static NotificationReceivedCallback <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.ctor>b__0_0(AndroidNotificationIntentData notification) { }

	}


	public AndroidService() { }

	public virtual void CancelAll() { }

	public virtual void CheckOpenNotification() { }

	public virtual void RegisterChannels(string id, string name, object importance, string description) { }

	public virtual void Registration(string title, string body, string channel, DateTime time, NotificationType type) { }

}


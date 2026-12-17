namespace Unity.Notifications.Android;

[Nullable(0)]
[NullableContext(1)]
public class AndroidNotificationIntentData
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Channel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly AndroidNotification <Notification>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private AndroidJavaObject <NativeNotification>k__BackingField; //Field offset: 0xE0

	internal AndroidJavaObject NativeNotification
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public AndroidNotification Notification
	{
		[CompilerGenerated]
		 get { } //Length: 16
	}

	public AndroidNotificationIntentData(int id, string channelId, AndroidNotification notification) { }

	[CompilerGenerated]
	public AndroidNotification get_Notification() { }

	[CompilerGenerated]
	internal void set_NativeNotification(AndroidJavaObject value) { }

}


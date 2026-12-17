namespace Unity.Notifications.Android;

[Nullable(0)]
[NullableContext(1)]
internal class NotificationCallback : AndroidJavaProxy
{

	public NotificationCallback() { }

	public virtual AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] args) { }

	public void onSentNotification(AndroidJavaObject notification) { }

}


namespace GooglePlayGames.Android;

[Nullable(0)]
[NullableContext(1)]
internal class AndroidTaskUtils
{
	[Nullable(0)]
	private class TaskOnCompleteProxy : AndroidJavaProxy
	{
		private Action<T> mCallback; //Field offset: 0x0

		public TaskOnCompleteProxy`1(Action<T> callback) { }

		public void onComplete(T result) { }

	}

	[Nullable(0)]
	private class TaskOnFailedProxy : AndroidJavaProxy
	{
		private Action<AndroidJavaObject> mCallback; //Field offset: 0x20

		public TaskOnFailedProxy(Action<AndroidJavaObject> callback) { }

		public void onFailure(AndroidJavaObject exception) { }

	}

	[Nullable(0)]
	private class TaskOnSuccessProxy : AndroidJavaProxy
	{
		private Action<T> mCallback; //Field offset: 0x0
		private bool mDisposeResult; //Field offset: 0x0

		public TaskOnSuccessProxy`1(Action<T> callback, bool disposeResult) { }

		public void onSuccess(T result) { }

	}


	private AndroidTaskUtils() { }

	public static void AddOnCompleteListener(AndroidJavaObject task, Action<T> callback) { }

	public static void AddOnFailureListener(AndroidJavaObject task, Action<AndroidJavaObject> callback) { }

	public static void AddOnSuccessListener(AndroidJavaObject task, Action<T> callback) { }

	public static void AddOnSuccessListener(AndroidJavaObject task, bool disposeResult, Action<T> callback) { }

}


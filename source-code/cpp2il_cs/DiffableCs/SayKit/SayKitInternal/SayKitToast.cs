namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public static class SayKitToast
{
	public static bool IsLoaded; //Field offset: 0x0
	private static UISayKitToast _toastUI; //Field offset: 0x8
	public static GameObject Toast; //Field offset: 0x10

	public static void Dismiss() { }

	private static void Prepare() { }

	public static void Show(string text, float duration, Color color, ToastPosition position) { }

}


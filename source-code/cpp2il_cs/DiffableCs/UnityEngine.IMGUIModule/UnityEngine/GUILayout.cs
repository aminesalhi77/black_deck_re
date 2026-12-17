namespace UnityEngine;

public class GUILayout
{

	public static void BeginHorizontal(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	public static void BeginHorizontal(GUILayoutOption[] options) { }

	public static void BeginVertical(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	public static void BeginVertical(GUILayoutOption[] options) { }

	public static bool Button(string text, GUILayoutOption[] options) { }

	private static bool DoButton(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	private static void DoLabel(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	private static string DoTextField(string text, int maxLength, bool multiline, GUIStyle style, GUILayoutOption[] options) { }

	public static void EndHorizontal() { }

	public static void EndVertical() { }

	public static GUILayoutOption ExpandHeight(bool expand) { }

	public static GUILayoutOption ExpandWidth(bool expand) { }

	public static void FlexibleSpace() { }

	public static GUILayoutOption Height(float height) { }

	public static void Label(string text, GUILayoutOption[] options) { }

	public static GUILayoutOption MinWidth(float minWidth) { }

	public static void Space(float pixels) { }

	public static string TextField(string text, GUIStyle style, GUILayoutOption[] options) { }

	public static GUILayoutOption Width(float width) { }

}


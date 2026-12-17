namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class CTPlayerPrefs
{

	protected CTPlayerPrefs() { }

	public static void DeleteAll() { }

	public static void DeleteKey(string key) { }

	public static bool GetBool(string key) { }

	public static Color GetColor(string key) { }

	public static DateTime GetDate(string key) { }

	public static float GetFloat(string key) { }

	public static int GetInt(string key) { }

	public static SystemLanguage GetLanguage(string key) { }

	public static Quaternion GetQuaternion(string key) { }

	public static string GetString(string key) { }

	public static Vector2 GetVector2(string key) { }

	public static Vector3 GetVector3(string key) { }

	public static Vector4 GetVector4(string key) { }

	public static bool HasKey(string key) { }

	public static void Save() { }

	public static void SetBool(string key, bool value) { }

	public static void SetColor(string key, Color value) { }

	public static void SetDate(string key, DateTime value) { }

	public static void SetFloat(string key, float value) { }

	public static void SetInt(string key, int value) { }

	public static void SetLanguage(string key, SystemLanguage language) { }

	public static void SetQuaternion(string key, Quaternion value) { }

	public static void SetString(string key, string value) { }

	public static void SetVector2(string key, Vector2 value) { }

	public static void SetVector3(string key, Vector3 value) { }

	public static void SetVector4(string key, Vector4 value) { }

}


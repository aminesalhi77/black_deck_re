namespace CodeStage.AntiCheat.Storage;

[Nullable(0)]
[NullableContext(1)]
public static class ObscuredPrefs
{
	[NullableContext(0)]
	public enum DataType
	{
		Unknown = 0,
		Int = 5,
		UInt = 10,
		String = 15,
		Float = 20,
		Double = 25,
		Decimal = 27,
		Long = 30,
		ULong = 32,
		Bool = 35,
		ByteArray = 40,
		Vector2 = 45,
		Vector3 = 50,
		Quaternion = 55,
		Color = 60,
		Rect = 65,
	}

	[NullableContext(0)]
	internal enum DeviceLockLevel
	{
		None = 0,
		Soft = 1,
		Strict = 2,
	}

	internal const string PrefsKey = "9978e9f39c218d674463dab9dc728bd6"; //Field offset: 0x0
	private const string RawNotFound = "{not_found}"; //Field offset: 0x0
	private const string FinalLogPrefix = "[ACTk] ObscuredPrefs: "; //Field offset: 0x0
	private const byte Version = 3; //Field offset: 0x0
	private static bool alterationReported; //Field offset: 0x0
	private static bool foreignSavesReported; //Field offset: 0x1
	private static string deviceId; //Field offset: 0x8
	private static string cryptoKeyObsolete; //Field offset: 0x10
	private static string cryptoKeyObsoleteForMigration; //Field offset: 0x18
	internal static uint deviceIdHash; //Field offset: 0x20
	[CompilerGenerated]
	private static Action OnAlterationDetected; //Field offset: 0x28
	[CompilerGenerated]
	private static Action OnPossibleForeignSavesDetected; //Field offset: 0x30
	public static bool preservePlayerPrefs; //Field offset: 0x38
	public static DeviceLockLevel lockToDevice; //Field offset: 0x39
	public static bool readForeignSaves; //Field offset: 0x3A
	public static bool emergencyMode; //Field offset: 0x3B
	private static readonly Type IntType; //Field offset: 0x40
	private static readonly Type UIntType; //Field offset: 0x48
	private static readonly Type StringType; //Field offset: 0x50
	private static readonly Type FloatType; //Field offset: 0x58
	private static readonly Type DoubleType; //Field offset: 0x60
	private static readonly Type DecimalType; //Field offset: 0x68
	private static readonly Type LongType; //Field offset: 0x70
	private static readonly Type ULongType; //Field offset: 0x78
	private static readonly Type BoolType; //Field offset: 0x80
	private static Char[] generatedCryptoKey; //Field offset: 0x88
	private static bool migratingFromACTkV1; //Field offset: 0x90

	public static event Action OnAlterationDetected
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action OnPossibleForeignSavesDetected
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	[Obsolete("Custom crypto key is now obsolete, use only for data recovery from prefs saved with previous version. This property will be removed in future versions.")]
	public static string CryptoKey
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	public static string DeviceId
	{
		 get { } //Length: 172
		 set { } //Length: 96
	}

	internal static uint DeviceIdHash
	{
		internal get { } //Length: 160
	}

	private static ObscuredPrefs() { }

	[CompilerGenerated]
	public static void add_OnAlterationDetected(Action value) { }

	[CompilerGenerated]
	public static void add_OnPossibleForeignSavesDetected(Action value) { }

	private static decimal BytesToDecimal(Byte[] bytes) { }

	private static uint CalculateChecksum(string input) { }

	private static Byte[] ConstructByteArray(byte value, int length) { }

	private static Byte[] DecimalToBytes(decimal dec) { }

	private static Color32 DecodeColor(uint encodedColor) { }

	private static Byte[] DecryptByteArrayValue(string key, string encryptedInput, byte defaultValue, int defaultLength) { }

	internal static Byte[] DecryptData(string key, string encryptedInput) { }

	private static Quaternion DecryptQuaternionValue(string key, string encryptedInput, Quaternion defaultValue) { }

	private static Rect DecryptRectValue(string key, string encryptedInput, Rect defaultValue) { }

	internal static T DecryptValue(string key, string encryptedKey, T defaultValue, string encryptedInput = null) { }

	private static Vector2 DecryptVector2Value(string key, string encryptedInput, Vector2 defaultValue) { }

	private static Vector3 DecryptVector3Value(string key, string encryptedInput, Vector3 defaultValue) { }

	public static void DeleteAll() { }

	public static void DeleteCryptoKey() { }

	public static void DeleteKey(string key) { }

	private static string EncryptByteArrayValue(string key, Byte[] value) { }

	private static string EncryptColorValue(string key, uint value) { }

	internal static string EncryptData(string key, Byte[] cleanBytes, DataType type) { }

	private static Byte[] EncryptDecryptBytes(Byte[] bytes, int dataLength, Char[] key) { }

	private static Byte[] EncryptDecryptBytesObsolete(Byte[] bytes, int dataLength, string key) { }

	internal static string EncryptKey(string key) { }

	public static string EncryptKeyWithACTkV1Algorithm(string key, string cryptoKey = "e806f6") { }

	private static string EncryptQuaternionValue(string key, Quaternion value) { }

	private static string EncryptRectValue(string key, Rect value) { }

	internal static string EncryptValue(string key, T value) { }

	private static string EncryptVector2Value(string key, Vector2 value) { }

	private static string EncryptVector3Value(string key, Vector3 value) { }

	public static void ForceLockToDeviceInit() { }

	public static string get_CryptoKey() { }

	public static string get_DeviceId() { }

	internal static uint get_DeviceIdHash() { }

	public static bool GetBool(string key, bool defaultValue = false) { }

	public static Byte[] GetByteArray(string key, byte defaultValue = 0, int defaultLength = 0) { }

	public static Color32 GetColor(string key, Color32 defaultValue) { }

	public static Color32 GetColor(string key) { }

	internal static Char[] GetCryptoKey(string dynamicSuffix = null) { }

	public static decimal GetDecimal(string key, decimal defaultValue) { }

	private static string GetDeviceId() { }

	public static double GetDouble(string key, double defaultValue = 0) { }

	private static string GetEncryptedPrefsString(string key, string encryptedKey) { }

	public static float GetFloat(string key, float defaultValue = 0) { }

	public static int GetInt(string key, int defaultValue = 0) { }

	public static long GetLong(string key, long defaultValue = 0) { }

	public static Quaternion GetQuaternion(string key) { }

	public static Quaternion GetQuaternion(string key, Quaternion defaultValue) { }

	public static bool GetRawValue(string key, out string encryptedKey, out string encryptedValue) { }

	internal static DataType GetRawValueType(string value) { }

	public static Rect GetRect(string key, Rect defaultValue) { }

	public static Rect GetRect(string key) { }

	public static string GetString(string key, string defaultValue = "") { }

	public static uint GetUInt(string key, uint defaultValue = 0) { }

	public static ulong GetULong(string key, ulong defaultValue = 0) { }

	public static Vector2 GetVector2(string key, Vector2 defaultValue) { }

	public static Vector2 GetVector2(string key) { }

	public static Vector3 GetVector3(string key, Vector3 defaultValue) { }

	public static Vector3 GetVector3(string key) { }

	public static bool HasKey(string key) { }

	public static bool MigrateFromACTkV1(string key, string cryptoKey = "e806f6") { }

	private static bool MigrateFromACTkV1Internal(string key, string cryptoKey) { }

	private static void PossibleForeignSavesDetected() { }

	[CompilerGenerated]
	public static void remove_OnAlterationDetected(Action value) { }

	[CompilerGenerated]
	public static void remove_OnPossibleForeignSavesDetected(Action value) { }

	public static void Save() { }

	private static void SavesTampered() { }

	public static void set_CryptoKey(string value) { }

	public static void set_DeviceId(string value) { }

	public static void SetBool(string key, bool value) { }

	public static void SetByteArray(string key, Byte[] value) { }

	public static void SetColor(string key, Color32 value) { }

	public static void SetDecimal(string key, decimal value) { }

	public static void SetDouble(string key, double value) { }

	public static void SetFloat(string key, float value) { }

	public static void SetInt(string key, int value) { }

	public static void SetLong(string key, long value) { }

	private static void SetMigrationMode(bool enabled) { }

	public static void SetQuaternion(string key, Quaternion value) { }

	public static void SetRawValue(string encryptedKey, string encryptedValue) { }

	public static void SetRect(string key, Rect value) { }

	public static void SetString(string key, string value) { }

	public static void SetUInt(string key, uint value) { }

	public static void SetULong(string key, ulong value) { }

	public static void SetVector2(string key, Vector2 value) { }

	public static void SetVector3(string key, Vector3 value) { }

}


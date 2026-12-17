namespace Crosstales;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class ExtensionMethods
{
	[CompilerGenerated]
	private sealed class <>c__56
	{
		[Nullable(0)]
		public static readonly <>c__56<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<T, String> <>9__56_0; //Field offset: 0x0

		private static <>c__56`1() { }

		public <>c__56`1() { }

		[NullableContext(0)]
		internal string <CTToString>b__56_0(T element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		[Nullable(0)]
		public T[2] matrix; //Field offset: 0x0
		public int columnNumber; //Field offset: 0x0

		public <>c__DisplayClass48_0`1() { }

		[NullableContext(0)]
		internal T <GetColumn>b__0(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass49_0
	{
		[Nullable(0)]
		public T[2] matrix; //Field offset: 0x0
		public int rowNumber; //Field offset: 0x0

		public <>c__DisplayClass49_0`1() { }

		[NullableContext(0)]
		internal T <GetRow>b__0(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public string str; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <CTContainsAny>b__0(string searchTerm) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public string str; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <CTContainsAll>b__0(string searchTerm) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass83_0
	{
		public float uiScaleFactor; //Field offset: 0x10
		[Nullable(0)]
		public Func<RectTransform, Bounds> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass83_0() { }

		[NullableContext(0)]
		internal Bounds <CTGetBounds>b__0(RectTransform child) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass94_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x10

		public <>c__DisplayClass94_0() { }

		[NullableContext(0)]
		internal bool <CTFindAll>b__0(GameObject child) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		[Nullable(0)]
		public string name; //Field offset: 0x0

		public <>c__DisplayClass95_0`1() { }

		[NullableContext(0)]
		internal bool <CTFindAll>b__0(T child) { }

	}

	private static readonly Vector3 flat; //Field offset: 0x0

	private static ExtensionMethods() { }

	private static float bytesToFloat(byte firstByte, byte secondByte) { }

	[Extension]
	public static string CTAddNewLines(string str, string replacement = "#nl#", string newLine = null) { }

	[Extension]
	public static void CTAddRange(IDictionary<K, V> dict, IDictionary<K, V> collection) { }

	[Extension]
	public static string CTClearLineEndings(string str) { }

	[Extension]
	public static string CTClearSpaces(string str) { }

	[Extension]
	public static string CTClearTags(string str) { }

	[Extension]
	public static Color CTColorRGB(Vector3 rgb, float alpha = 1) { }

	[Extension]
	public static Color CTColorRGBA(Vector4 rgba) { }

	[Extension]
	public static bool CTContains(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static bool CTContainsAll(string str, string searchTerms, char splitChar =  ) { }

	[Extension]
	public static bool CTContainsAny(string str, string searchTerms, char splitChar =  ) { }

	[Extension]
	public static Vector3 CTCorrectLossyScale(Canvas canvas) { }

	[Extension]
	public static string CTDump(IList<Vector2> list) { }

	[Extension]
	public static string CTDump(T[] array, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ") { }

	[Extension]
	public static string CTDump(Quaternion[] array) { }

	[Extension]
	public static string CTDump(Vector2[] array) { }

	[Extension]
	public static string CTDump(Vector3[] array) { }

	[Extension]
	public static string CTDump(Vector4[] array) { }

	[Extension]
	public static string CTDump(IList<T> list, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ") { }

	[Extension]
	public static string CTDump(IDictionary<K, V> dict, string prefix = "", string postfix = "", bool appendNewLine = true, string delimiter = "; ") { }

	[Extension]
	public static string CTDump(IList<Vector3> list) { }

	[Extension]
	public static string CTDump(IList<Vector4> list) { }

	[Extension]
	public static string CTDump(IList<Quaternion> list) { }

	[Extension]
	public static bool CTEndsWith(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static bool CTEquals(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static GameObject CTFind(MonoBehaviour mb, string name) { }

	[Extension]
	public static GameObject CTFind(GameObject go, string name) { }

	[Extension]
	public static T CTFind(Transform transform, string name) { }

	[Extension]
	public static Transform CTFind(Transform transform, string name) { }

	[Extension]
	public static T CTFind(GameObject go, string name) { }

	[Extension]
	public static T CTFind(MonoBehaviour mb, string name) { }

	[Extension]
	public static List<T> CTFindAll(Component component, string name) { }

	[Extension]
	public static List<GameObject> CTFindAll(Component component, string name, int maxDepth = 0) { }

	[Extension]
	public static Vector3 CTFlatten(Vector3 a) { }

	[Extension]
	public static Texture2D CTFlipHorizontal(Texture2D texture) { }

	[Extension]
	public static Texture2D CTFlipVertical(Texture2D texture) { }

	[Extension]
	public static string CTFromBase64(string str, Encoding encoding = null) { }

	[Extension]
	public static Byte[] CTFromBase64ToByteArray(string str) { }

	[Extension]
	public static float CTGetBottom(RectTransform transform) { }

	[Extension]
	public static Bounds CTGetBounds(RectTransform transform, float uiScaleFactor = 1) { }

	[Extension]
	public static Bounds CTGetBounds(GameObject go) { }

	[Extension]
	public static float CTGetLeft(RectTransform transform) { }

	[Extension]
	public static void CTGetLocalCorners(RectTransform transform, Vector3[] fourCornersArray, Canvas canvas, float inset = 0, bool corrected = false) { }

	[Extension]
	public static Vector3[] CTGetLocalCorners(RectTransform transform, Canvas canvas, float inset = 0, bool corrected = false) { }

	[Extension]
	public static Vector4 CTGetLRTB(RectTransform transform) { }

	[Extension]
	public static float CTGetRight(RectTransform transform) { }

	[Extension]
	public static Vector3[] CTGetScreenCorners(RectTransform transform, Canvas canvas, float inset = 0, bool corrected = false) { }

	[Extension]
	public static void CTGetScreenCorners(RectTransform transform, Vector3[] fourCornersArray, Canvas canvas, float inset = 0, bool corrected = false) { }

	[Extension]
	public static float CTGetTop(RectTransform transform) { }

	[Extension]
	public static bool CTHasActiveClip(AudioSource source) { }

	[Extension]
	public static bool CThasInvalidChars(string str) { }

	[Extension]
	public static bool CThasLineEndings(string str) { }

	[Extension]
	public static Color CTHexToColor(string hexString) { }

	[Extension]
	public static Color32 CTHexToColor32(string hexString) { }

	[Extension]
	public static string CTHexToString(string hexString) { }

	[Extension]
	public static int CTIndexOf(string str, string toCheck, int startIndex, StringComparison comp = 5) { }

	[Extension]
	public static int CTIndexOf(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static bool CTisAlphanumeric(string str) { }

	[Extension]
	public static bool CTisCreditcard(string str) { }

	[Extension]
	public static bool CTisEmail(string str) { }

	[Extension]
	public static bool CTisInteger(string str) { }

	[Extension]
	public static bool CTisIPv4(string str) { }

	[Extension]
	public static bool CTisNumeric(string str) { }

	[Extension]
	public static bool CTIsVisibleFrom(Renderer renderer, Camera camera) { }

	[Extension]
	public static bool CTisWebsite(string str) { }

	[Extension]
	public static int CTLastIndexOf(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static Vector2 CTMultiply(Vector2 a, Vector2 b) { }

	[Extension]
	public static Vector3 CTMultiply(Vector3 a, Vector3 b) { }

	[Extension]
	public static Vector4 CTMultiply(Vector4 a, Vector4 b) { }

	[Extension]
	public static Quaternion CTQuaternion(Vector3 eulerAngle) { }

	[Extension]
	public static Quaternion CTQuaternion(Vector4 angle) { }

	[Extension]
	public static Byte[] CTReadFully(Stream input) { }

	[Extension]
	public static string CTRemoveNewLines(string str, string replacement = "#nl#", string newLine = null) { }

	[Extension]
	public static string CTReplace(string str, string oldString, string newString, StringComparison comp = 5) { }

	[Extension]
	public static string CTReverse(string str) { }

	[Extension]
	public static Texture2D CTRotate180(Texture2D texture) { }

	[Extension]
	public static Texture2D CTRotate270(Texture2D texture) { }

	[Extension]
	public static Texture2D CTRotate90(Texture2D texture) { }

	[Extension]
	public static void CTSetBottom(RectTransform transform, float value) { }

	[Extension]
	public static void CTSetLeft(RectTransform transform, float value) { }

	[Extension]
	public static void CTSetLRTB(RectTransform transform, Vector4 lrtb) { }

	[Extension]
	public static void CTSetRight(RectTransform transform, float value) { }

	[Extension]
	public static void CTSetTop(RectTransform transform, float value) { }

	[Extension]
	public static void CTShuffle(T[] array, int seed = 0) { }

	[Extension]
	public static void CTShuffle(IList<T> list, int seed = 0) { }

	[Extension]
	public static bool CTStartsWith(string str, string toCheck, StringComparison comp = 5) { }

	[Extension]
	public static string CTToBase64(Byte[] data) { }

	[Extension]
	public static string CTToBase64(string str, Encoding encoding = null) { }

	[Extension]
	public static Byte[] CTToByteArray(string str, Encoding encoding = null) { }

	[Extension]
	public static Byte[] CTToByteArray(Single[] array, int count = 0) { }

	[Extension]
	public static Byte[] CTToEXR(Sprite sprite) { }

	[Extension]
	public static Byte[] CTToEXR(Texture2D texture) { }

	[Extension]
	public static Single[] CTToFloatArray(Byte[] array, int count = 0) { }

	[Extension]
	public static string CTToHex(string str, bool addPrefix = false) { }

	[Extension]
	public static string CTToHexRGB(Color32 input) { }

	[Extension]
	public static string CTToHexRGB(Color input) { }

	[Extension]
	public static string CTToHexRGBA(Color32 input) { }

	[Extension]
	public static string CTToHexRGBA(Color input) { }

	[Extension]
	public static Byte[] CTToJPG(Sprite sprite) { }

	[Extension]
	public static Byte[] CTToJPG(Texture2D texture) { }

	[Extension]
	public static Byte[] CTToPNG(Sprite sprite) { }

	[Extension]
	public static Byte[] CTToPNG(Texture2D texture) { }

	[Extension]
	public static Sprite CTToSprite(Texture2D texture, float pixelsPerUnit = 100) { }

	[Extension]
	public static Sprite CTToSprite(Byte[] data, Texture2D supportTexture = null) { }

	[Extension]
	public static string CTToString(Byte[] data, Encoding encoding = null) { }

	[Extension]
	public static List<String> CTToString(IList<T> list) { }

	[Extension]
	public static String[] CTToStringArray(T[] array) { }

	[Extension]
	public static Texture2D CTToTexture(Byte[] data, Texture2D supportTexture = null) { }

	[Extension]
	public static Texture2D CTToTexture2D(Texture texture) { }

	[Extension]
	public static Byte[] CTToTGA(Sprite sprite) { }

	[Extension]
	public static Byte[] CTToTGA(Texture2D texture) { }

	[Extension]
	public static string CTToTitleCase(string str) { }

	[Extension]
	public static Vector3 CTVector3(Color32 color) { }

	[Extension]
	public static Vector3 CTVector3(Color color) { }

	[Extension]
	public static Vector3 CTVector3(Quaternion angle) { }

	[Extension]
	public static Vector4 CTVector4(Quaternion angle) { }

	[Extension]
	public static Vector4 CTVector4(Color32 color) { }

	[Extension]
	public static Vector4 CTVector4(Color color) { }

	private static Transform deepSearch(Transform parent, string name) { }

	[Extension]
	private static List<Transform> getAllChildren(Transform parent, int maxDepth = 0, List<Transform> transformList = null, int depth = 0) { }

	[Extension]
	public static T[] GetColumn(T[2] matrix, int columnNumber) { }

	[Extension]
	public static T[] GetRow(T[2] matrix, int rowNumber) { }

}


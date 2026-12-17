namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class CsvParser
{
	[Nullable(0)]
	public class FieldInfoCsv : MemberInfoCsv
	{
		private readonly FieldInfo _field; //Field offset: 0x28

		public virtual string FieldName
		{
			 get { } //Length: 32
		}

		public FieldInfoCsv(FieldInfo p, string csvFieldName) { }

		public virtual string get_FieldName() { }

		public virtual string GetValue(object obj) { }

		protected virtual void IntSetValue(object obj, object value) { }

	}

	[Nullable(0)]
	public abstract class MemberInfoCsv
	{
		internal readonly string CsvFieldName; //Field offset: 0x10
		internal readonly MemberType Type; //Field offset: 0x18
		[CompilerGenerated]
		private readonly Type <FieldType>k__BackingField; //Field offset: 0x20

		public abstract string FieldName
		{
			 get { } //Length: 0
		}

		public Type FieldType
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		protected MemberInfoCsv(Type type, string csvFieldName) { }

		public abstract string get_FieldName() { }

		[CompilerGenerated]
		public Type get_FieldType() { }

		public abstract string GetValue(object obj) { }

		protected string IntGetValue(object value) { }

		protected abstract void IntSetValue(object obj, object value) { }

		public void SetValue(object obj, string value) { }

	}

	[NullableContext(0)]
	public enum MemberType
	{
		None = 0,
		String = 1,
		Int = 2,
		Float = 3,
		Boolean = 4,
		ArrayInt = 5,
		ArrayString = 6,
		Color = 7,
		DateTime = 8,
		Enum = 9,
	}

	[Nullable(0)]
	public class PropertyInfoCsv : MemberInfoCsv
	{
		private readonly PropertyInfo _field; //Field offset: 0x28

		public virtual string FieldName
		{
			 get { } //Length: 32
		}

		public PropertyInfoCsv(PropertyInfo p, string csvFieldName) { }

		public virtual string get_FieldName() { }

		public virtual string GetValue(object obj) { }

		protected virtual void IntSetValue(object obj, object value) { }

	}

	private static readonly List<Int32> TempList; //Field offset: 0x0
	private static Dictionary<Type, MemberInfoCsv[]> _cache; //Field offset: 0x8
	private static readonly Char[] StringSeparator; //Field offset: 0x10
	private static readonly Char[] ParamsSeparator; //Field offset: 0x18
	private static readonly Char[] Params2Separator; //Field offset: 0x20

	private static CsvParser() { }

	private static string ArrayIntToString(Int32[] ar) { }

	private static string ArrayStringToString(String[] ar) { }

	public static int FindLine(string text, string find) { }

	private static MemberInfoCsv[] GetFields(Type type) { }

	public static bool ReadFromCsv(T saveTo, CsvReader reader, int line, SheetScheme sheetScheme) { }

	public static bool ReadFromCsv(T saveTo, CsvReader reader, int line) { }

	public static String[][] StringTo2DArrayString(string value) { }

	public static Int32[] StringToArrayInt(string value) { }

	public static String[] StringToArrayString(string value) { }

	public static Dictionary<String, String> StringToDictionary(string value) { }

	public static float StringToFloat(string value) { }

	public static int StringToInt(string value) { }

	public static string WriteToCsv(T obj, bool withHeader) { }

}


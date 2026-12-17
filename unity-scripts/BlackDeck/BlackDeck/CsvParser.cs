using System;
using System.Collections.Generic;
using System.Reflection;

namespace BlackDeck;

public static class CsvParser
{
	internal abstract class MemberInfoCsv
	{
		internal readonly string CsvFieldName;

		internal readonly MemberType Type;

		public Type FieldType { get; }

		public abstract string FieldName { get; }

		protected MemberInfoCsv(Type type, string csvFieldName)
		{
		}

		public void SetValue(object obj, string value)
		{
		}

		public abstract string GetValue(object obj);

		protected abstract void IntSetValue(object obj, object value);

		protected string IntGetValue(object value)
		{
			return null;
		}
	}

	internal class FieldInfoCsv : MemberInfoCsv
	{
		private readonly FieldInfo _field;

		public override string FieldName => null;

		public FieldInfoCsv(FieldInfo p, string csvFieldName)
			: base(null, null)
		{
		}

		public override string GetValue(object obj)
		{
			return null;
		}

		protected override void IntSetValue(object obj, object value)
		{
		}
	}

	internal class PropertyInfoCsv : MemberInfoCsv
	{
		private readonly PropertyInfo _field;

		public override string FieldName => null;

		public PropertyInfoCsv(PropertyInfo p, string csvFieldName)
			: base(null, null)
		{
		}

		public override string GetValue(object obj)
		{
			return null;
		}

		protected override void IntSetValue(object obj, object value)
		{
		}
	}

	internal enum MemberType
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
		Enum = 9
	}

	private static readonly List<int> TempList;

	private static Dictionary<Type, MemberInfoCsv[]> _cache;

	private static readonly char[] StringSeparator;

	private static readonly char[] ParamsSeparator;

	private static readonly char[] Params2Separator;

	public static bool ReadFromCsv<T>(T saveTo, CsvReader reader, int line, SheetScheme sheetScheme) where T : class
	{
		return false;
	}

	public static bool ReadFromCsv<T>(T saveTo, CsvReader reader, int line) where T : class
	{
		return false;
	}

	public static string WriteToCsv<T>(T obj, bool withHeader) where T : notnull
	{
		return null;
	}

	public static int StringToInt(string value)
	{
		return 0;
	}

	public static float StringToFloat(string value)
	{
		return 0f;
	}

	public static int[] StringToArrayInt(string value)
	{
		return null;
	}

	public static string[] StringToArrayString(string value)
	{
		return null;
	}

	public static string[][] StringTo2DArrayString(string value)
	{
		return null;
	}

	public static Dictionary<string, string> StringToDictionary(string value)
	{
		return null;
	}

	public static int FindLine(string text, string find)
	{
		return 0;
	}

	private static string ArrayIntToString(int[] ar)
	{
		return null;
	}

	private static string ArrayStringToString(string[] ar)
	{
		return null;
	}

	private static MemberInfoCsv[] GetFields(Type type)
	{
		return null;
	}
}

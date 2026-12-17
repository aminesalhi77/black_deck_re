using System.Collections.Generic;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

namespace BlackDeck.Config;

public class SmartFormatChecker
{
	public class Error
	{
		public enum ErrorType
		{
			SelectorMismatch = 0,
			NamedSelectorMismatch = 1,
			SelectorTypeMismatch = 2,
			SpriteMismatch = 3,
			LinkMismatch = 4,
			Exception = 5,
			NoTranslation = 6,
			UnknownLiteral = 7
		}

		public ErrorType Type;

		public string Language;

		public string Key;

		public string EngRaw;

		public string TranslationRaw;

		public string Description;

		public override string ToString()
		{
			return null;
		}
	}

	public class ParsedTranslation
	{
		public string Lang;

		public string Key;

		public string Raw;

		public SortedSet<string> TopSelectors;

		public SortedSet<string> AllNamedSelectors;

		public SortedSet<string> AllSelectorsWithTypes;

		public SortedSet<string> AllSprites;

		public SortedSet<string> AllLinks;
	}

	public List<Error> Errors { get; }

	public void Analyze(Dictionary<string, Dictionary<string, ILocalizationLanguageData>> translations)
	{
	}

	public ParsedTranslation Parse(string lang, string key, string translation)
	{
		return null;
	}

	private void FindTags(string translation, string tag, SortedSet<string> foundTags)
	{
	}

	private void ValidateTagClosed(string tagName, string translation)
	{
	}

	private void AddError(Error error)
	{
	}

	private string SetCompare(SortedSet<string> en, SortedSet<string> notEn)
	{
		return null;
	}

	private void CompareToEnglish(ParsedTranslation english, ParsedTranslation otherLang)
	{
	}

	public void PrintErrors()
	{
	}

	private void ParseSmart(Format format, ParsedTranslation result)
	{
	}
}

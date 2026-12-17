using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelLetter
{
	string DynamicId { get; }

	string Id { get; }

	ulong UniqId { get; }

	LetterType Type { get; }

	int LTV { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	float Duration { get; }

	LetterState State { get; }

	bool IsNew { get; }

	string Picture { get; }

	string Title { get; }

	string TitleEn { get; }

	string TitleRu { get; }

	string TitleDe { get; }

	string TitleFr { get; }

	string TitleEs { get; }

	string TitleIt { get; }

	string TitlePt { get; }

	string TitleJa { get; }

	string TitleZh { get; }

	string TitleKo { get; }

	string TitleUk { get; }

	string Text { get; }

	string TextEn { get; }

	string TextRu { get; }

	string TextDe { get; }

	string TextFr { get; }

	string TextEs { get; }

	string TextIt { get; }

	string TextPt { get; }

	string TextJa { get; }

	string TextZh { get; }

	string TextKo { get; }

	string TextUk { get; }

	bool HasDiscordInvite { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }

	string Button { get; }

	string ButtonEn { get; }

	string ButtonRu { get; }

	string ButtonDe { get; }

	string ButtonFr { get; }

	string ButtonEs { get; }

	string ButtonIt { get; }

	string ButtonPt { get; }

	string ButtonJa { get; }

	string ButtonZh { get; }

	string ButtonKo { get; }

	string ButtonUk { get; }

	string Action { get; }

	bool HasLoot { get; }
}

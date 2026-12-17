using System;

namespace BlackDeck;

[Serializable]
public enum NetworkCode
{
	Ignored = -1,
	Success = 0,
	LogicError = 1,
	BadRequest = 2,
	RequestIsDead = 3,
	WrongSessionId = 16,
	WrongBuildHash = 17,
	WrongMD5Key = 18,
	WrongBundle = 19,
	PurchaseValidationFailed = 30,
	PurchaseValidationSeenBefore = 31,
	HasNoGuild = 40,
	FragmentHelpNotExist = 41,
	UserAlreadyInGuild = 42,
	GuildMessageNotFound = 43,
	UserHasNoGuild = 44,
	GuildIsNotExist = 45,
	UserRankToLower = 46,
	GuildIsFull = 47,
	UserHasPendingGuildOperation = 48,
	GuildHasPendingOperation = 49,
	UserNotChampion = 50,
	NotEnoughGuildChampions = 51,
	BattleAlreadyStarted = 52,
	PlayerDecksNotFound = 53,
	WarNotFound = 54,
	UnableSetChampion = 55,
	UnableSetChampionPosition = 56,
	FreePointsAlreadyCollect = 57,
	MaxBattleCountReached = 58,
	Conflict = 59
}

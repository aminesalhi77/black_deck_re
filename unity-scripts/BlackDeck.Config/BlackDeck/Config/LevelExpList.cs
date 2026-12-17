using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class LevelExpList : ILevelExpList
{
	[SerializeField]
	internal List<int> Values;

	IReadOnlyList<int> ILevelExpList.Values => null;
}

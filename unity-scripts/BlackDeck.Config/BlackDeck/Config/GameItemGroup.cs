using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class GameItemGroup : IGameItemGroup, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class _003CGetAllLootItems_003Ed__19 : IEnumerable<IDataLootConfig>, IEnumerable, IEnumerator<IDataLootConfig>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDataLootConfig _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public GameItemGroup _003C_003E4__this;

		private List<GameItemWeight>.Enumerator _003C_003E7__wrap1;

		IDataLootConfig IEnumerator<IDataLootConfig>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetAllLootItems_003Ed__19(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IDataLootConfig> IEnumerable<IDataLootConfig>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[SerializeField]
	private string groupID;

	[SerializeField]
	[JsonProperty("groupType")]
	private ConfigEnums.LootGroupType groupType;

	[SerializeField]
	[JsonProperty("Amount")]
	private int amount;

	[JsonProperty("weight")]
	[SerializeField]
	private float weight;

	[JsonProperty("Items")]
	[SerializeField]
	private List<GameItemWeight> items;

	[HideInInspector]
	[SerializeField]
	internal string[]? itemGroupRaw;

	[JsonProperty("GroupID")]
	public string GroupID => null;

	public ConfigEnums.LootGroupType GroupType => ConfigEnums.LootGroupType.And;

	[JsonIgnore]
	public IReadOnlyList<IGameItemWeight> Items => null;

	[JsonIgnore]
	public bool IsFragmentSummonGroup => false;

	public IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1)
	{
		return null;
	}

	public bool IsContainsCardSkin(string cardSkinId)
	{
		return false;
	}

	public GameItemGroup(string[] inStr, int startIndex, string groupID, string groupType)
	{
	}

	public GameItemGroup(string[] inStr, int startIndex, string groupID)
	{
	}

	private void Initialize(string[] inStr, int startIndex)
	{
	}

	[IteratorStateMachine(typeof(_003CGetAllLootItems_003Ed__19))]
	private IEnumerable<IDataLootConfig> GetAllLootItems()
	{
		return null;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}

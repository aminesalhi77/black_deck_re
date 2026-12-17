using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelDeck : DataModelBase, IDataModelDeck
{
	[CompilerGenerated]
	private sealed class _003CGetAllCardsIds_003Ed__22 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string? _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DataModelDeck _003C_003E4__this;

		private List<string>.Enumerator _003C_003E7__wrap1;

		string IEnumerator<string>.Current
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
		public _003CGetAllCardsIds_003Ed__22(int _003C_003E1__state)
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
		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[JsonIgnore]
	string IDataModelDeck.GetLeaderID => null;

	[JsonIgnore]
	IReadOnlyList<string> IDataModelDeck.CardsIds => null;

	[JsonIgnore]
	string IDataModelDeck.DeckID => null;

	[JsonProperty("LeaderID")]
	public string LeaderID { get; internal set; }

	[JsonProperty("CardsIds")]
	public List<string> CardsIds { get; internal set; }

	[JsonProperty("DeckID")]
	public string DeckID { get; set; }

	[ProtoMember(1, Name = "LeaderID")]
	[JsonIgnore]
	public string LeaderIDProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "CardsIds")]
	[JsonIgnore]
	public List<string> CardsIdsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "DeckID")]
	[JsonIgnore]
	public string DeckIDProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelDeck()
	{
	}

	public DataModelDeck(IDataModelDeck other)
	{
	}

	public DataModelDeck(string leaderId, IReadOnlyList<string> cardsIDs, string deckID = null)
	{
	}

	public void UpdateModelDeck(string leaderId, IReadOnlyList<string> cardsIDs, string deckID = null)
	{
	}

	[IteratorStateMachine(typeof(_003CGetAllCardsIds_003Ed__22))]
	public IEnumerable<string> GetAllCardsIds()
	{
		return null;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.UI;

public struct CardFilter(FilterCardPopUp.FilterAttackType attackType, ConfigEnums.FractionType fraction, int rank, int tribeId)
{
	[CompilerGenerated]
	private sealed class _003CApply_003Ed__9 : IEnumerable<IDeckCard>, IEnumerable, IEnumerator<IDeckCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IDeckCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDeckCard> cards;

		public IEnumerable<IDeckCard> _003C_003E3__cards;

		public CardFilter _003C_003E4__this;

		public CardFilter _003C_003E3___003C_003E4__this;

		private IEnumerator<IDeckCard> _003C_003E7__wrap1;

		IDeckCard IEnumerator<IDeckCard>.Current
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
		public _003CApply_003Ed__9(int _003C_003E1__state)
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
		IEnumerator<IDeckCard> IEnumerable<IDeckCard>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public ConfigEnums.CardTypes CardType = ConfigEnums.CardTypes.Unit;

	public FilterCardPopUp.FilterAttackType AttackType = FilterCardPopUp.FilterAttackType.All;

	public ConfigEnums.FractionType Fraction = ConfigEnums.FractionType.None;

	public int Rank = 0;

	public int TribeId = 0;

	public static CardFilter Empty;

	public bool IsMatch(IDeckCard deckCard)
	{
		return false;
	}

	public bool IsMatch(IConfigCard configCard)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CApply_003Ed__9))]
	public IEnumerable<IDeckCard> Apply(IEnumerable<IDeckCard> cards)
	{
		return null;
	}

	public static bool operator ==(CardFilter left, CardFilter right)
	{
		return false;
	}

	public static bool operator !=(CardFilter left, CardFilter right)
	{
		return false;
	}
}

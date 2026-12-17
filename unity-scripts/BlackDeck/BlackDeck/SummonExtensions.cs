using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck;

public static class SummonExtensions
{
	[CompilerGenerated]
	private sealed class _003CGetCards_003Ed__0 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDataSummonCard> summonCards;

		public IEnumerable<IDataSummonCard> _003C_003E3__summonCards;

		private DateTime currentTime;

		public DateTime _003C_003E3__currentTime;

		private IEnumerator<IDataSummonCard> _003C_003E7__wrap1;

		private IEnumerator<IConfigCard> _003C_003E7__wrap2;

		IConfigCard IEnumerator<IConfigCard>.Current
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
		public _003CGetCards_003Ed__0(int _003C_003E1__state)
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

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetCards_003Ed__1 : IEnumerable<IConfigCard>, IEnumerable, IEnumerator<IConfigCard>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private IConfigCard _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IEnumerable<IDataSummonCard> summonCards;

		public IEnumerable<IDataSummonCard> _003C_003E3__summonCards;

		private ConfigEnums.SummonRarityType rarity;

		public ConfigEnums.SummonRarityType _003C_003E3__rarity;

		private DateTime currentTime;

		public DateTime _003C_003E3__currentTime;

		private IEnumerator<IDataSummonCard> _003C_003E7__wrap1;

		private IEnumerator<IConfigCard> _003C_003E7__wrap2;

		IConfigCard IEnumerator<IConfigCard>.Current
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
		public _003CGetCards_003Ed__1(int _003C_003E1__state)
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

		private void _003C_003Em__Finally2()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<IConfigCard> IEnumerable<IConfigCard>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[IteratorStateMachine(typeof(_003CGetCards_003Ed__0))]
	public static IEnumerable<IConfigCard> GetCards(this IEnumerable<IDataSummonCard> summonCards, DateTime currentTime)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetCards_003Ed__1))]
	public static IEnumerable<IConfigCard> GetCards(this IEnumerable<IDataSummonCard> summonCards, ConfigEnums.SummonRarityType rarity, DateTime currentTime)
	{
		return null;
	}
}

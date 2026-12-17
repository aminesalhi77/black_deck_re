using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BlackDeck.UI;

public static class CardUpgradedUtils
{
	public struct SkillUpdateData
	{
		public IConfigAbilityBase firstAbility;

		public IConfigAbilityBase abilityLocalization;

		public string title;

		public string left;

		public string right;
	}

	[CompilerGenerated]
	private sealed class _003CGetSkillUpdateData_003Ed__1 : IEnumerable<SkillUpdateData>, IEnumerable, IEnumerator<SkillUpdateData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private SkillUpdateData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private IDeckCard deckCard;

		public IDeckCard _003C_003E3__deckCard;

		private ConfigEnums.AbilitySlot abilitySlot;

		public ConfigEnums.AbilitySlot _003C_003E3__abilitySlot;

		private int oldLevel;

		public int _003C_003E3__oldLevel;

		private int level;

		public int _003C_003E3__level;

		private bool _003CisOpenState_003E5__2;

		private IConfigAbilityBase _003CfirstAbility_003E5__3;

		private IConfigAbilityBase _003CsecondAbility_003E5__4;

		private Dictionary<BlackDeck.Config.CardPropertyType, List<IConfigAbilityBase>>.Enumerator _003C_003E7__wrap4;

		SkillUpdateData IEnumerator<SkillUpdateData>.Current
		{
			[DebuggerHidden]
			get
			{
				return default;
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
		public _003CGetSkillUpdateData_003Ed__1(int _003C_003E1__state)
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
		IEnumerator<SkillUpdateData> IEnumerable<SkillUpdateData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[IteratorStateMachine(typeof(_003CGetSkillUpdateData_003Ed__1))]
	public static IEnumerable<SkillUpdateData> GetSkillUpdateData(IDeckCard deckCard, ConfigEnums.AbilitySlot abilitySlot, int level, int oldLevel)
	{
		return null;
	}

	private static string GetAbilityValueLocalization(string value)
	{
		return null;
	}
}

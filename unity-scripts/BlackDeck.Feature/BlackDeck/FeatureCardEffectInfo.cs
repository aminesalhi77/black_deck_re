using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BlackDeck.Features;
using UnityEngine;

namespace BlackDeck;

public class FeatureCardEffectInfo : FeatureBase, IFeatureCardEffectInfo, IFeature
{
	[CompilerGenerated]
	private sealed class _003CGetAllBattleCardEffects_003Ed__9 : IEnumerable<BattleCardEffectUIData>, IEnumerable, IEnumerator<BattleCardEffectUIData>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private BattleCardEffectUIData _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public FeatureCardEffectInfo _003C_003E4__this;

		private IBattleCard battleCard;

		public IBattleCard _003C_003E3__battleCard;

		private IReadOnlyList<IConfigSetEquipment> _003CsetEquipments_003E5__2;

		private IEnumerator<IBattleCardEffect> _003C_003E7__wrap2;

		private IEnumerator<IConfigSetEquipment> _003C_003E7__wrap3;

		private IConfigSetEquipment _003CsetEquipment_003E5__5;

		private IEnumerator<IConfigEquipmentEffect> _003C_003E7__wrap5;

		private Color _003CeffectColor_003E5__7;

		private Dictionary<BlackDeck.Config.CardPropertyType, float>.Enumerator _003C_003E7__wrap7;

		BattleCardEffectUIData IEnumerator<BattleCardEffectUIData>.Current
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
		public _003CGetAllBattleCardEffects_003Ed__9(int _003C_003E1__state)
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

		private void _003C_003Em__Finally3()
		{
		}

		private void _003C_003Em__Finally4()
		{
		}

		private void _003C_003Em__Finally5()
		{
		}

		private void _003C_003Em__Finally6()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<BattleCardEffectUIData> IEnumerable<BattleCardEffectUIData>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureCardInfo _featureCardInfo;

	public bool IsCardEffectDebug { get; set; }

	public override void OnInitialized()
	{
	}

	public IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard)
	{
		return null;
	}

	private bool TryMerge(IEnumerable<BattleCardEffectUIData> existingEffects, BattleCardEffectUIData newEffect)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CGetAllBattleCardEffects_003Ed__9))]
	private IEnumerable<BattleCardEffectUIData> GetAllBattleCardEffects(IBattleCard battleCard)
	{
		return null;
	}

	private bool TryCreateEffectUIData(IBattleCard battleCard, IBattleCardEffect effect, IReadOnlyList<IConfigSetEquipment> setEquipments, BattleCardEffectStatus effectStatus, out BattleCardEffectUIData effectUIData)
	{
		effectUIData = null;
		return false;
	}

	private bool IsShowEffect(IBattleCardEffect effect)
	{
		return false;
	}

	private IConfigSetEquipment GetSetEquipment(IReadOnlyList<IConfigSetEquipment> equipments, IConfigAbilityBase configAbilityBase)
	{
		return null;
	}

	private Color GetEffectColor(ConfigEnums.AbilityEffectQualityType abilityEffectQualityType)
	{
		return default;
	}
}

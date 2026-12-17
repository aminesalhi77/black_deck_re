using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace BlackDeck;

public interface IFeatureEquipmentCollection : IFeature
{
	int FreeSlots { get; }

	bool IsFullSlots { get; }

	IReadOnlyCollection<IDataModelEquipment> Equipments { get; }

	event Action<IReadOnlyList<IDataModelEquipment>, IReadOnlyList<IDataModelEquipment>, string, bool, ConfigEnums.EquipUnEquipEquipmentEventSource> OnEquipUnEquipEquipmentChanged;

	event Action OnSellEquipments;

	event Action<IDataModelEquipment> OnRemovedNewBadgeChanged;

	void RemoveNewEquipmentBadge(IDataModelEquipment equipment);

	UniTask EquipUnEquipEquipment(IDataModelEquipment? equipID, IDataModelEquipment? unEquipID, string cardId, bool isDestroy);

	UniTask UndoAutoEquipEquipment(string cardId, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

	UniTask UndoAutoEquipEquipments(IReadOnlyList<string> cardIds, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

	void ResetAutoEquipUndo();

	void ResetAutoEquipUndo(string cardId);

	bool CanAutoEquipUndo(string cardId);

	bool CanAutoEquipBest(string cardId, out IReadOnlyList<IDataModelEquipment> autoEquipments);

	bool CanAutoEquipBestInEmptySlots(IReadOnlyList<string> cardIds, out Dictionary<string, IReadOnlyList<IDataModelEquipment>> autoEquipments);

	UniTask AutoEquipEquipment(string cardId, IReadOnlyList<IDataModelEquipment> autoEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

	UniTask AutoEquipEquipments(IReadOnlyDictionary<string, IReadOnlyList<IDataModelEquipment>> cardsEquipments, ConfigEnums.EquipUnEquipEquipmentEventSource source, CancellationToken token);

	IReadOnlyList<IConfigSetEquipment> GetAllSetsInfo();

	IReadOnlyList<IConfigSetEquipment> GetAllSetsInCard(IDeckCard card);

	IReadOnlyList<(string, List<IDataModelEquipment>)> GetAllSetsEquipmentsInCard(IDeckCard card);

	IConfigSetEquipment GetSetConfig(string setId);

	bool IsCardSlotUnLocked(IDeckCard card, EquipmentSlot slot);

	IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(string cardId);

	IReadOnlyList<IConfigEquipmentLockSlot> GetCardLockedSlots(IDeckCard card);

	UniTask UnEquipAllEquipment(IDeckCard card, CancellationToken token);

	int GetSellPriceEquipment(IDataModelEquipment equipment);

	void SellEquipments(List<IDataModelEquipment> equipments);

	bool IsNotStackSetEffects(IDeckCard card, IDataModelEquipment equipment, out string tag);

	bool IsNotHeroSetEffects(IDeckCard card, string tag);

	string GetAttributeShortName(IDataModelEquipment equipment, IDataModelEquipmentAttribute attribute);

	string GetIconName(IDataModelEquipment dataEquipment);

	string GetSetIconName(IDataModelEquipment dataEquipment);

	Color GetSetColor(IDataModelEquipment dataEquipment);

	string GetSetName(IDataModelEquipment dataEquipment);
}

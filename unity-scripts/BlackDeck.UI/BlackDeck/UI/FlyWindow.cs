using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace BlackDeck.UI;

public class FlyWindow : BaseWindow, ISubWindow
{
	private int _flyCoinCount;

	private int _flyGemCount;

	private int _flyStaminaCount;

	private int _flyStaminaArenaCount;

	private int _flyAdTicketCount;

	private int _flyEssenceCount;

	private int _flyClassPointCount;

	private int _flyCardLevelPointCount;

	private int _flyFoodCount;

	private float _distance;

	private float _rand;

	private readonly List<FlyElement> _coins;

	private readonly List<FlyElement> _gems;

	private readonly List<FlyElement> _stamina;

	private readonly List<FlyElement> _staminaArena;

	private readonly List<FlyElement> _adTicket;

	private readonly List<FlyElement> _essence;

	private readonly List<FlyElement> _classPoint;

	private readonly List<FlyElement> _cardLevelPoint;

	private readonly List<FlyElement> _food;

	private readonly List<Tween> _moveTween;

	private readonly List<Tween> _scaleTween;

	private readonly Dictionary<FlyPrefab, int> _flyPrefabs;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void AnimationShow(bool animated = true)
	{
	}

	protected override void AnimationHide(bool animated = true)
	{
	}

	public void SpawnFly(int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult = 1f)
	{
	}

	private bool TrySpawnFly(TopPanel topPanel, int count, Vector3 startPosition, FlyPrefab flyPrefab, float flyTimedMult)
	{
		return false;
	}

	private void FlyDestroy(FlyElement obj, FlyPrefab flyPrefab)
	{
	}

	private Vector2 PixelPosition(Vector3 pos)
	{
		return default;
	}

	private bool IsFlyOver()
	{
		return false;
	}
}

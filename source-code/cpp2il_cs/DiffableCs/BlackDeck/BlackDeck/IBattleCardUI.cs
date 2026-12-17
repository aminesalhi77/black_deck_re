namespace BlackDeck;

[NullableContext(1)]
public interface IBattleCardUI
{

	public IBattleCardUIFX FX
	{
		 get { } //Length: 0
	}

	public IBattleCardUILogic Logic
	{
		 get { } //Length: 0
	}

	public CardOrderEffectsType Order
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Vector3 PositionOnDesk
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public RectTransform Rect
	{
		 get { } //Length: 0
	}

	public Vector2 ScaleDefault
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IBattleCardUIFX get_FX() { }

	public IBattleCardUILogic get_Logic() { }

	public CardOrderEffectsType get_Order() { }

	public Vector3 get_PositionOnDesk() { }

	public RectTransform get_Rect() { }

	public Vector2 get_ScaleDefault() { }

	public void Release() { }

	public void set_Order(CardOrderEffectsType value) { }

	public void set_PositionOnDesk(Vector3 value) { }

	public void set_ScaleDefault(Vector2 value) { }

	public void Setup(IBattleCard card) { }

}


namespace SimpleSpritePacker;

public class SPAction
{
	internal enum ActionType
	{
		Sprite_Add = 0,
		Sprite_Remove = 1,
	}

	public ActionType actionType; //Field offset: 0x10
	[Nullable(1)]
	public object resource; //Field offset: 0x18
	[Nullable(1)]
	public SPSpriteInfo spriteInfo; //Field offset: 0x20

	public SPAction() { }

}


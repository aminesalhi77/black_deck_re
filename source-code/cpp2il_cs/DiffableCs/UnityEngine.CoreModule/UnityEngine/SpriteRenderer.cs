namespace UnityEngine;

[NativeType("Runtime/Graphics/Mesh/SpriteRenderer.h")]
[RequireComponent(typeof(Transform))]
public sealed class SpriteRenderer : Renderer
{
	private UnityEvent<SpriteRenderer> m_SpriteChangeEvent; //Field offset: 0x18

	public Color color
	{
		 set { } //Length: 84
	}

	public Sprite sprite
	{
		 get { } //Length: 60
	}

	public SpriteRenderer() { }

	public Sprite get_sprite() { }

	[RequiredByNativeCode]
	private void InvokeSpriteChanged() { }

	public void set_color(Color value) { }

	private void set_color_Injected(ref Color value) { }

}


namespace Spine;

[NullableContext(1)]
public interface IHasTextureRegion
{

	public TextureRegion Region
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Sequence Sequence
	{
		 get { } //Length: 0
	}

	public TextureRegion get_Region() { }

	public Sequence get_Sequence() { }

	public void set_Region(TextureRegion value) { }

	public void UpdateRegion() { }

}


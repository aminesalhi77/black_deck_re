namespace Spine;

public interface IHasTextureRegion
{
	TextureRegion Region { get; set; }

	Sequence Sequence { get; }

	void UpdateRegion();
}

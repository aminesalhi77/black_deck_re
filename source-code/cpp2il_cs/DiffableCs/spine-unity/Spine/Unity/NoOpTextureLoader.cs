namespace Spine.Unity;

public class NoOpTextureLoader : TextureLoader
{

	public NoOpTextureLoader() { }

	[NullableContext(1)]
	public override void Load(AtlasPage page, string path) { }

}


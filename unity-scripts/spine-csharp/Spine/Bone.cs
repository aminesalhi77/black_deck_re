namespace Spine;

public class Bone : IUpdatable
{
	public static bool yDown;

	internal BoneData data;

	internal Skeleton skeleton;

	internal Bone parent;

	internal ExposedList<Bone> children;

	internal float x;

	internal float y;

	internal float rotation;

	internal float scaleX;

	internal float scaleY;

	internal float shearX;

	internal float shearY;

	internal float ax;

	internal float ay;

	internal float arotation;

	internal float ascaleX;

	internal float ascaleY;

	internal float ashearX;

	internal float ashearY;

	internal float a;

	internal float b;

	internal float worldX;

	internal float c;

	internal float d;

	internal float worldY;

	internal bool sorted;

	internal bool active;

	public BoneData Data => null;

	public Skeleton Skeleton => null;

	public Bone Parent => null;

	public ExposedList<Bone> Children => null;

	public bool Active => false;

	public float X
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Y
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Rotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float ScaleX
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float ScaleY
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float AppliedRotation
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float AX
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float AY
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float AScaleX => 0f;

	public float AScaleY => 0f;

	public float A => 0f;

	public float B => 0f;

	public float C => 0f;

	public float D => 0f;

	public float WorldX => 0f;

	public float WorldY => 0f;

	public float WorldRotationX => 0f;

	public float WorldScaleX => 0f;

	public float WorldScaleY => 0f;

	public Bone(BoneData data, Skeleton skeleton, Bone parent)
	{
	}

	public void Update()
	{
	}

	public void UpdateWorldTransform(float x, float y, float rotation, float scaleX, float scaleY, float shearX, float shearY)
	{
	}

	public void SetToSetupPose()
	{
	}

	public void UpdateAppliedTransform()
	{
	}

	public void LocalToWorld(float localX, float localY, out float worldX, out float worldY)
	{
		worldX = default;
		worldY = default;
	}

	public override string ToString()
	{
		return null;
	}
}

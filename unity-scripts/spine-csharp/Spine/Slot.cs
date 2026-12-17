namespace Spine;

public class Slot
{
	internal SlotData data;

	internal Bone bone;

	internal float r;

	internal float g;

	internal float b;

	internal float a;

	internal float r2;

	internal float g2;

	internal float b2;

	internal bool hasSecondColor;

	internal Attachment attachment;

	internal int sequenceIndex;

	internal ExposedList<float> deform;

	internal int attachmentState;

	public SlotData Data => null;

	public Bone Bone => null;

	public Skeleton Skeleton => null;

	public float R => 0f;

	public float G => 0f;

	public float B => 0f;

	public float A => 0f;

	public float R2 => 0f;

	public float G2 => 0f;

	public float B2 => 0f;

	public bool HasSecondColor => false;

	public Attachment Attachment
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int SequenceIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ExposedList<float> Deform => null;

	public Slot(SlotData data, Bone bone)
	{
	}

	public void ClampColor()
	{
	}

	public void ClampSecondColor()
	{
	}

	public void SetToSetupPose()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

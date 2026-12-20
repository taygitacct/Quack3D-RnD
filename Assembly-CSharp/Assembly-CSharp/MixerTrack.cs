using System;
using UnityEngine;

// Token: 0x0200059B RID: 1435
[Serializable]
public class MixerTrack
{
	// Token: 0x17000444 RID: 1092
	// (get) Token: 0x060023F0 RID: 9200 RVA: 0x000D47AB File Offset: 0x000D29AB
	public float Volume
	{
		get
		{
			if (this.MinVolume == this.MaxVolume)
			{
				return this.MinVolume;
			}
			return UnityEngine.Random.Range(this.MinVolume, this.MaxVolume);
		}
	}

	// Token: 0x17000445 RID: 1093
	// (get) Token: 0x060023F1 RID: 9201 RVA: 0x000D47D3 File Offset: 0x000D29D3
	public float Pitch
	{
		get
		{
			if (this.MinPitch == 1f && this.MaxPitch == 1f)
			{
				return 1f;
			}
			return UnityEngine.Random.Range(this.MinPitch, this.MaxPitch);
		}
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x000D4808 File Offset: 0x000D2A08
	public static MixerTrack Clone(MixerTrack mt)
	{
		return new MixerTrack
		{
			Name = mt.Name,
			Clip = mt.Clip,
			Loop = mt.Loop,
			MinVolume = mt.MinVolume,
			MaxVolume = mt.MaxVolume,
			MinPitch = mt.MinPitch,
			MaxPitch = mt.MaxPitch
		};
	}

	// Token: 0x0400222F RID: 8751
	[ReadOnly]
	public string Name;

	// Token: 0x04002230 RID: 8752
	public AudioClip Clip;

	// Token: 0x04002231 RID: 8753
	public MixerTrack.TagType Tag;

	// Token: 0x04002232 RID: 8754
	public bool Loop;

	// Token: 0x04002233 RID: 8755
	public float MinVolume = 0.3f;

	// Token: 0x04002234 RID: 8756
	public float MaxVolume = 0.3f;

	// Token: 0x04002235 RID: 8757
	public bool AutoPlay;

	// Token: 0x04002236 RID: 8758
	public float MinPitch = 1f;

	// Token: 0x04002237 RID: 8759
	public float MaxPitch = 1f;

	// Token: 0x02000BA6 RID: 2982
	public enum TagType
	{
		// Token: 0x04004853 RID: 18515
		NONE,
		// Token: 0x04004854 RID: 18516
		ATTACK,
		// Token: 0x04004855 RID: 18517
		DEATH,
		// Token: 0x04004856 RID: 18518
		TRAVELFORM
	}
}

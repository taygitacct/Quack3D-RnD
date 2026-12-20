using System;
using PigeonCoopToolkit.Utillities;
using UnityEngine;

// Token: 0x02000246 RID: 582
public class PitchShifter : MonoBehaviour
{
	// Token: 0x06000FDC RID: 4060 RVA: 0x0005D1DC File Offset: 0x0005B3DC
	private void Start()
	{
		this.src.pitch = UnityEngine.Random.Range(this.pitchRange.Min, this.pitchRange.Max);
	}

	// Token: 0x04000BA4 RID: 2980
	public PigeonCoopToolkit.Utillities.Range pitchRange;

	// Token: 0x04000BA5 RID: 2981
	public AudioSource src;
}

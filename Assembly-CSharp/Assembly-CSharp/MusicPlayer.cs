using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200059C RID: 1436
public class MusicPlayer : MonoBehaviour
{
	// Token: 0x04002238 RID: 8760
	public string SoundName;

	// Token: 0x04002239 RID: 8761
	public bool PlayOnAwake;

	// Token: 0x0400223A RID: 8762
	public bool LoopPlaylist = true;

	// Token: 0x0400223B RID: 8763
	public bool Shuffle;

	// Token: 0x0400223C RID: 8764
	public MixerTrack IntroMusic;

	// Token: 0x0400223D RID: 8765
	public List<MixerTrack> Playlist;
}

using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class SelectChannel : MonoBehaviour
{
	// Token: 0x0600008D RID: 141 RVA: 0x000066C0 File Offset: 0x000048C0
	private void Start()
	{
		SFXType sfxType;
		switch (this.myAudioChannel)
		{
		case SelectChannel.AudioChannel.Master:
			sfxType = SFXType.Master;
			break;
		case SelectChannel.AudioChannel.SFX:
			sfxType = SFXType.SFX;
			break;
		case SelectChannel.AudioChannel.BGM:
			sfxType = SFXType.BGM;
			break;
		case SelectChannel.AudioChannel.Cinematic:
			sfxType = SFXType.Cinematic;
			break;
		case SelectChannel.AudioChannel.Ambient:
			sfxType = SFXType.Ambient;
			break;
		default:
			sfxType = SFXType.NotClassified;
			break;
		}
		AudioManager.SetAudioSourceChannel(base.GetComponent<AudioSource>(), sfxType);
	}

	// Token: 0x0400007A RID: 122
	public SelectChannel.AudioChannel myAudioChannel;

	// Token: 0x020008ED RID: 2285
	public enum AudioChannel
	{
		// Token: 0x04003B58 RID: 15192
		Master,
		// Token: 0x04003B59 RID: 15193
		SFX,
		// Token: 0x04003B5A RID: 15194
		BGM,
		// Token: 0x04003B5B RID: 15195
		Cinematic,
		// Token: 0x04003B5C RID: 15196
		Ambient
	}
}

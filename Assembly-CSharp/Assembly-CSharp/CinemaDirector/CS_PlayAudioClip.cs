using System;

namespace CinemaDirector
{
	// Token: 0x020008D8 RID: 2264
	[CutsceneItem("Artix", "Play Custom Audio Clip", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_PlayAudioClip : CinemaGlobalEvent
	{
		// Token: 0x06003D51 RID: 15697 RVA: 0x00199664 File Offset: 0x00197864
		public override void Trigger()
		{
			if (Cutscene.Seeking)
			{
				return;
			}
			AudioManager.PlaySFXByMixerTrack(this.Audio, new AudioClipSettings(this.Audio.Clip.name, SFXType.NotClassified, 0f, null, base.gameObject.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}

		// Token: 0x04003AFE RID: 15102
		public MixerTrack Audio;

		// Token: 0x04003AFF RID: 15103
		public bool is3D;

		// Token: 0x04003B00 RID: 15104
		public string GroupName = "Battle";
	}
}

using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200088D RID: 2189
	[CutsceneItem("Audio", "Play Audio", typeof(AudioClip), new CutsceneItemGenre[]
	{
		CutsceneItemGenre.AudioClipItem
	})]
	public class CinemaAudio : TimelineActionFixed
	{
		// Token: 0x06003B81 RID: 15233 RVA: 0x00192F9D File Offset: 0x0019119D
		public void Trigger()
		{
		}

		// Token: 0x06003B82 RID: 15234 RVA: 0x00192F9F File Offset: 0x0019119F
		public void End()
		{
			this.Stop();
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x00192FA8 File Offset: 0x001911A8
		public void UpdateTime(float time, float deltaTime)
		{
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component != null && component.clip != null)
			{
				component.mute = false;
				time = Mathf.Clamp(time, 0f, component.clip.length) + base.InTime;
				if ((double)(component.clip.length - time) > 0.0001)
				{
					if (base.Cutscene.State == Cutscene.CutsceneState.Scrubbing)
					{
						component.time = time;
					}
					if (!component.isPlaying)
					{
						component.time = time;
						component.Play();
					}
				}
			}
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x00193044 File Offset: 0x00191244
		public void Resume()
		{
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component != null && this.wasPlaying)
			{
				component.Play();
			}
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x00193074 File Offset: 0x00191274
		public void Pause()
		{
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component != null)
			{
				this.wasPlaying = false;
				if (component.isPlaying)
				{
					this.wasPlaying = true;
				}
				component.Pause();
			}
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x001930B4 File Offset: 0x001912B4
		public override void Stop()
		{
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component)
			{
				component.Stop();
			}
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x001930DC File Offset: 0x001912DC
		public void SetTime(float audioTime)
		{
			AudioSource component = base.gameObject.GetComponent<AudioSource>();
			if (component != null && component.clip != null)
			{
				audioTime = Mathf.Clamp(audioTime, 0f, component.clip.length);
				if ((double)(component.clip.length - audioTime) > 0.0001)
				{
					component.time = audioTime;
				}
			}
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x00193144 File Offset: 0x00191344
		public override void SetDefaults(UnityEngine.Object PairedItem)
		{
			AudioClip audioClip = PairedItem as AudioClip;
			if (audioClip != null)
			{
				AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
				audioSource.clip = audioClip;
				base.Firetime = 0f;
				base.Duration = audioClip.length;
				base.InTime = 0f;
				base.OutTime = audioClip.length;
				base.ItemLength = audioClip.length;
				audioSource.playOnAwake = false;
			}
		}

		// Token: 0x04003A23 RID: 14883
		private bool wasPlaying;
	}
}

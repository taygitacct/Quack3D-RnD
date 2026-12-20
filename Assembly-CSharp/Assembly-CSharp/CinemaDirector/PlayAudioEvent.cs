using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000867 RID: 2151
	[CutsceneItem("Audio Source", "Play Audio", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PlayAudioEvent : CinemaActorAction
	{
		// Token: 0x06003A9A RID: 15002 RVA: 0x00190FB0 File Offset: 0x0018F1B0
		public void Update()
		{
			if (!this.loop && this.audioClip)
			{
				base.Duration = this.audioClip.length;
				return;
			}
			base.Duration = -1f;
		}

		// Token: 0x06003A9B RID: 15003 RVA: 0x00190FE4 File Offset: 0x0018F1E4
		public override void Trigger(GameObject Actor)
		{
			AudioSource audioSource = Actor.GetComponent<AudioSource>();
			if (!audioSource)
			{
				audioSource = Actor.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
			}
			if (audioSource.clip != this.audioClip)
			{
				audioSource.clip = this.audioClip;
			}
			audioSource.time = 0f;
			audioSource.loop = this.loop;
			audioSource.Play();
		}

		// Token: 0x06003A9C RID: 15004 RVA: 0x0019104C File Offset: 0x0018F24C
		public override void UpdateTime(GameObject Actor, float runningTime, float deltaTime)
		{
			AudioSource audioSource = Actor.GetComponent<AudioSource>();
			if (!audioSource)
			{
				audioSource = Actor.AddComponent<AudioSource>();
				audioSource.playOnAwake = false;
			}
			if (audioSource.clip != this.audioClip)
			{
				audioSource.clip = this.audioClip;
			}
			if (audioSource.isPlaying)
			{
				return;
			}
			audioSource.time = deltaTime;
			audioSource.Play();
		}

		// Token: 0x06003A9D RID: 15005 RVA: 0x001910AC File Offset: 0x0018F2AC
		public override void Resume(GameObject Actor)
		{
			AudioSource component = Actor.GetComponent<AudioSource>();
			if (!component)
			{
				return;
			}
			component.time = base.Cutscene.RunningTime - base.Firetime;
			if (this.wasPlaying)
			{
				component.Play();
			}
		}

		// Token: 0x06003A9E RID: 15006 RVA: 0x001910F0 File Offset: 0x0018F2F0
		public override void Pause(GameObject Actor)
		{
			AudioSource component = Actor.GetComponent<AudioSource>();
			this.wasPlaying = false;
			if (component && component.isPlaying)
			{
				this.wasPlaying = true;
			}
			if (component)
			{
				component.Pause();
			}
		}

		// Token: 0x06003A9F RID: 15007 RVA: 0x00191130 File Offset: 0x0018F330
		public override void End(GameObject Actor)
		{
			AudioSource component = Actor.GetComponent<AudioSource>();
			if (component)
			{
				component.Stop();
			}
		}

		// Token: 0x040039C6 RID: 14790
		public AudioClip audioClip;

		// Token: 0x040039C7 RID: 14791
		public bool loop;

		// Token: 0x040039C8 RID: 14792
		private bool wasPlaying;
	}
}

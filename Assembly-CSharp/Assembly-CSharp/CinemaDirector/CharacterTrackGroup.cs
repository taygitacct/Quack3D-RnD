using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D2 RID: 2258
	[TrackGroup("Character Track Group", new TimelineTrackGenre[]
	{
		TimelineTrackGenre.CharacterTrack
	})]
	public class CharacterTrackGroup : ActorTrackGroup, IRevertable, IBakeable
	{
		// Token: 0x06003D37 RID: 15671 RVA: 0x00198F18 File Offset: 0x00197118
		public void Bake()
		{
			if (base.Actor == null || Application.isPlaying)
			{
				return;
			}
			Animator component = base.Actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			AnimatorCullingMode cullingMode = component.cullingMode;
			component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			List<RevertInfo> list = new List<RevertInfo>();
			MonoBehaviour[] componentsInChildren = base.GetComponentsInChildren<MonoBehaviour>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				IRevertable revertable = componentsInChildren[i] as IRevertable;
				if (revertable != null)
				{
					list.AddRange(revertable.CacheState());
				}
			}
			Vector3 localPosition = base.Actor.transform.localPosition;
			Quaternion localRotation = base.Actor.transform.localRotation;
			Vector3 localScale = base.Actor.transform.localScale;
			float num = 30f;
			int num2 = (int)(base.Cutscene.Duration * num + 2f);
			component.StopPlayback();
			component.recorderStartTime = 0f;
			component.StartRecording(num2);
			base.SetRunningTime(0f);
			for (int j = 0; j < num2 - 1; j++)
			{
				TimelineTrack[] tracks = this.GetTracks();
				for (int k = 0; k < tracks.Length; k++)
				{
					if (!(tracks[k] is DialogueTrack))
					{
						tracks[k].UpdateTrack((float)j * (1f / num), 1f / num);
					}
				}
				component.Update(1f / num);
			}
			component.recorderStopTime = (float)num2 * (1f / num);
			component.StopRecording();
			component.StartPlayback();
			this.hasBeenBaked = true;
			base.Actor.transform.localPosition = localPosition;
			base.Actor.transform.localRotation = localRotation;
			base.Actor.transform.localScale = localScale;
			for (int l = 0; l < list.Count; l++)
			{
				RevertInfo revertInfo = list[l];
				if (revertInfo != null && ((revertInfo.EditorRevert == RevertMode.Revert && !Application.isPlaying) || (revertInfo.RuntimeRevert == RevertMode.Revert && Application.isPlaying)))
				{
					revertInfo.Revert();
				}
			}
			component.cullingMode = cullingMode;
			base.Initialize();
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x0019912C File Offset: 0x0019732C
		public RevertInfo[] CacheState()
		{
			RevertInfo[] array = new RevertInfo[3];
			if (base.Actor == null)
			{
				return new RevertInfo[0];
			}
			array[0] = new RevertInfo(this, base.Actor.transform, "localPosition", base.Actor.transform.localPosition);
			array[1] = new RevertInfo(this, base.Actor.transform, "localRotation", base.Actor.transform.localRotation);
			array[2] = new RevertInfo(this, base.Actor.transform, "localScale", base.Actor.transform.localScale);
			return array;
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x001991E0 File Offset: 0x001973E0
		public override void Initialize()
		{
			base.Initialize();
			if (!Application.isPlaying)
			{
				if (base.Actor == null)
				{
					return;
				}
				Animator component = base.Actor.GetComponent<Animator>();
				if (component == null)
				{
					return;
				}
				component.StartPlayback();
			}
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x00199228 File Offset: 0x00197428
		public override void UpdateTrackGroup(float time, float deltaTime)
		{
			if (Application.isPlaying)
			{
				base.UpdateTrackGroup(time, deltaTime);
				return;
			}
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				if (!(tracks[i] is MecanimTrack))
				{
					tracks[i].UpdateTrack(time, deltaTime);
				}
			}
			if (base.Actor == null)
			{
				return;
			}
			Animator component = base.Actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			if (base.Actor.gameObject.activeInHierarchy)
			{
				component.playbackTime = time;
				component.Update(0f);
			}
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x001992B8 File Offset: 0x001974B8
		public override void SetRunningTime(float time)
		{
			if (Application.isPlaying)
			{
				TimelineTrack[] tracks = this.GetTracks();
				for (int i = 0; i < tracks.Length; i++)
				{
					tracks[i].SetTime(time);
				}
				return;
			}
			TimelineTrack[] tracks2 = this.GetTracks();
			for (int j = 0; j < tracks2.Length; j++)
			{
				if (!(tracks2[j] is MecanimTrack))
				{
					tracks2[j].SetTime(time);
				}
			}
			if (base.Actor == null)
			{
				return;
			}
			Animator component = base.Actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			if (base.Actor.gameObject.activeInHierarchy)
			{
				component.playbackTime = time;
				component.Update(0f);
			}
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x00199364 File Offset: 0x00197564
		public override void Stop()
		{
			base.Stop();
			if (!Application.isPlaying && this.hasBeenBaked)
			{
				this.hasBeenBaked = false;
				Animator component = base.Actor.GetComponent<Animator>();
				if (component == null)
				{
					return;
				}
				if (component.recorderStopTime > 0f && base.Actor.gameObject.activeInHierarchy)
				{
					component.StartPlayback();
					component.playbackTime = 0f;
					component.Update(0f);
					component.StopPlayback();
					component.Rebind();
				}
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06003D3D RID: 15677 RVA: 0x001993EA File Offset: 0x001975EA
		// (set) Token: 0x06003D3E RID: 15678 RVA: 0x001993F2 File Offset: 0x001975F2
		public RevertMode EditorRevertMode
		{
			get
			{
				return this.editorRevertMode;
			}
			set
			{
				this.editorRevertMode = value;
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06003D3F RID: 15679 RVA: 0x001993FB File Offset: 0x001975FB
		// (set) Token: 0x06003D40 RID: 15680 RVA: 0x00199403 File Offset: 0x00197603
		public RevertMode RuntimeRevertMode
		{
			get
			{
				return this.runtimeRevertMode;
			}
			set
			{
				this.runtimeRevertMode = value;
			}
		}

		// Token: 0x04003AE6 RID: 15078
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003AE7 RID: 15079
		[SerializeField]
		private RevertMode runtimeRevertMode;

		// Token: 0x04003AE8 RID: 15080
		private bool hasBeenBaked;
	}
}

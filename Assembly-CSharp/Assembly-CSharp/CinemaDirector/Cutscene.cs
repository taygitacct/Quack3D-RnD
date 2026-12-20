using System;
using System.Collections;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008A3 RID: 2211
	[ExecuteInEditMode]
	[Serializable]
	public class Cutscene : MonoBehaviour, IOptimizable
	{
		// Token: 0x140000ED RID: 237
		// (add) Token: 0x06003C12 RID: 15378 RVA: 0x00194BF4 File Offset: 0x00192DF4
		// (remove) Token: 0x06003C13 RID: 15379 RVA: 0x00194C2C File Offset: 0x00192E2C
		public event CutsceneHandler CutsceneStarted;

		// Token: 0x140000EE RID: 238
		// (add) Token: 0x06003C14 RID: 15380 RVA: 0x00194C64 File Offset: 0x00192E64
		// (remove) Token: 0x06003C15 RID: 15381 RVA: 0x00194C9C File Offset: 0x00192E9C
		public event CutsceneHandler CutsceneFinished;

		// Token: 0x140000EF RID: 239
		// (add) Token: 0x06003C16 RID: 15382 RVA: 0x00194CD4 File Offset: 0x00192ED4
		// (remove) Token: 0x06003C17 RID: 15383 RVA: 0x00194D0C File Offset: 0x00192F0C
		public event CutsceneHandler CutscenePaused;

		// Token: 0x06003C18 RID: 15384 RVA: 0x00194D44 File Offset: 0x00192F44
		public void Optimize()
		{
			if (this.canOptimize)
			{
				this.trackGroupCache = this.GetTrackGroups();
				this.hasBeenOptimized = true;
			}
			TrackGroup[] trackGroups = this.GetTrackGroups();
			for (int i = 0; i < trackGroups.Length; i++)
			{
				trackGroups[i].Optimize();
			}
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x00194D8C File Offset: 0x00192F8C
		public void Play()
		{
			if (this.state == Cutscene.CutsceneState.Inactive)
			{
				base.StartCoroutine(this.freshPlay());
			}
			else if (this.state == Cutscene.CutsceneState.Paused)
			{
				this.state = Cutscene.CutsceneState.Playing;
				base.StartCoroutine(this.updateCoroutine());
			}
			if (this.CutsceneStarted != null)
			{
				this.CutsceneStarted(this, new CutsceneEventArgs());
			}
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x00194DE6 File Offset: 0x00192FE6
		private IEnumerator freshPlay()
		{
			yield return base.StartCoroutine(this.PreparePlay());
			yield return null;
			this.state = Cutscene.CutsceneState.Playing;
			base.StartCoroutine(this.updateCoroutine());
			yield break;
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x00194DF8 File Offset: 0x00192FF8
		public void Pause()
		{
			if (this.state == Cutscene.CutsceneState.Playing)
			{
				base.StopCoroutine("updateCoroutine");
			}
			if (this.state == Cutscene.CutsceneState.PreviewPlaying || this.state == Cutscene.CutsceneState.Playing || this.state == Cutscene.CutsceneState.Scrubbing)
			{
				TrackGroup[] trackGroups = this.GetTrackGroups();
				for (int i = 0; i < trackGroups.Length; i++)
				{
					trackGroups[i].Pause();
				}
			}
			this.state = Cutscene.CutsceneState.Paused;
			if (this.CutscenePaused != null)
			{
				this.CutscenePaused(this, new CutsceneEventArgs());
			}
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x00194E71 File Offset: 0x00193071
		public void Skip()
		{
			if (this.isSkippable)
			{
				this.SetRunningTime(this.Duration);
				this.Stop();
			}
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x00194E90 File Offset: 0x00193090
		public void Stop()
		{
			this.runningTime = 0f;
			TrackGroup[] trackGroups = this.GetTrackGroups();
			for (int i = 0; i < trackGroups.Length; i++)
			{
				trackGroups[i].Stop();
			}
			if (this.state != Cutscene.CutsceneState.Inactive)
			{
				this.revert();
			}
			if (this.state == Cutscene.CutsceneState.Playing)
			{
				base.StopCoroutine("updateCoroutine");
				if (this.state == Cutscene.CutsceneState.Playing && this.isLooping)
				{
					this.state = Cutscene.CutsceneState.Inactive;
					this.Play();
				}
				else
				{
					this.state = Cutscene.CutsceneState.Inactive;
				}
			}
			else
			{
				this.state = Cutscene.CutsceneState.Inactive;
			}
			if (this.state == Cutscene.CutsceneState.Inactive && this.CutsceneFinished != null)
			{
				this.CutsceneFinished(this, new CutsceneEventArgs());
			}
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x00194F38 File Offset: 0x00193138
		public void UpdateCutscene(float deltaTime)
		{
			this.RunningTime += deltaTime * this.playbackSpeed;
			TrackGroup[] trackGroups = this.GetTrackGroups();
			for (int i = 0; i < trackGroups.Length; i++)
			{
				trackGroups[i].UpdateTrackGroup(this.RunningTime, deltaTime * this.playbackSpeed);
			}
			if (this.state != Cutscene.CutsceneState.Scrubbing)
			{
				if (this.HoldAtEnd && this.runningTime >= this.duration)
				{
					this.Pause();
					if (this.CutsceneHeldAtEnd != null)
					{
						this.CutsceneHeldAtEnd(this, new CutsceneEventArgs());
						return;
					}
				}
				else if (this.runningTime >= this.duration || this.runningTime < 0f)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x140000F0 RID: 240
		// (add) Token: 0x06003C1F RID: 15391 RVA: 0x00194FE8 File Offset: 0x001931E8
		// (remove) Token: 0x06003C20 RID: 15392 RVA: 0x00195020 File Offset: 0x00193220
		public event CutsceneHandler CutsceneHeldAtEnd;

		// Token: 0x06003C21 RID: 15393 RVA: 0x00195055 File Offset: 0x00193255
		public void PreviewPlay()
		{
			if (this.state == Cutscene.CutsceneState.Inactive)
			{
				this.EnterPreviewMode();
			}
			else if (this.state == Cutscene.CutsceneState.Paused)
			{
				this.resume();
			}
			if (Application.isPlaying)
			{
				this.state = Cutscene.CutsceneState.Playing;
				return;
			}
			this.state = Cutscene.CutsceneState.PreviewPlaying;
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x0019508C File Offset: 0x0019328C
		public void ScrubToTime(float newTime)
		{
			float num = Mathf.Clamp(newTime, 0f, this.Duration) - this.RunningTime;
			this.state = Cutscene.CutsceneState.Scrubbing;
			if (num == 0f)
			{
				this.Pause();
				return;
			}
			if (num > 0.033333335f)
			{
				float num2 = this.RunningTime;
				List<float> milestones = this.getMilestones(this.RunningTime + num);
				for (int i = 0; i < milestones.Count; i++)
				{
					float deltaTime = milestones[i] - num2;
					this.UpdateCutscene(deltaTime);
					num2 = milestones[i];
				}
				return;
			}
			this.UpdateCutscene(num);
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x0019511C File Offset: 0x0019331C
		public void SetRunningTime(float time)
		{
			List<float> milestones = this.getMilestones(time);
			bool seeking = Cutscene.Seeking;
			Cutscene.Seeking = true;
			try
			{
				for (int i = 0; i < milestones.Count; i++)
				{
					for (int j = 0; j < this.TrackGroups.Length; j++)
					{
						this.TrackGroups[j].SetRunningTime(milestones[i]);
					}
				}
			}
			finally
			{
				Cutscene.Seeking = seeking;
			}
			this.RunningTime = time;
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x00195198 File Offset: 0x00193398
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x0019519F File Offset: 0x0019339F
		public static bool Seeking { get; private set; }

		// Token: 0x06003C26 RID: 15398 RVA: 0x001951A7 File Offset: 0x001933A7
		public void EnterPreviewMode()
		{
			this.EnterPreviewMode(this.runningTime);
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x001951B5 File Offset: 0x001933B5
		public void EnterPreviewMode(float time)
		{
			if (this.state == Cutscene.CutsceneState.Inactive)
			{
				this.initialize();
				this.bake();
				this.SetRunningTime(time);
				this.state = Cutscene.CutsceneState.Paused;
			}
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x001951D9 File Offset: 0x001933D9
		public void ExitPreviewMode()
		{
			this.Stop();
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x001951E1 File Offset: 0x001933E1
		protected void OnDestroy()
		{
			if (!Application.isPlaying)
			{
				this.Stop();
			}
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x001951F0 File Offset: 0x001933F0
		public void Refresh()
		{
			if (this.state != Cutscene.CutsceneState.Inactive)
			{
				float num = this.runningTime;
				this.Stop();
				this.EnterPreviewMode();
				this.SetRunningTime(num);
			}
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x00195220 File Offset: 0x00193420
		private void bake()
		{
			if (Application.isEditor)
			{
				for (int i = 0; i < this.TrackGroups.Length; i++)
				{
					if (this.TrackGroups[i] is IBakeable)
					{
						(this.TrackGroups[i] as IBakeable).Bake();
					}
				}
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06003C2C RID: 15404 RVA: 0x00195268 File Offset: 0x00193468
		// (set) Token: 0x06003C2D RID: 15405 RVA: 0x00195270 File Offset: 0x00193470
		public float Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
				if (this.duration <= 0f)
				{
					this.duration = 0.1f;
				}
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x00195291 File Offset: 0x00193491
		public Cutscene.CutsceneState State
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06003C2F RID: 15407 RVA: 0x00195299 File Offset: 0x00193499
		// (set) Token: 0x06003C30 RID: 15408 RVA: 0x001952A1 File Offset: 0x001934A1
		public float RunningTime
		{
			get
			{
				return this.runningTime;
			}
			set
			{
				this.runningTime = Mathf.Clamp(value, 0f, this.duration);
			}
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x001952BA File Offset: 0x001934BA
		public TrackGroup[] GetTrackGroups()
		{
			if (this.hasBeenOptimized)
			{
				return this.trackGroupCache;
			}
			return this.TrackGroups;
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06003C32 RID: 15410 RVA: 0x001952D1 File Offset: 0x001934D1
		public TrackGroup[] TrackGroups
		{
			get
			{
				return base.GetComponentsInChildren<TrackGroup>();
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06003C33 RID: 15411 RVA: 0x001952D9 File Offset: 0x001934D9
		public DirectorGroup DirectorGroup
		{
			get
			{
				return base.GetComponentInChildren<DirectorGroup>();
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06003C34 RID: 15412 RVA: 0x001952E1 File Offset: 0x001934E1
		// (set) Token: 0x06003C35 RID: 15413 RVA: 0x001952E9 File Offset: 0x001934E9
		public bool CanOptimize
		{
			get
			{
				return this.canOptimize;
			}
			set
			{
				this.canOptimize = value;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x001952F2 File Offset: 0x001934F2
		// (set) Token: 0x06003C37 RID: 15415 RVA: 0x001952FA File Offset: 0x001934FA
		public bool IsSkippable
		{
			get
			{
				return this.isSkippable;
			}
			set
			{
				this.isSkippable = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06003C38 RID: 15416 RVA: 0x00195303 File Offset: 0x00193503
		// (set) Token: 0x06003C39 RID: 15417 RVA: 0x0019530B File Offset: 0x0019350B
		public bool IsLooping
		{
			get
			{
				return this.isLooping;
			}
			set
			{
				this.isLooping = value;
			}
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x00195314 File Offset: 0x00193514
		private void initialize()
		{
			this.saveRevertData();
			for (int i = 0; i < this.TrackGroups.Length; i++)
			{
				this.TrackGroups[i].Initialize();
			}
			this.hasBeenInitialized = true;
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x00195350 File Offset: 0x00193550
		private void saveRevertData()
		{
			this.revertCache.Clear();
			MonoBehaviour[] componentsInChildren = base.GetComponentsInChildren<MonoBehaviour>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				IRevertable revertable = componentsInChildren[i] as IRevertable;
				if (revertable != null)
				{
					RevertInfo[] array = revertable.CacheState();
					if (array == null || array.Length < 1)
					{
						Debug.Log(string.Format("Cinema Director tried to cache the state of {0}, but failed.", componentsInChildren[i].name));
					}
					else
					{
						this.revertCache.AddRange(array);
					}
				}
			}
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x001953C0 File Offset: 0x001935C0
		private void revert()
		{
			for (int i = 0; i < this.revertCache.Count; i++)
			{
				RevertInfo revertInfo = this.revertCache[i];
				if (revertInfo != null && ((revertInfo.EditorRevert == RevertMode.Revert && !Application.isPlaying) || (revertInfo.RuntimeRevert == RevertMode.Revert && Application.isPlaying)))
				{
					revertInfo.Revert();
				}
			}
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x00195418 File Offset: 0x00193618
		private List<float> getMilestones(float time)
		{
			List<float> list = new List<float>();
			list.Add(time);
			for (int i = 0; i < this.TrackGroups.Length; i++)
			{
				List<float> milestones = this.TrackGroups[i].GetMilestones(this.RunningTime, time);
				for (int j = 0; j < milestones.Count; j++)
				{
					if (!list.Contains(milestones[j]))
					{
						list.Add(milestones[j]);
					}
				}
			}
			list.Sort();
			if (time < this.RunningTime)
			{
				list.Reverse();
			}
			return list;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x0019549D File Offset: 0x0019369D
		private IEnumerator PreparePlay()
		{
			if (!this.hasBeenOptimized)
			{
				this.Optimize();
			}
			if (!this.hasBeenInitialized)
			{
				this.initialize();
			}
			yield return null;
			yield break;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x001954AC File Offset: 0x001936AC
		private IEnumerator updateCoroutine()
		{
			while (this.state == Cutscene.CutsceneState.Playing)
			{
				this.UpdateCutscene(Time.deltaTime);
				yield return null;
			}
			yield break;
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x001954BC File Offset: 0x001936BC
		private void resume()
		{
			for (int i = 0; i < this.TrackGroups.Length; i++)
			{
				this.TrackGroups[i].Resume();
			}
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x001954EC File Offset: 0x001936EC
		public void recache()
		{
			if (this.state != Cutscene.CutsceneState.Inactive)
			{
				float newTime = this.RunningTime;
				this.ExitPreviewMode();
				this.EnterPreviewMode();
				this.ScrubToTime(newTime);
			}
		}

		// Token: 0x04003A6E RID: 14958
		[SerializeField]
		private float duration = 30f;

		// Token: 0x04003A6F RID: 14959
		[SerializeField]
		private float playbackSpeed = 1f;

		// Token: 0x04003A70 RID: 14960
		[SerializeField]
		private bool isSkippable = true;

		// Token: 0x04003A71 RID: 14961
		[SerializeField]
		private bool isLooping;

		// Token: 0x04003A72 RID: 14962
		[SerializeField]
		private bool canOptimize = true;

		// Token: 0x04003A73 RID: 14963
		[NonSerialized]
		private float runningTime;

		// Token: 0x04003A74 RID: 14964
		[NonSerialized]
		private Cutscene.CutsceneState state;

		// Token: 0x04003A75 RID: 14965
		private bool hasBeenOptimized;

		// Token: 0x04003A76 RID: 14966
		private bool hasBeenInitialized;

		// Token: 0x04003A77 RID: 14967
		private TrackGroup[] trackGroupCache;

		// Token: 0x04003A78 RID: 14968
		private List<RevertInfo> revertCache = new List<RevertInfo>();

		// Token: 0x04003A7C RID: 14972
		[NonSerialized]
		public bool HoldAtEnd;

		// Token: 0x02000E5A RID: 3674
		public enum CutsceneState
		{
			// Token: 0x04005494 RID: 21652
			Inactive,
			// Token: 0x04005495 RID: 21653
			Playing,
			// Token: 0x04005496 RID: 21654
			PreviewPlaying,
			// Token: 0x04005497 RID: 21655
			Scrubbing,
			// Token: 0x04005498 RID: 21656
			Paused
		}
	}
}

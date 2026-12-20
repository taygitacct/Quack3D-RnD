using System;
using System.Collections.Generic;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D0 RID: 2256
	[TrackGroup("Track Group", new TimelineTrackGenre[]
	{
		TimelineTrackGenre.GlobalTrack
	})]
	public abstract class TrackGroup : MonoBehaviour, IOptimizable
	{
		// Token: 0x06003D24 RID: 15652 RVA: 0x00198BDC File Offset: 0x00196DDC
		public virtual void Optimize()
		{
			if (this.canOptimize)
			{
				this.trackCache = this.GetTracks();
				this.hasBeenOptimized = true;
			}
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].Optimize();
			}
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x00198C24 File Offset: 0x00196E24
		public virtual void Initialize()
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].Initialize();
			}
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x00198C50 File Offset: 0x00196E50
		public virtual void UpdateTrackGroup(float time, float deltaTime)
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].UpdateTrack(time, deltaTime);
			}
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x00198C7C File Offset: 0x00196E7C
		public virtual void Pause()
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].Pause();
			}
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x00198CA8 File Offset: 0x00196EA8
		public virtual void Stop()
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].Stop();
			}
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x00198CD4 File Offset: 0x00196ED4
		public virtual void Resume()
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].Resume();
			}
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x00198D00 File Offset: 0x00196F00
		public virtual void SetRunningTime(float time)
		{
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				tracks[i].SetTime(time);
			}
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x00198D2C File Offset: 0x00196F2C
		public virtual List<float> GetMilestones(float from, float to)
		{
			List<float> list = new List<float>();
			TimelineTrack[] tracks = this.GetTracks();
			for (int i = 0; i < tracks.Length; i++)
			{
				List<float> milestones = tracks[i].GetMilestones(from, to);
				for (int j = 0; j < milestones.Count; j++)
				{
					if (!list.Contains(milestones[j]))
					{
						list.Add(milestones[j]);
					}
				}
			}
			list.Sort();
			return list;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06003D2C RID: 15660 RVA: 0x00198D9C File Offset: 0x00196F9C
		public Cutscene Cutscene
		{
			get
			{
				Cutscene cutscene = null;
				if (base.transform.parent != null)
				{
					cutscene = base.transform.parent.GetComponentInParent<Cutscene>();
					if (cutscene == null)
					{
						Debug.LogError("No Cutscene found on parent!", this);
					}
				}
				else
				{
					Debug.LogError("TrackGroup has no parent!", this);
				}
				return cutscene;
			}
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x00198DF4 File Offset: 0x00196FF4
		public virtual TimelineTrack[] GetTracks()
		{
			if (this.hasBeenOptimized)
			{
				return this.trackCache;
			}
			List<TimelineTrack> list = new List<TimelineTrack>();
			List<Type> list2 = this.GetAllowedTrackTypes();
			for (int i = 0; i < list2.Count; i++)
			{
				Component[] componentsInChildren = base.GetComponentsInChildren(list2[i]);
				for (int j = 0; j < componentsInChildren.Length; j++)
				{
					list.Add((TimelineTrack)componentsInChildren[j]);
				}
			}
			list.Sort((TimelineTrack track1, TimelineTrack track2) => track1.Ordinal - track2.Ordinal);
			return list.ToArray();
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x00198E88 File Offset: 0x00197088
		public List<Type> GetAllowedTrackTypes()
		{
			if (this.allowedTrackTypes == null)
			{
				this.allowedTrackTypes = DirectorRuntimeHelper.GetAllowedTrackTypes(this);
			}
			return this.allowedTrackTypes;
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06003D2F RID: 15663 RVA: 0x00198EA4 File Offset: 0x001970A4
		// (set) Token: 0x06003D30 RID: 15664 RVA: 0x00198EAC File Offset: 0x001970AC
		public int Ordinal
		{
			get
			{
				return this.ordinal;
			}
			set
			{
				this.ordinal = value;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06003D31 RID: 15665 RVA: 0x00198EB5 File Offset: 0x001970B5
		// (set) Token: 0x06003D32 RID: 15666 RVA: 0x00198EBD File Offset: 0x001970BD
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

		// Token: 0x04003ADF RID: 15071
		[SerializeField]
		private int ordinal = -1;

		// Token: 0x04003AE0 RID: 15072
		[SerializeField]
		private bool canOptimize = true;

		// Token: 0x04003AE1 RID: 15073
		protected TimelineTrack[] trackCache;

		// Token: 0x04003AE2 RID: 15074
		protected List<Type> allowedTrackTypes;

		// Token: 0x04003AE3 RID: 15075
		private bool hasBeenOptimized;
	}
}

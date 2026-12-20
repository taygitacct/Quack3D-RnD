using System;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000814 RID: 2068
	public class DialogueLookAt : MonoBehaviour
	{
		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060038FA RID: 14586 RVA: 0x00186DF8 File Offset: 0x00184FF8
		public Quaternion UnturnedRotation
		{
			get
			{
				if (!this.bodyWrote || !(base.transform.rotation == this.bodyWritten))
				{
					return base.transform.rotation;
				}
				return this.bodyBase;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060038FB RID: 14587 RVA: 0x00186E2C File Offset: 0x0018502C
		private bool HasTarget
		{
			get
			{
				return !this.Track || this.TargetRoot != null;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060038FC RID: 14588 RVA: 0x00186E44 File Offset: 0x00185044
		private Vector3 TargetPoint
		{
			get
			{
				if (!this.Track || this.TargetRoot == null)
				{
					return this.FixedPoint;
				}
				if (!this.WorldAxes)
				{
					return this.TargetRoot.TransformPoint(this.TargetLocal);
				}
				return this.TargetRoot.position + this.TargetLocal;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060038FD RID: 14589 RVA: 0x00186EA0 File Offset: 0x001850A0
		private float Progress
		{
			get
			{
				float num = (this.Blend > 0f) ? Mathf.Clamp01(this.Elapsed / this.Blend) : 1f;
				return num * num * (3f - 2f * num);
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060038FE RID: 14590 RVA: 0x00186EE8 File Offset: 0x001850E8
		public Vector3 LookPoint
		{
			get
			{
				if (this.Driven)
				{
					return this.DrivenPoint;
				}
				if (!this.Releasing && this.FromWeight > 0f)
				{
					return Vector3.Lerp(this.FromPoint, this.TargetPoint, this.Progress);
				}
				if (!this.Releasing)
				{
					return this.TargetPoint;
				}
				return this.FromPoint;
			}
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x00186F48 File Offset: 0x00185148
		private void TakeOver()
		{
			float weight = this.Weight;
			float bodyWeight = this.BodyWeight;
			this.FromPoint = ((weight > 0f || bodyWeight > 0f) ? this.LookPoint : Vector3.zero);
			this.FromWeight = weight;
			this.FromBodyWeight = bodyWeight;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x00186F94 File Offset: 0x00185194
		public void Look(Transform root, Vector3 local, bool track, bool body, float blend, bool worldAxes = false)
		{
			this.TakeOver();
			this.SetTarget(root, local, track, worldAxes);
			this.Body = body;
			this.Blend = blend;
			this.Elapsed = 0f;
			this.Releasing = false;
			this.Active = (root != null);
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x00186FE4 File Offset: 0x001851E4
		public void SetTarget(Transform root, Vector3 local, bool track, bool worldAxes = false)
		{
			this.TargetRoot = root;
			this.TargetLocal = local;
			this.Track = track;
			this.WorldAxes = worldAxes;
			if (root != null)
			{
				this.FixedPoint = (worldAxes ? (root.position + local) : root.TransformPoint(local));
			}
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x00187036 File Offset: 0x00185236
		public void Release(float blend)
		{
			if (!this.Active || this.Releasing)
			{
				return;
			}
			this.TakeOver();
			this.Releasing = true;
			this.Blend = blend;
			this.Elapsed = 0f;
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x00187068 File Offset: 0x00185268
		public void Stop()
		{
			if (this.headWrote && this.head != null && this.head.localRotation == this.headWritten)
			{
				this.head.localRotation = this.headBase;
			}
			if (this.bodyWrote && base.transform.rotation == this.bodyWritten && base.transform.position == this.bodyWrittenAt)
			{
				base.transform.SetPositionAndRotation(this.bodyBaseAt, this.bodyBase);
			}
			this.headWrote = (this.bodyWrote = false);
			this.Active = false;
			this.Releasing = false;
			this.TargetRoot = null;
			this.FromWeight = 0f;
			this.FromBodyWeight = 0f;
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06003904 RID: 14596 RVA: 0x00187140 File Offset: 0x00185340
		public float BodyWeight
		{
			get
			{
				if (this.Driven)
				{
					if (!this.Active)
					{
						return 0f;
					}
					return this.DrivenBodyWeight;
				}
				else
				{
					if (!this.Active)
					{
						return 0f;
					}
					float b = (!this.Releasing && this.Body && this.HasTarget) ? 1f : 0f;
					return Mathf.Lerp(this.FromBodyWeight, b, this.Progress);
				}
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06003905 RID: 14597 RVA: 0x001871B0 File Offset: 0x001853B0
		public float Weight
		{
			get
			{
				if (this.Driven)
				{
					if (!this.Active)
					{
						return 0f;
					}
					return this.DrivenWeight;
				}
				else
				{
					if (!this.Active || (!this.Releasing && !this.HasTarget))
					{
						return 0f;
					}
					float progress = this.Progress;
					if (!this.Releasing)
					{
						return Mathf.Lerp(this.FromWeight, 1f, progress);
					}
					return this.FromWeight * (1f - progress);
				}
			}
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x00187227 File Offset: 0x00185427
		private void Update()
		{
			if (!this.Driven && this.Active)
			{
				this.Elapsed += Time.deltaTime;
				if (this.Releasing && this.Elapsed >= this.Blend)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x00187268 File Offset: 0x00185468
		private void LateUpdate()
		{
			if (!this.Active && !this.headWrote && !this.bodyWrote)
			{
				return;
			}
			Transform transform = DialogueSpots.Character(base.transform);
			float weight = this.Weight;
			float bodyWeight = this.BodyWeight;
			Vector3 lookPoint = this.LookPoint;
			bool flag = false;
			if (this.Active && bodyWeight > 0f)
			{
				Quaternion rotation = base.transform.rotation;
				Vector3 position = base.transform.position;
				if (this.bodyWrote && rotation == this.bodyWritten && position == this.bodyWrittenAt)
				{
					rotation = this.bodyBase;
					position = this.bodyBaseAt;
				}
				this.bodyBase = rotation;
				this.bodyBaseAt = position;
				base.transform.SetPositionAndRotation(position, rotation);
				if (this.TargetRoot == base.transform)
				{
					lookPoint = this.LookPoint;
					flag = true;
				}
				Quaternion rotation2 = rotation;
				Vector3 position2 = position;
				if (transform != null)
				{
					Vector3 position3 = transform.position;
					Vector3 to = (flag ? lookPoint : this.LookPoint) - position3;
					to.y = 0f;
					Vector3 from = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
					if (to.sqrMagnitude > 0.0001f && from.sqrMagnitude > 0.0001f)
					{
						Quaternion quaternion = Quaternion.AngleAxis(Vector3.SignedAngle(from, to, Vector3.up) * bodyWeight, Vector3.up);
						rotation2 = quaternion * rotation;
						position2 = position3 + quaternion * (position - position3);
					}
				}
				base.transform.SetPositionAndRotation(position2, rotation2);
				this.bodyWritten = rotation2;
				this.bodyWrittenAt = position2;
				this.bodyWrote = true;
			}
			else if (this.bodyWrote)
			{
				if (base.transform.rotation == this.bodyWritten && base.transform.position == this.bodyWrittenAt)
				{
					base.transform.SetPositionAndRotation(this.bodyBaseAt, this.bodyBase);
				}
				this.bodyWrote = false;
			}
			if (this.head == null || this.headOwner != transform)
			{
				this.head = DialogueSpots.Head(transform);
				this.headOwner = transform;
				this.headWrote = false;
			}
			if (this.head == null)
			{
				return;
			}
			Quaternion localRotation = this.head.localRotation;
			if (this.headWrote && localRotation == this.headWritten)
			{
				localRotation = this.headBase;
			}
			this.headBase = localRotation;
			this.head.localRotation = localRotation;
			if (weight > 0f && transform != null)
			{
				Vector3 vector = Quaternion.Inverse(transform.rotation) * ((flag ? lookPoint : this.LookPoint) - this.head.position);
				float y = Mathf.Clamp(Mathf.Atan2(vector.x, vector.z) * 57.29578f, -75f, 75f);
				float x = Mathf.Clamp(-Mathf.Atan2(vector.y, new Vector2(vector.x, vector.z).magnitude) * 57.29578f, -40f, 40f);
				Quaternion lhs = transform.rotation * Quaternion.Euler(x, y, 0f) * Quaternion.Inverse(transform.rotation);
				this.head.rotation = Quaternion.Slerp(this.head.rotation, lhs * this.head.rotation, weight);
			}
			this.headWritten = this.head.localRotation;
			this.headWrote = this.Active;
			if (!this.Active)
			{
				this.headWrote = false;
			}
		}

		// Token: 0x040037B8 RID: 14264
		private const float MaxYaw = 75f;

		// Token: 0x040037B9 RID: 14265
		private const float MaxPitch = 40f;

		// Token: 0x040037BA RID: 14266
		public Transform TargetRoot;

		// Token: 0x040037BB RID: 14267
		public Vector3 TargetLocal;

		// Token: 0x040037BC RID: 14268
		public Vector3 FixedPoint;

		// Token: 0x040037BD RID: 14269
		public bool Track;

		// Token: 0x040037BE RID: 14270
		public bool Body;

		// Token: 0x040037BF RID: 14271
		public float Blend;

		// Token: 0x040037C0 RID: 14272
		public float Elapsed;

		// Token: 0x040037C1 RID: 14273
		public bool Releasing;

		// Token: 0x040037C2 RID: 14274
		public bool Active;

		// Token: 0x040037C3 RID: 14275
		public bool Driven;

		// Token: 0x040037C4 RID: 14276
		public Vector3 DrivenPoint;

		// Token: 0x040037C5 RID: 14277
		public float DrivenWeight;

		// Token: 0x040037C6 RID: 14278
		public float DrivenBodyWeight;

		// Token: 0x040037C7 RID: 14279
		public Vector3 FromPoint;

		// Token: 0x040037C8 RID: 14280
		public float FromWeight;

		// Token: 0x040037C9 RID: 14281
		public float FromBodyWeight;

		// Token: 0x040037CA RID: 14282
		private Transform head;

		// Token: 0x040037CB RID: 14283
		private Transform headOwner;

		// Token: 0x040037CC RID: 14284
		private Quaternion headWritten;

		// Token: 0x040037CD RID: 14285
		private Quaternion headBase;

		// Token: 0x040037CE RID: 14286
		private bool headWrote;

		// Token: 0x040037CF RID: 14287
		private Quaternion bodyWritten;

		// Token: 0x040037D0 RID: 14288
		private Quaternion bodyBase;

		// Token: 0x040037D1 RID: 14289
		private Vector3 bodyWrittenAt;

		// Token: 0x040037D2 RID: 14290
		private Vector3 bodyBaseAt;

		// Token: 0x040037D3 RID: 14291
		private bool bodyWrote;

		// Token: 0x040037D4 RID: 14292
		public bool WorldAxes;
	}
}

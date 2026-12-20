using System;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000815 RID: 2069
	public class DialogueFocus : MonoBehaviour
	{
		// Token: 0x06003909 RID: 14601 RVA: 0x00187644 File Offset: 0x00185844
		public void Focus(Camera camera, Transform target, DialogueFocusData data)
		{
			this.Camera = camera;
			this.Target = target;
			this.Aperture = data.Aperture;
			this.FocalSize = data.FocalSize;
			this.Blend = data.Blend;
			this.Elapsed = 0f;
			this.Releasing = false;
			this.Active = (target != null && camera != null);
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x001876AE File Offset: 0x001858AE
		public void Release(float blend)
		{
			if (!this.Active)
			{
				return;
			}
			this.Releasing = true;
			this.Blend = blend;
			this.Elapsed = 0f;
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x001876D2 File Offset: 0x001858D2
		public void Stop()
		{
			this.Active = false;
			this.Target = null;
			if (this.dof != null)
			{
				UnityEngine.Object.Destroy(this.dof);
				this.dof = null;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600390C RID: 14604 RVA: 0x00187704 File Offset: 0x00185904
		private float Weight
		{
			get
			{
				float num = (this.Blend > 0f) ? Mathf.Clamp01(this.Elapsed / this.Blend) : 1f;
				if (!this.Releasing)
				{
					return num;
				}
				return 1f - num;
			}
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x00187749 File Offset: 0x00185949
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

		// Token: 0x0600390E RID: 14606 RVA: 0x0018778C File Offset: 0x0018598C
		private void LateUpdate()
		{
			if (!this.Active || this.Camera == null || this.Target == null)
			{
				if (this.dof != null && !this.Active)
				{
					this.Stop();
				}
				return;
			}
			if (this.dof == null || this.dof.gameObject != this.Camera.gameObject)
			{
				if (this.dof != null)
				{
					UnityEngine.Object.Destroy(this.dof);
				}
				this.dof = this.Camera.gameObject.AddComponent<DepthOfField>();
				this.dof.highResolution = true;
				this.dof.dofHdrShader = Shader.Find("Hidden/Dof/DepthOfFieldHdr");
			}
			float weight = this.Weight;
			this.dof.focalTransform = this.Target;
			this.dof.focalSize = this.FocalSize;
			this.dof.aperture = Mathf.Clamp01(this.Aperture) * weight;
			this.dof.enabled = (weight > 0.001f);
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x001878A9 File Offset: 0x00185AA9
		private void OnDestroy()
		{
			if (this.dof != null)
			{
				UnityEngine.Object.Destroy(this.dof);
			}
		}

		// Token: 0x040037D5 RID: 14293
		public Camera Camera;

		// Token: 0x040037D6 RID: 14294
		public Transform Target;

		// Token: 0x040037D7 RID: 14295
		public float Aperture;

		// Token: 0x040037D8 RID: 14296
		public float FocalSize;

		// Token: 0x040037D9 RID: 14297
		public float Blend;

		// Token: 0x040037DA RID: 14298
		public float Elapsed;

		// Token: 0x040037DB RID: 14299
		public bool Releasing;

		// Token: 0x040037DC RID: 14300
		public bool Active;

		// Token: 0x040037DD RID: 14301
		public bool Driven;

		// Token: 0x040037DE RID: 14302
		private DepthOfField dof;
	}
}

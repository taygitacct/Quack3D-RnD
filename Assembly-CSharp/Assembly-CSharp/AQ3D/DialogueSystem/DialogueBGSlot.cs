using System;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000817 RID: 2071
	public class DialogueBGSlot : MonoBehaviour
	{
		// Token: 0x06003921 RID: 14625 RVA: 0x00187F9C File Offset: 0x0018619C
		public void SetSphereActive(bool show)
		{
			if (this.BackgroundSphere != null)
			{
				this.BackgroundSphere.gameObject.SetActive(show);
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x00187FBD File Offset: 0x001861BD
		public Texture2D CurrentBackground
		{
			get
			{
				return this.currentBackground;
			}
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x00187FC5 File Offset: 0x001861C5
		public void SetBackground(Texture2D bgtouse = null)
		{
			if (bgtouse != null && this.BackgroundSphere != null)
			{
				this.BackgroundSphere.material.mainTexture = bgtouse;
				this.currentBackground = bgtouse;
			}
		}

		// Token: 0x040037F7 RID: 14327
		public MeshRenderer BackgroundSphere;

		// Token: 0x040037F8 RID: 14328
		private Texture2D currentBackground;
	}
}

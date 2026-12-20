using System;
using UnityEngine;

namespace JabberwockyStudio
{
	// Token: 0x020007A9 RID: 1961
	[RequireComponent(typeof(Animator))]
	public class RandomStartTime : MonoBehaviour
	{
		// Token: 0x0600380F RID: 14351 RVA: 0x00184C40 File Offset: 0x00182E40
		private void Start()
		{
			Animator component = base.GetComponent<Animator>();
			component.Play(component.GetCurrentAnimatorStateInfo(this._layerIndex).fullPathHash, -1, UnityEngine.Random.Range(0f, 1f));
		}

		// Token: 0x0400364B RID: 13899
		[Tooltip("Index of the layer of the default state")]
		public int _layerIndex;
	}
}

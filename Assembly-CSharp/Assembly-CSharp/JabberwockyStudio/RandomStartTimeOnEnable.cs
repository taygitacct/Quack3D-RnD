using System;
using UnityEngine;

namespace JabberwockyStudio
{
	// Token: 0x020007AA RID: 1962
	[RequireComponent(typeof(Animator))]
	public class RandomStartTimeOnEnable : MonoBehaviour
	{
		// Token: 0x06003811 RID: 14353 RVA: 0x00184C84 File Offset: 0x00182E84
		private void OnEnable()
		{
			Animator component = base.GetComponent<Animator>();
			component.Play(component.GetCurrentAnimatorStateInfo(this._layerIndex).fullPathHash, -1, UnityEngine.Random.Range(0f, 1f));
		}

		// Token: 0x0400364C RID: 13900
		[Tooltip("Index of the layer of the default state")]
		public int _layerIndex;
	}
}

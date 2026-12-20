using System;
using System.Collections;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008AD RID: 2221
	public class CutsceneTrigger : MonoBehaviour
	{
		// Token: 0x06003C52 RID: 15442 RVA: 0x001959E2 File Offset: 0x00193BE2
		private void Awake()
		{
			if (this.Cutscene != null)
			{
				this.Cutscene.Optimize();
			}
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x001959FD File Offset: 0x00193BFD
		private void Start()
		{
			if (this.StartMethod == StartMethod.OnStart && this.Cutscene != null)
			{
				this.hasTriggered = true;
				base.StartCoroutine(this.PlayCutscene());
			}
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x00195A29 File Offset: 0x00193C29
		private IEnumerator PlayCutscene()
		{
			yield return new WaitForSeconds(this.Delay);
			this.Cutscene.Play();
			yield break;
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x00195A38 File Offset: 0x00193C38
		private void Update()
		{
			if (this.SkipButtonName != null && this.SkipButtonName != string.Empty && Input.GetButtonDown(this.SkipButtonName) && this.Cutscene != null && this.Cutscene.State == Cutscene.CutsceneState.Playing)
			{
				this.Cutscene.Skip();
			}
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x00195A93 File Offset: 0x00193C93
		private void OnTriggerEnter(Collider other)
		{
			if (this.StartMethod == StartMethod.OnTrigger && !this.hasTriggered && other.gameObject == this.TriggerObject)
			{
				this.hasTriggered = true;
				this.Cutscene.Play();
			}
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x00195ACB File Offset: 0x00193CCB
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (this.StartMethod == StartMethod.OnTrigger && !this.hasTriggered && other.gameObject == this.TriggerObject)
			{
				this.hasTriggered = true;
				this.Cutscene.Play();
			}
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x00195B04 File Offset: 0x00193D04
		private void OnTriggerStay(Collider other)
		{
			if (this.StartMethod == StartMethod.OnTriggerStayAndButtonDown && !this.hasTriggered && other.gameObject == this.TriggerObject && Input.GetButtonDown(this.TriggerButtonName))
			{
				this.hasTriggered = true;
				this.Cutscene.Play();
			}
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x00195B54 File Offset: 0x00193D54
		private void OnTriggerStay2D(Collider2D other)
		{
			if (this.StartMethod == StartMethod.OnTriggerStayAndButtonDown && !this.hasTriggered && other.gameObject == this.TriggerObject && Input.GetButtonDown(this.TriggerButtonName))
			{
				this.hasTriggered = true;
				this.Cutscene.Play();
			}
		}

		// Token: 0x04003AA4 RID: 15012
		public StartMethod StartMethod;

		// Token: 0x04003AA5 RID: 15013
		public Cutscene Cutscene;

		// Token: 0x04003AA6 RID: 15014
		public GameObject TriggerObject;

		// Token: 0x04003AA7 RID: 15015
		public string SkipButtonName = "Jump";

		// Token: 0x04003AA8 RID: 15016
		public string TriggerButtonName = "Fire1";

		// Token: 0x04003AA9 RID: 15017
		public float Delay;

		// Token: 0x04003AAA RID: 15018
		private bool hasTriggered;
	}
}

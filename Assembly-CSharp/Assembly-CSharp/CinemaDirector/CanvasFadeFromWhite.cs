using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089C RID: 2204
	[CutsceneItem("Transitions", "Fade From White", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasFadeFromWhite : CinemaGlobalAction
	{
		// Token: 0x06003BDA RID: 15322 RVA: 0x00193CC4 File Offset: 0x00191EC4
		private void Awake()
		{
			if (!base.transform.Find(this.prefabName + "(Clone)"))
			{
				this.canvasGO = (UnityEngine.Object.Instantiate(Resources.Load(this.prefabName, typeof(GameObject))) as GameObject);
			}
			else
			{
				this.canvasGO = base.transform.Find(this.prefabName + "(Clone)").gameObject;
			}
			this.canvasGO.transform.SetParent(base.transform);
			this.canvas = this.canvasGO.GetComponent<RectTransform>();
			this.image = this.canvasGO.transform.GetChild(0).GetComponent<RectTransform>();
			this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
			this.image.GetComponent<Image>().color = this.startColor;
			this.canvas.gameObject.SetActive(false);
		}

		// Token: 0x06003BDB RID: 15323 RVA: 0x00193DE0 File Offset: 0x00191FE0
		public override void Trigger()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.startColor;
			}
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x00193E64 File Offset: 0x00192064
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x00193E6C File Offset: 0x0019206C
		public override void End()
		{
			if (this.canvas)
			{
				this.canvas.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x00193E8C File Offset: 0x0019208C
		public override void ReverseEnd()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.endColor;
			}
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x00193F10 File Offset: 0x00192110
		public override void Stop()
		{
			this.End();
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x00193F18 File Offset: 0x00192118
		public override void UpdateTime(float time, float deltaTime)
		{
			float transition = time / base.Duration;
			this.FadeToColor(this.startColor, this.endColor, transition);
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x00193F44 File Offset: 0x00192144
		public override void SetTime(float time, float deltaTime)
		{
			if (this.canvas)
			{
				if (time >= 0f && time <= base.Duration)
				{
					this.canvas.gameObject.SetActive(true);
					this.UpdateTime(time, deltaTime);
					return;
				}
				if (this.image.gameObject.activeSelf)
				{
					this.canvas.gameObject.SetActive(false);
				}
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x00193FAC File Offset: 0x001921AC
		private void FadeToColor(Color start, Color end, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(start, end, transition);
			}
		}

		// Token: 0x04003A4C RID: 14924
		private Color startColor = Color.white;

		// Token: 0x04003A4D RID: 14925
		private Color endColor = Color.clear;

		// Token: 0x04003A4E RID: 14926
		private GameObject canvasGO;

		// Token: 0x04003A4F RID: 14927
		private RectTransform canvas;

		// Token: 0x04003A50 RID: 14928
		private RectTransform image;

		// Token: 0x04003A51 RID: 14929
		private string prefabName = "Transition Canvas";
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089F RID: 2207
	[CutsceneItem("Transitions", "Fade To White", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasFadeToWhite : CinemaGlobalAction
	{
		// Token: 0x06003BF9 RID: 15353 RVA: 0x001945B0 File Offset: 0x001927B0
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

		// Token: 0x06003BFA RID: 15354 RVA: 0x001946CC File Offset: 0x001928CC
		public override void Trigger()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.startColor;
			}
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x00194750 File Offset: 0x00192950
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x00194758 File Offset: 0x00192958
		public override void End()
		{
			if (this.canvas)
			{
				this.canvas.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x00194778 File Offset: 0x00192978
		public override void ReverseEnd()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.endColor;
			}
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x001947FC File Offset: 0x001929FC
		public override void Stop()
		{
			this.End();
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00194804 File Offset: 0x00192A04
		public override void UpdateTime(float time, float deltaTime)
		{
			float transition = time / base.Duration;
			this.FadeToColor(this.startColor, this.endColor, transition);
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x00194830 File Offset: 0x00192A30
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

		// Token: 0x06003C01 RID: 15361 RVA: 0x00194898 File Offset: 0x00192A98
		private void FadeToColor(Color start, Color end, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(start, end, transition);
			}
		}

		// Token: 0x04003A5D RID: 14941
		private Color startColor = Color.clear;

		// Token: 0x04003A5E RID: 14942
		private Color endColor = Color.white;

		// Token: 0x04003A5F RID: 14943
		private GameObject canvasGO;

		// Token: 0x04003A60 RID: 14944
		private RectTransform canvas;

		// Token: 0x04003A61 RID: 14945
		private RectTransform image;

		// Token: 0x04003A62 RID: 14946
		private string prefabName = "Transition Canvas";
	}
}

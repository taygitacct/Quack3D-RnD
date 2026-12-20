using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089E RID: 2206
	[CutsceneItem("Transitions", "Fade To Black", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasFadeToBlack : CinemaGlobalAction
	{
		// Token: 0x06003BEF RID: 15343 RVA: 0x00194278 File Offset: 0x00192478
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

		// Token: 0x06003BF0 RID: 15344 RVA: 0x00194394 File Offset: 0x00192594
		public override void Trigger()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.startColor;
			}
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x00194418 File Offset: 0x00192618
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x00194420 File Offset: 0x00192620
		public override void End()
		{
			if (this.canvas)
			{
				this.canvas.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x00194440 File Offset: 0x00192640
		public override void ReverseEnd()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.endColor;
			}
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x001944C4 File Offset: 0x001926C4
		public override void Stop()
		{
			this.End();
		}

		// Token: 0x06003BF5 RID: 15349 RVA: 0x001944CC File Offset: 0x001926CC
		public override void UpdateTime(float time, float deltaTime)
		{
			float transition = time / base.Duration;
			this.FadeToColor(this.startColor, this.endColor, transition);
		}

		// Token: 0x06003BF6 RID: 15350 RVA: 0x001944F8 File Offset: 0x001926F8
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

		// Token: 0x06003BF7 RID: 15351 RVA: 0x00194560 File Offset: 0x00192760
		private void FadeToColor(Color start, Color end, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(start, end, transition);
			}
		}

		// Token: 0x04003A57 RID: 14935
		private Color startColor = Color.clear;

		// Token: 0x04003A58 RID: 14936
		private Color endColor = Color.black;

		// Token: 0x04003A59 RID: 14937
		private GameObject canvasGO;

		// Token: 0x04003A5A RID: 14938
		private RectTransform canvas;

		// Token: 0x04003A5B RID: 14939
		private RectTransform image;

		// Token: 0x04003A5C RID: 14940
		private string prefabName = "Transition Canvas";
	}
}

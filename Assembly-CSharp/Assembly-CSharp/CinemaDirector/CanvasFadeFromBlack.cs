using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089B RID: 2203
	[CutsceneItem("Transitions", "Fade From Black", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasFadeFromBlack : CinemaGlobalAction
	{
		// Token: 0x06003BD0 RID: 15312 RVA: 0x0019398C File Offset: 0x00191B8C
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

		// Token: 0x06003BD1 RID: 15313 RVA: 0x00193AA8 File Offset: 0x00191CA8
		public override void Trigger()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.startColor;
			}
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x00193B2C File Offset: 0x00191D2C
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x00193B34 File Offset: 0x00191D34
		public override void End()
		{
			if (this.canvas)
			{
				this.canvas.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003BD4 RID: 15316 RVA: 0x00193B54 File Offset: 0x00191D54
		public override void ReverseEnd()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.endColor;
			}
		}

		// Token: 0x06003BD5 RID: 15317 RVA: 0x00193BD8 File Offset: 0x00191DD8
		public override void Stop()
		{
			this.End();
		}

		// Token: 0x06003BD6 RID: 15318 RVA: 0x00193BE0 File Offset: 0x00191DE0
		public override void UpdateTime(float time, float deltaTime)
		{
			float transition = time / base.Duration;
			this.FadeToColor(this.startColor, this.endColor, transition);
		}

		// Token: 0x06003BD7 RID: 15319 RVA: 0x00193C0C File Offset: 0x00191E0C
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

		// Token: 0x06003BD8 RID: 15320 RVA: 0x00193C74 File Offset: 0x00191E74
		private void FadeToColor(Color start, Color end, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(start, end, transition);
			}
		}

		// Token: 0x04003A46 RID: 14918
		private Color startColor = Color.black;

		// Token: 0x04003A47 RID: 14919
		private Color endColor = Color.clear;

		// Token: 0x04003A48 RID: 14920
		private GameObject canvasGO;

		// Token: 0x04003A49 RID: 14921
		private RectTransform canvas;

		// Token: 0x04003A4A RID: 14922
		private RectTransform image;

		// Token: 0x04003A4B RID: 14923
		private string prefabName = "Transition Canvas";
	}
}

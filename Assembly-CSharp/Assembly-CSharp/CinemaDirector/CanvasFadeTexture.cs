using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089D RID: 2205
	[CutsceneItem("Transitions", "Fade Canvas Texture In-Out", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasFadeTexture : CinemaGlobalAction
	{
		// Token: 0x06003BE4 RID: 15332 RVA: 0x00193FFC File Offset: 0x001921FC
		public void Setup()
		{
			if (!base.transform.Find(this.prefabName + "(Clone)"))
			{
				this.canvasGO = (UnityEngine.Object.Instantiate(Resources.Load(this.prefabName, typeof(GameObject))) as GameObject);
				this.canvasGO.transform.SetParent(base.transform);
				this.image = this.canvasGO.transform.GetChild(0).GetComponent<Image>();
				this.image.preserveAspect = true;
			}
			else
			{
				this.canvasGO = base.transform.Find(this.prefabName + "(Clone)").gameObject;
			}
			this.image = this.canvasGO.transform.GetChild(0).GetComponent<Image>();
			this.image.sprite = this.sprite;
			this.image.color = Color.clear;
			this.canvasGO.SetActive(false);
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x001940FF File Offset: 0x001922FF
		private void Awake()
		{
			this.Setup();
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x00194107 File Offset: 0x00192307
		public override void Trigger()
		{
			this.Setup();
			if (this.canvasGO)
			{
				this.canvasGO.SetActive(true);
			}
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x00194128 File Offset: 0x00192328
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x00194130 File Offset: 0x00192330
		public override void UpdateTime(float time, float deltaTime)
		{
			if (this.canvasGO)
			{
				float num = time / base.Duration;
				if (num <= 0.25f)
				{
					this.FadeToColor(Color.clear, this.tint, num / 0.25f);
					return;
				}
				if (num >= 0.75f)
				{
					this.FadeToColor(this.tint, Color.clear, (num - 0.75f) / 0.25f);
				}
			}
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x0019419C File Offset: 0x0019239C
		public override void SetTime(float time, float deltaTime)
		{
			if (this.canvasGO)
			{
				this.canvasGO.SetActive(true);
				if (time >= 0f && time <= base.Duration)
				{
					this.UpdateTime(time, deltaTime);
					return;
				}
				if (this.canvasGO.activeSelf)
				{
					this.canvasGO.SetActive(false);
				}
			}
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x001941F5 File Offset: 0x001923F5
		public override void End()
		{
			if (this.canvasGO)
			{
				this.canvasGO.SetActive(false);
			}
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x00194210 File Offset: 0x00192410
		public override void ReverseEnd()
		{
			this.Trigger();
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x00194218 File Offset: 0x00192418
		public override void Stop()
		{
			if (this.canvasGO)
			{
				this.canvasGO.SetActive(false);
			}
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x00194233 File Offset: 0x00192433
		private void FadeToColor(Color from, Color to, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(from, to, transition);
			}
		}

		// Token: 0x04003A52 RID: 14930
		public Sprite sprite;

		// Token: 0x04003A53 RID: 14931
		public Color tint = Color.white;

		// Token: 0x04003A54 RID: 14932
		private GameObject canvasGO;

		// Token: 0x04003A55 RID: 14933
		private Image image;

		// Token: 0x04003A56 RID: 14934
		private string prefabName = "Transition Canvas";
	}
}

using System;
using UnityEngine;
using UnityEngine.UI;

namespace CinemaDirector
{
	// Token: 0x0200089A RID: 2202
	[CutsceneItem("Transitions", "Color Transition", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CanvasColorTransition : CinemaGlobalAction
	{
		// Token: 0x06003BC6 RID: 15302 RVA: 0x00193654 File Offset: 0x00191854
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

		// Token: 0x06003BC7 RID: 15303 RVA: 0x00193770 File Offset: 0x00191970
		public override void Trigger()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.startColor;
			}
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x001937F4 File Offset: 0x001919F4
		public override void ReverseTrigger()
		{
			this.End();
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x001937FC File Offset: 0x001919FC
		public override void End()
		{
			if (this.canvas)
			{
				this.canvas.gameObject.SetActive(false);
			}
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x0019381C File Offset: 0x00191A1C
		public override void ReverseEnd()
		{
			if (this.canvas && this.image)
			{
				this.canvas.gameObject.SetActive(true);
				this.image.sizeDelta = new Vector2(this.canvas.rect.width, this.canvas.rect.height);
				this.image.GetComponent<Image>().color = this.endColor;
			}
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x001938A0 File Offset: 0x00191AA0
		public override void Stop()
		{
			this.End();
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x001938A8 File Offset: 0x00191AA8
		public override void UpdateTime(float time, float deltaTime)
		{
			float transition = time / base.Duration;
			this.FadeToColor(this.startColor, this.endColor, transition);
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x001938D4 File Offset: 0x00191AD4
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

		// Token: 0x06003BCE RID: 15310 RVA: 0x0019393C File Offset: 0x00191B3C
		private void FadeToColor(Color start, Color end, float transition)
		{
			if (this.image)
			{
				this.image.GetComponent<Image>().color = Color.Lerp(start, end, transition);
			}
		}

		// Token: 0x04003A40 RID: 14912
		public Color startColor = Color.black;

		// Token: 0x04003A41 RID: 14913
		public Color endColor = Color.clear;

		// Token: 0x04003A42 RID: 14914
		private GameObject canvasGO;

		// Token: 0x04003A43 RID: 14915
		private RectTransform canvas;

		// Token: 0x04003A44 RID: 14916
		private RectTransform image;

		// Token: 0x04003A45 RID: 14917
		private string prefabName = "Transition Canvas";
	}
}

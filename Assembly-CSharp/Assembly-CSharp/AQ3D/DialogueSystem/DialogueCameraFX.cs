using System;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000816 RID: 2070
	public class DialogueCameraFX : MonoBehaviour
	{
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06003911 RID: 14609 RVA: 0x001878CC File Offset: 0x00185ACC
		private static Bloom MapBloomSource
		{
			get
			{
				if (!(Game.Instance != null) || !(Game.Instance.cam != null))
				{
					return null;
				}
				return Game.Instance.cam.GetComponent<Bloom>();
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06003912 RID: 14610 RVA: 0x00187900 File Offset: 0x00185B00
		public static Vector4 MapBloom
		{
			get
			{
				Bloom mapBloomSource = DialogueCameraFX.MapBloomSource;
				if (mapBloomSource == null)
				{
					return new Vector4(0f, 0.5f, 2.5f, 2f);
				}
				return new Vector4(mapBloomSource.enabled ? mapBloomSource.bloomIntensity : 0f, mapBloomSource.bloomThreshold, mapBloomSource.sepBlurSpread, (float)mapBloomSource.bloomBlurIterations);
			}
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x00187964 File Offset: 0x00185B64
		public static Vector4 BloomState(DialogueBloomData data)
		{
			if (data.MapBloom)
			{
				return DialogueCameraFX.MapBloom;
			}
			return new Vector4(Mathf.Max(0f, data.Intensity), Mathf.Max(0f, data.Threshold), Mathf.Max(0.1f, data.Spread), (float)Mathf.Clamp(data.Iterations, 1, 4));
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x001879C4 File Offset: 0x00185BC4
		public static float Blend(float from, float to, float since, float blend)
		{
			float num = (blend > 0f) ? Mathf.Clamp01(since / blend) : 1f;
			return Mathf.Lerp(from, to, num * num * (3f - 2f * num));
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x00187A04 File Offset: 0x00185C04
		public static Vector4 BlendBloom(Vector4 from, Vector4 to, float since, float blend)
		{
			if (from.x <= 0.0001f)
			{
				from = new Vector4(0f, to.y, to.z, to.w);
			}
			if (to.x <= 0.0001f)
			{
				to = new Vector4(0f, from.y, from.z, from.w);
			}
			return new Vector4(DialogueCameraFX.Blend(from.x, to.x, since, blend), DialogueCameraFX.Blend(from.y, to.y, since, blend), DialogueCameraFX.Blend(from.z, to.z, since, blend), to.w);
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x00187AAC File Offset: 0x00185CAC
		public void Begin(Camera camera, bool allowBloom)
		{
			this.Camera = camera;
			this.AllowBloom = allowBloom;
			this.Driven = false;
			this.bloomFrom = (this.bloomTo = Vector4.zero);
			this.bloomToMap = false;
			this.bloomBlend = 0f;
			this.vignetteFrom = (this.vignetteTo = 0f);
			this.vignetteBlend = 0f;
			this.still = null;
			this.stillFrom = (this.stillTo = (this.stillBlend = 0f));
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06003917 RID: 14615 RVA: 0x00187B37 File Offset: 0x00185D37
		public float StillAlphaNow
		{
			get
			{
				if (!this.Driven)
				{
					return DialogueCameraFX.Blend(this.stillFrom, this.stillTo, Time.time - this.stillStart, this.stillBlend);
				}
				return this.DrivenStillAlpha;
			}
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x00187B6C File Offset: 0x00185D6C
		public void SetStill(DialogueStillData data)
		{
			float stillAlphaNow = this.StillAlphaNow;
			bool flag = string.IsNullOrEmpty(data.Image);
			this.stillFrom = ((flag || data.Image == this.still) ? stillAlphaNow : 0f);
			if (!flag)
			{
				this.still = data.Image;
				this.stillData = data;
			}
			this.stillTo = (flag ? 0f : 1f);
			this.stillStart = Time.time;
			this.stillBlend = data.Blend;
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06003919 RID: 14617 RVA: 0x00187BF4 File Offset: 0x00185DF4
		public Vector4 BloomNow
		{
			get
			{
				if (this.Driven)
				{
					return this.DrivenBloom;
				}
				return DialogueCameraFX.BlendBloom(this.bloomFrom, this.bloomToMap ? DialogueCameraFX.MapBloom : this.bloomTo, Time.time - this.bloomStart, this.bloomBlend);
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x0600391A RID: 14618 RVA: 0x00187C42 File Offset: 0x00185E42
		public float VignetteNow
		{
			get
			{
				if (!this.Driven)
				{
					return DialogueCameraFX.Blend(this.vignetteFrom, this.vignetteTo, Time.time - this.vignetteStart, this.vignetteBlend);
				}
				return this.DrivenVignette;
			}
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x00187C76 File Offset: 0x00185E76
		public void SetBloom(DialogueBloomData data)
		{
			this.bloomFrom = this.BloomNow;
			this.bloomToMap = data.MapBloom;
			this.bloomTo = DialogueCameraFX.BloomState(data);
			this.bloomStart = Time.time;
			this.bloomBlend = data.Blend;
		}

		// Token: 0x0600391C RID: 14620 RVA: 0x00187CB3 File Offset: 0x00185EB3
		public void SetVignette(DialogueVignetteData data)
		{
			this.vignetteFrom = this.VignetteNow;
			this.vignetteTo = Mathf.Clamp01(data.Intensity);
			this.vignetteStart = Time.time;
			this.vignetteBlend = data.Blend;
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x00187CEC File Offset: 0x00185EEC
		public void Stop()
		{
			this.Begin(null, this.AllowBloom);
			if (this.bloom != null)
			{
				UnityEngine.Object.Destroy(this.bloom);
			}
			this.bloom = null;
			DialogueOverlay.SetVignette(0f);
			DialogueOverlay.SetStill(null, 0f, null);
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x00187D3C File Offset: 0x00185F3C
		private void LateUpdate()
		{
			if (this.Camera == null)
			{
				return;
			}
			Vector4 bloomNow = this.BloomNow;
			Bloom mapBloomSource = DialogueCameraFX.MapBloomSource;
			if (this.AllowBloom && bloomNow.x > 0.001f && mapBloomSource != null)
			{
				if (this.bloom == null || this.bloom.gameObject != this.Camera.gameObject)
				{
					if (this.bloom != null)
					{
						UnityEngine.Object.Destroy(this.bloom);
					}
					this.bloom = this.Camera.GetComponent<Bloom>();
					if (this.bloom == null)
					{
						this.bloom = this.Camera.gameObject.AddComponent<Bloom>();
					}
					this.bloom.blurAndFlaresShader = mapBloomSource.blurAndFlaresShader;
					this.bloom.screenBlendShader = mapBloomSource.screenBlendShader;
					this.bloom.brightPassFilterShader = mapBloomSource.brightPassFilterShader;
					this.bloom.lensFlareShader = mapBloomSource.lensFlareShader;
					this.bloom.quality = mapBloomSource.quality;
					this.bloom.tweakMode = mapBloomSource.tweakMode;
					this.bloom.screenBlendMode = mapBloomSource.screenBlendMode;
					this.bloom.hdr = mapBloomSource.hdr;
				}
				this.bloom.bloomIntensity = bloomNow.x;
				this.bloom.bloomThreshold = bloomNow.y;
				this.bloom.sepBlurSpread = bloomNow.z;
				this.bloom.bloomBlurIterations = Mathf.Clamp(Mathf.RoundToInt(bloomNow.w), 1, 4);
				this.bloom.enabled = true;
			}
			else if (this.bloom != null)
			{
				this.bloom.enabled = false;
			}
			DialogueOverlay.SetVignette(this.VignetteNow);
			string path = this.Driven ? this.DrivenStill : this.still;
			float stillAlphaNow = this.StillAlphaNow;
			DialogueSlotManager component = base.GetComponent<DialogueSlotManager>();
			DialogueOverlay.SetStill((stillAlphaNow > 0.001f && component != null) ? component.StillTexture(path) : null, stillAlphaNow, this.Driven ? this.DrivenStillData : this.stillData);
		}

		// Token: 0x0600391F RID: 14623 RVA: 0x00187F72 File Offset: 0x00186172
		private void OnDestroy()
		{
			if (this.bloom != null)
			{
				UnityEngine.Object.Destroy(this.bloom);
			}
		}

		// Token: 0x040037DF RID: 14303
		public Camera Camera;

		// Token: 0x040037E0 RID: 14304
		public bool AllowBloom = true;

		// Token: 0x040037E1 RID: 14305
		public bool Driven;

		// Token: 0x040037E2 RID: 14306
		public Vector4 DrivenBloom;

		// Token: 0x040037E3 RID: 14307
		public float DrivenVignette;

		// Token: 0x040037E4 RID: 14308
		public string DrivenStill;

		// Token: 0x040037E5 RID: 14309
		public DialogueStillData DrivenStillData;

		// Token: 0x040037E6 RID: 14310
		public float DrivenStillAlpha;

		// Token: 0x040037E7 RID: 14311
		private Bloom bloom;

		// Token: 0x040037E8 RID: 14312
		private Vector4 bloomFrom;

		// Token: 0x040037E9 RID: 14313
		private Vector4 bloomTo;

		// Token: 0x040037EA RID: 14314
		private bool bloomToMap;

		// Token: 0x040037EB RID: 14315
		private float bloomStart;

		// Token: 0x040037EC RID: 14316
		private float bloomBlend;

		// Token: 0x040037ED RID: 14317
		private float vignetteFrom;

		// Token: 0x040037EE RID: 14318
		private float vignetteTo;

		// Token: 0x040037EF RID: 14319
		private float vignetteStart;

		// Token: 0x040037F0 RID: 14320
		private float vignetteBlend;

		// Token: 0x040037F1 RID: 14321
		private string still;

		// Token: 0x040037F2 RID: 14322
		private DialogueStillData stillData;

		// Token: 0x040037F3 RID: 14323
		private float stillFrom;

		// Token: 0x040037F4 RID: 14324
		private float stillTo;

		// Token: 0x040037F5 RID: 14325
		private float stillStart;

		// Token: 0x040037F6 RID: 14326
		private float stillBlend;
	}
}

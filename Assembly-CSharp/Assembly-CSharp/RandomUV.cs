using System;
using UnityEngine;

// Token: 0x02000710 RID: 1808
[RequireComponent(typeof(Renderer))]
public class RandomUV : MonoBehaviour
{
	// Token: 0x06003461 RID: 13409 RVA: 0x00170128 File Offset: 0x0016E328
	private void Awake()
	{
		this.propertyBlock = new MaterialPropertyBlock();
		this.targetRenderer = base.GetComponent<Renderer>();
		this.mat = ((this.targetRenderer.sharedMaterials.Length != 0) ? this.targetRenderer.sharedMaterials[0] : null);
		this.offsetXPropertyId = Shader.PropertyToID(this.offsetXPropertyName);
		this.offsetYPropertyId = Shader.PropertyToID(this.offsetYPropertyName);
		this.texturePropertyId = Shader.PropertyToID(this.texturePropertyName + "_ST");
		if (this.mat == null)
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		if (!this.useTextureOffset)
		{
			if (this.mat.HasProperty(this.offsetXPropertyId))
			{
				this.U.x = this.mat.GetFloat(this.offsetXPropertyId);
			}
			else
			{
				this.U.x = 0f;
			}
			if (this.mat.HasProperty(this.offsetYPropertyId))
			{
				this.V.x = this.mat.GetFloat(this.offsetYPropertyId);
			}
			else
			{
				this.V.x = 0f;
			}
			this.U.y = UnityEngine.Random.Range(this.rangeU.x, this.rangeU.y);
			this.V.y = UnityEngine.Random.Range(this.rangeV.x, this.rangeV.y);
			return;
		}
		if (!this.mat.HasProperty(this.texturePropertyName))
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		this.textureScale = this.mat.GetTextureScale(this.texturePropertyName);
		Vector2 textureOffset = this.mat.GetTextureOffset(this.texturePropertyName);
		this.U.x = textureOffset.x;
		this.U.y = UnityEngine.Random.Range(this.rangeU.x, this.rangeU.y);
		this.V.x = textureOffset.y;
		this.V.y = UnityEngine.Random.Range(this.rangeV.x, this.rangeV.y);
	}

	// Token: 0x06003462 RID: 13410 RVA: 0x00170350 File Offset: 0x0016E550
	private void Update()
	{
		if (!this.targetRenderer.isVisible)
		{
			return;
		}
		if (this.moving)
		{
			if (this.currentTime <= this.timeToMove)
			{
				this.currentTime += Time.deltaTime;
				float num = Mathf.Lerp(this.U.x, this.U.y, this.currentTime / this.timeToMove);
				float num2 = Mathf.Lerp(this.V.x, this.V.y, this.currentTime / this.timeToMove);
				this.targetRenderer.GetPropertyBlock(this.propertyBlock, 0);
				if (this.useTextureOffset)
				{
					this.propertyBlock.SetVector(this.texturePropertyId, new Vector4(this.textureScale.x, this.textureScale.y, num, num2));
				}
				else
				{
					this.propertyBlock.SetFloat(this.offsetXPropertyId, num);
					this.propertyBlock.SetFloat(this.offsetYPropertyId, num2);
				}
				this.targetRenderer.SetPropertyBlock(this.propertyBlock, 0);
			}
			else
			{
				this.currentTime = 0f;
				this.U.x = this.U.y;
				this.U.y = UnityEngine.Random.Range(this.rangeU.x, this.rangeU.y);
				this.V.x = this.V.y;
				this.V.y = UnityEngine.Random.Range(this.rangeV.x, this.rangeV.y);
				this.moving = false;
			}
		}
		if (!this.moving)
		{
			if (this.currentTime <= this.timePause)
			{
				this.currentTime += Time.deltaTime;
				return;
			}
			this.currentTime = 0f;
			this.moving = true;
		}
	}

	// Token: 0x04003222 RID: 12834
	[SerializeField]
	private bool useTextureOffset;

	// Token: 0x04003223 RID: 12835
	[SerializeField]
	private string texturePropertyName = "_MainTex";

	// Token: 0x04003224 RID: 12836
	private int texturePropertyId = -1;

	// Token: 0x04003225 RID: 12837
	[SerializeField]
	private string offsetXPropertyName = "_XMove";

	// Token: 0x04003226 RID: 12838
	private int offsetXPropertyId = -1;

	// Token: 0x04003227 RID: 12839
	[SerializeField]
	private string offsetYPropertyName = "_YMove";

	// Token: 0x04003228 RID: 12840
	private int offsetYPropertyId = -1;

	// Token: 0x04003229 RID: 12841
	[SerializeField]
	private Vector2 rangeU = Vector2.zero;

	// Token: 0x0400322A RID: 12842
	[SerializeField]
	private Vector2 rangeV = Vector2.zero;

	// Token: 0x0400322B RID: 12843
	[SerializeField]
	private float timeToMove = 0.35f;

	// Token: 0x0400322C RID: 12844
	[SerializeField]
	private float timePause = 0.75f;

	// Token: 0x0400322D RID: 12845
	private MaterialPropertyBlock propertyBlock;

	// Token: 0x0400322E RID: 12846
	private Renderer targetRenderer;

	// Token: 0x0400322F RID: 12847
	private Material mat;

	// Token: 0x04003230 RID: 12848
	private Vector2 textureScale = Vector2.one;

	// Token: 0x04003231 RID: 12849
	private Vector2 U;

	// Token: 0x04003232 RID: 12850
	private Vector2 V;

	// Token: 0x04003233 RID: 12851
	private float currentTime;

	// Token: 0x04003234 RID: 12852
	private bool moving;

	// Token: 0x04003235 RID: 12853
	[Tooltip("this is used in a custom editor in character project, do not remove")]
	private bool overrideName;
}

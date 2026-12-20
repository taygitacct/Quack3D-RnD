using System;
using UnityEngine;

// Token: 0x0200070F RID: 1807
public class PuppetController : MonoBehaviour
{
	// Token: 0x0600345A RID: 13402 RVA: 0x0016FE14 File Offset: 0x0016E014
	private void Start()
	{
		this.puppet = base.gameObject.transform;
		this.charAnim = base.gameObject.GetComponent<Animator>();
		this.oldJamState = 0;
		this.oldPos = this.puppet.transform.localPosition;
	}

	// Token: 0x0600345B RID: 13403 RVA: 0x0016FE60 File Offset: 0x0016E060
	private float getBPS()
	{
		return (float)Mathf.RoundToInt(this.puppetBPS.localPosition.y * 100f);
	}

	// Token: 0x0600345C RID: 13404 RVA: 0x0016FE7E File Offset: 0x0016E07E
	private int getJamState()
	{
		return Mathf.RoundToInt(this.puppetJamState.localPosition.y * 100f);
	}

	// Token: 0x0600345D RID: 13405 RVA: 0x0016FE9B File Offset: 0x0016E09B
	private Vector2 getLookVector()
	{
		return new Vector2(this.lookNode.localPosition.x * 100f, this.lookNode.localPosition.y * 100f);
	}

	// Token: 0x0600345E RID: 13406 RVA: 0x0016FED0 File Offset: 0x0016E0D0
	private void FixedUpdate()
	{
		if (this.dynamicWalk)
		{
			this.currentVelocity = base.transform.InverseTransformDirection(this.rb.linearVelocity);
			if (this.currentVelocity != Vector3.zero)
			{
				if (this.layerLerp < 1f)
				{
					this.layerLerp += 0.06f;
					if (this.layerLerp > 1f)
					{
						this.layerLerp = 1f;
					}
				}
				this.charAnim.SetLayerWeight(this.charAnim.GetLayerIndex("Movement"), this.layerLerp);
				this.charAnim.SetFloat("XBlend", this.currentVelocity.x);
				this.charAnim.SetFloat("ZBlend", this.currentVelocity.z);
			}
			else
			{
				if (this.layerLerp > 0f)
				{
					this.layerLerp -= 0.06f;
					if (this.layerLerp < 0f)
					{
						this.layerLerp = 0f;
					}
				}
				this.charAnim.SetLayerWeight(this.charAnim.GetLayerIndex("Movement"), this.layerLerp);
			}
		}
		if (this.getJamState() != this.oldJamState)
		{
			this.oldJamState = Mathf.RoundToInt((float)this.getJamState());
			this.charAnim.CrossFade("Jam" + this.oldJamState.ToString(), 0.5f, this.charAnim.GetLayerIndex("FullAction"));
		}
		this.charAnim.SetFloat("Tempo", this.getBPS());
		if (this.getLookVector() != Vector2.zero)
		{
			this.charAnim.SetFloat("XLook", this.getLookVector().x);
			this.charAnim.SetFloat("YLook", this.getLookVector().y);
		}
		this.oldPos = this.puppet.transform.localPosition;
	}

	// Token: 0x0600345F RID: 13407 RVA: 0x001700CC File Offset: 0x0016E2CC
	private void LateUpdate()
	{
		this.puppet.position = this.rb.gameObject.transform.position;
		this.puppet.rotation = this.rb.gameObject.transform.rotation;
	}

	// Token: 0x04003217 RID: 12823
	private Transform puppet;

	// Token: 0x04003218 RID: 12824
	public Transform puppetJamState;

	// Token: 0x04003219 RID: 12825
	public Transform puppetBPS;

	// Token: 0x0400321A RID: 12826
	public Transform lookNode;

	// Token: 0x0400321B RID: 12827
	private int oldJamState;

	// Token: 0x0400321C RID: 12828
	private float layerLerp;

	// Token: 0x0400321D RID: 12829
	private Vector3 currentVelocity;

	// Token: 0x0400321E RID: 12830
	private Vector3 oldPos;

	// Token: 0x0400321F RID: 12831
	public bool dynamicWalk = true;

	// Token: 0x04003220 RID: 12832
	public Rigidbody rb;

	// Token: 0x04003221 RID: 12833
	private Animator charAnim;
}

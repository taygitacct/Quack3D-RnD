using System;
using UnityEngine;

// Token: 0x020005F2 RID: 1522
public class PulseColor : MonoBehaviour
{
	// Token: 0x06002641 RID: 9793 RVA: 0x000E1458 File Offset: 0x000DF658
	private void OnEnable()
	{
		this.origColor = this.Sprite.color;
		this.startTime = Time.time;
		this.Sprite.color = this.Color1;
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x000E1487 File Offset: 0x000DF687
	private void OnDisable()
	{
		this.Sprite.color = this.origColor;
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x000E149A File Offset: 0x000DF69A
	private void Start()
	{
	}

	// Token: 0x06002644 RID: 9796 RVA: 0x000E149C File Offset: 0x000DF69C
	private void Update()
	{
		this.Sprite.color = Color.Lerp(this.Color1, this.Color2, Mathf.PingPong((Time.time - this.startTime) * 2f, 1f));
	}

	// Token: 0x04002424 RID: 9252
	public UISprite Sprite;

	// Token: 0x04002425 RID: 9253
	public Color Color1;

	// Token: 0x04002426 RID: 9254
	public Color Color2;

	// Token: 0x04002427 RID: 9255
	private Color origColor;

	// Token: 0x04002428 RID: 9256
	private float startTime;
}

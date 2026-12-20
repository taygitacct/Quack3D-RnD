using System;
using UnityEngine;

// Token: 0x020002C1 RID: 705
public class SM_materialColorRandomizer : MonoBehaviour
{
	// Token: 0x06001552 RID: 5458 RVA: 0x00081290 File Offset: 0x0007F490
	public void Start()
	{
		if (!this.unifiedcolor)
		{
			this.colr = UnityEngine.Random.Range(this.color1.r, this.color2.r);
			this.colg = UnityEngine.Random.Range(this.color1.g, this.color2.g);
			this.colb = UnityEngine.Random.Range(this.color1.b, this.color2.b);
			this.cola = UnityEngine.Random.Range(this.color1.a, this.color2.a);
		}
		if (this.unifiedcolor)
		{
			float value = UnityEngine.Random.value;
			this.colr = Mathf.Min(this.color1.r, this.color2.r) + Mathf.Abs(this.color1.r - this.color2.r) * value;
			this.colg = Mathf.Min(this.color1.g, this.color2.g) + Mathf.Abs(this.color1.g - this.color2.g) * value;
			this.colb = Mathf.Min(this.color1.b, this.color2.b) + Mathf.Abs(this.color1.b - this.color2.b) * value;
		}
		base.GetComponent<Renderer>().material.color = new Color(this.colr, this.colg, this.colb, this.cola);
	}

	// Token: 0x04000FB6 RID: 4022
	public Color color1 = new Color(0.6f, 0.6f, 0.6f, 1f);

	// Token: 0x04000FB7 RID: 4023
	public Color color2 = new Color(0.4f, 0.4f, 0.4f, 1f);

	// Token: 0x04000FB8 RID: 4024
	public bool unifiedcolor = true;

	// Token: 0x04000FB9 RID: 4025
	private float colr;

	// Token: 0x04000FBA RID: 4026
	private float colg;

	// Token: 0x04000FBB RID: 4027
	private float colb;

	// Token: 0x04000FBC RID: 4028
	private float cola;
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006F8 RID: 1784
public class CompositorRequest : IEnumerator
{
	// Token: 0x140000E7 RID: 231
	// (add) Token: 0x060033F2 RID: 13298 RVA: 0x0016C7E8 File Offset: 0x0016A9E8
	// (remove) Token: 0x060033F3 RID: 13299 RVA: 0x0016C820 File Offset: 0x0016AA20
	public event Action Complete;

	// Token: 0x060033F4 RID: 13300 RVA: 0x0016C855 File Offset: 0x0016AA55
	public CompositorRequest(Texture tex, Texture hairTex, Texture armorMask, Texture skinTex, bool isRaw)
	{
		this.tex = tex;
		this.hairTex = hairTex;
		this.armorMaskTex = armorMask;
		this.skinTex = skinTex;
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x0016C885 File Offset: 0x0016AA85
	public void OnComplete()
	{
		this.isDone = true;
		if (this.Complete != null)
		{
			this.Complete();
		}
	}

	// Token: 0x060033F6 RID: 13302 RVA: 0x0016C8A1 File Offset: 0x0016AAA1
	public void Composite(TextureCompositor compositor)
	{
		if (compositor != null)
		{
			compositor.Composite(this);
			return;
		}
		TextureCompositor.Instance.Composite(this);
	}

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x060033F7 RID: 13303 RVA: 0x0016C8BF File Offset: 0x0016AABF
	public object Current
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060033F8 RID: 13304 RVA: 0x0016C8C2 File Offset: 0x0016AAC2
	public bool MoveNext()
	{
		return !this.isDone;
	}

	// Token: 0x060033F9 RID: 13305 RVA: 0x0016C8CD File Offset: 0x0016AACD
	public void Reset()
	{
	}

	// Token: 0x040031C4 RID: 12740
	public List<CompositorTask> tasks = new List<CompositorTask>();

	// Token: 0x040031C6 RID: 12742
	public Texture tex;

	// Token: 0x040031C7 RID: 12743
	public Texture hairTex;

	// Token: 0x040031C8 RID: 12744
	public Texture armorMaskTex;

	// Token: 0x040031C9 RID: 12745
	public Texture skinTex;

	// Token: 0x040031CA RID: 12746
	public bool isDone;
}

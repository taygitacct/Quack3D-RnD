using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200072D RID: 1837
public class XMLNodeSimple
{
	// Token: 0x060034FA RID: 13562 RVA: 0x00172F0C File Offset: 0x0017110C
	public XMLNodeSimple()
	{
		this.tagName = "NONE";
		this.parentNode = null;
		this.children = new ArrayList();
		this.attributes = new Dictionary<string, string>();
	}

	// Token: 0x0400329D RID: 12957
	public string tagName;

	// Token: 0x0400329E RID: 12958
	public XMLNodeSimple parentNode;

	// Token: 0x0400329F RID: 12959
	public ArrayList children;

	// Token: 0x040032A0 RID: 12960
	public Dictionary<string, string> attributes;
}

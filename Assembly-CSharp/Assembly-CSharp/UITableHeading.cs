using System;
using UnityEngine;

// Token: 0x02000616 RID: 1558
public class UITableHeading : MonoBehaviour
{
	// Token: 0x060027A7 RID: 10151 RVA: 0x000E9CFC File Offset: 0x000E7EFC
	public void Init(string title = "Movement")
	{
		this.Title.text = title;
	}

	// Token: 0x04002589 RID: 9609
	public UILabel Title;
}

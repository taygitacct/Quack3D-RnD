using System;
using UnityEngine;

// Token: 0x02000265 RID: 613
[AttributeUsage(AttributeTargets.Field, Inherited = true)]
public class CommentAttribute : PropertyAttribute
{
	// Token: 0x06001060 RID: 4192 RVA: 0x0005FCA5 File Offset: 0x0005DEA5
	public CommentAttribute(string text)
	{
		this.text = text;
	}

	// Token: 0x04000C0F RID: 3087
	public readonly string text;
}

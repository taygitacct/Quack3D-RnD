using System;
using System.Collections.Generic;

// Token: 0x020002E4 RID: 740
public class ChatFilteredMessage
{
	// Token: 0x0600160E RID: 5646 RVA: 0x00088C4C File Offset: 0x00086E4C
	public override string ToString()
	{
		string str = "Code: " + this.code.ToString() + ", Terms: ";
		int count = this.terms.Count;
		for (int i = 0; i < count; i++)
		{
			str += this.terms[i];
			if (i < count - 1)
			{
				str += ", ";
			}
		}
		str += ", Indices:";
		count = this.indices.Count;
		for (int i = 0; i < count; i++)
		{
			str += this.indices[i].ToString();
			if (i < count - 1)
			{
				str += ", ";
			}
		}
		return str + ", msg: " + this.maskedMessage;
	}

	// Token: 0x040010EF RID: 4335
	public int code;

	// Token: 0x040010F0 RID: 4336
	public List<string> terms = new List<string>();

	// Token: 0x040010F1 RID: 4337
	public List<int> indices = new List<int>();

	// Token: 0x040010F2 RID: 4338
	public string maskedMessage;
}

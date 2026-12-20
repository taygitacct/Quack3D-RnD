using System;
using System.Threading;

// Token: 0x020003DE RID: 990
public static class ReceiptSequence
{
	// Token: 0x0600202F RID: 8239 RVA: 0x000C8381 File Offset: 0x000C6581
	public static long Next()
	{
		return Interlocked.Increment(ref ReceiptSequence.next);
	}

	// Token: 0x0400199F RID: 6559
	private static long next;
}

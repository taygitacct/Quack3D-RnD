using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000013 RID: 19
public class SoundPath : MonoBehaviour
{
	// Token: 0x0400007F RID: 127
	public List<SoundPath.Edge> Edges;

	// Token: 0x04000080 RID: 128
	public List<SoundPath.Node> Vertices;

	// Token: 0x020008EE RID: 2286
	public class Edge
	{
		// Token: 0x04003B5D RID: 15197
		public int id;

		// Token: 0x04003B5E RID: 15198
		public int nodeA;

		// Token: 0x04003B5F RID: 15199
		public int nodeB;
	}

	// Token: 0x020008EF RID: 2287
	public class Node
	{
		// Token: 0x04003B60 RID: 15200
		public int id;

		// Token: 0x04003B61 RID: 15201
		public Vector3 position;

		// Token: 0x04003B62 RID: 15202
		public List<int> neighbors;

		// Token: 0x04003B63 RID: 15203
		public float audioDistance;

		// Token: 0x04003B64 RID: 15204
		public float pathWidth;
	}
}

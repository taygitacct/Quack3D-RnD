using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000716 RID: 1814
public class SetGlobalShaderParameter : MonoBehaviour
{
	// Token: 0x06003478 RID: 13432 RVA: 0x00170C38 File Offset: 0x0016EE38
	private void Start()
	{
		foreach (SetGlobalShaderParameter.GlobalShaderParameter globalShaderParameter in this.parameters)
		{
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Color)
			{
				Shader.SetGlobalColor(globalShaderParameter.propertyName, globalShaderParameter.globalColor);
			}
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Float)
			{
				Shader.SetGlobalFloat(globalShaderParameter.propertyName, globalShaderParameter.globalFloat);
			}
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Int)
			{
				Shader.SetGlobalInt(globalShaderParameter.propertyName, globalShaderParameter.globalInt);
			}
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Texture)
			{
				Shader.SetGlobalTexture(globalShaderParameter.propertyName, globalShaderParameter.globalTexture);
			}
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Vector)
			{
				if (globalShaderParameter.player && Entities.Instance != null && Entities.Instance.me != null)
				{
					globalShaderParameter.globalVector = Entities.Instance.me.wrapper.transform;
				}
				if (globalShaderParameter.globalVector != null)
				{
					Shader.SetGlobalVector(globalShaderParameter.propertyName, globalShaderParameter.globalVector.position);
				}
			}
		}
	}

	// Token: 0x06003479 RID: 13433 RVA: 0x00170D58 File Offset: 0x0016EF58
	private void Update()
	{
		foreach (SetGlobalShaderParameter.GlobalShaderParameter globalShaderParameter in this.parameters)
		{
			if (globalShaderParameter.globalType == SetGlobalShaderParameter.GlobalShaderParameter.Type.Vector && globalShaderParameter.globalVector != null)
			{
				if (!globalShaderParameter.rotation)
				{
					Shader.SetGlobalVector(globalShaderParameter.propertyName, globalShaderParameter.globalVector.position);
				}
				else
				{
					Shader.SetGlobalVector(globalShaderParameter.propertyName, globalShaderParameter.globalVector.forward);
				}
			}
		}
	}

	// Token: 0x04003258 RID: 12888
	public List<SetGlobalShaderParameter.GlobalShaderParameter> parameters = new List<SetGlobalShaderParameter.GlobalShaderParameter>();

	// Token: 0x02000DDC RID: 3548
	[Serializable]
	public class GlobalShaderParameter
	{
		// Token: 0x04005279 RID: 21113
		public bool player;

		// Token: 0x0400527A RID: 21114
		public bool rotation;

		// Token: 0x0400527B RID: 21115
		public string propertyName;

		// Token: 0x0400527C RID: 21116
		public SetGlobalShaderParameter.GlobalShaderParameter.Type globalType;

		// Token: 0x0400527D RID: 21117
		public Color globalColor;

		// Token: 0x0400527E RID: 21118
		public float globalFloat;

		// Token: 0x0400527F RID: 21119
		public int globalInt;

		// Token: 0x04005280 RID: 21120
		public Texture2D globalTexture;

		// Token: 0x04005281 RID: 21121
		public Transform globalVector;

		// Token: 0x02000E7C RID: 3708
		public enum Type
		{
			// Token: 0x040054E8 RID: 21736
			Color,
			// Token: 0x040054E9 RID: 21737
			Float,
			// Token: 0x040054EA RID: 21738
			Int,
			// Token: 0x040054EB RID: 21739
			Texture,
			// Token: 0x040054EC RID: 21740
			Vector
		}
	}
}

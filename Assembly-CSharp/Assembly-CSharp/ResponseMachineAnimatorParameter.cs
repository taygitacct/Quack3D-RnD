using System;

// Token: 0x0200050C RID: 1292
public class ResponseMachineAnimatorParameter : Response
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x000CB3AC File Offset: 0x000C95AC
	public ResponseMachineAnimatorParameter(int npcID, AnimatorParameterType animatorParameterType, string parameterName, int valueInt, float valueFloat, bool valueBool)
	{
		this.type = 19;
		this.cmd = 9;
		this.npcID = npcID;
		this.animatorParameterType = animatorParameterType;
		this.parameterName = parameterName;
		this.valueInt = valueInt;
		this.valueFloat = valueFloat;
		this.valueBool = valueBool;
	}

	// Token: 0x04001E96 RID: 7830
	public int npcID;

	// Token: 0x04001E97 RID: 7831
	public AnimatorParameterType animatorParameterType;

	// Token: 0x04001E98 RID: 7832
	public string parameterName;

	// Token: 0x04001E99 RID: 7833
	public int valueInt;

	// Token: 0x04001E9A RID: 7834
	public float valueFloat;

	// Token: 0x04001E9B RID: 7835
	public bool valueBool;
}

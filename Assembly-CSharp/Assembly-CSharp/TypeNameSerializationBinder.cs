using System;
using System.Runtime.Serialization;
using UnityEngine;

// Token: 0x0200057B RID: 1403
public class TypeNameSerializationBinder : SerializationBinder
{
	// Token: 0x06002251 RID: 8785 RVA: 0x000CC984 File Offset: 0x000CAB84
	public override Type BindToType(string assemblyName, string typeName)
	{
		try
		{
			return Type.GetType(typeName, true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		return null;
	}
}

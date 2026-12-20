using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003AF RID: 943
public class UILiveEventCommandEditor : UIWindow
{
	// Token: 0x06001EED RID: 7917 RVA: 0x000BE419 File Offset: 0x000BC619
	public void Show(int requestedLiveEventID, int requestedCommandID)
	{
		this.liveEventID = requestedLiveEventID;
		this.commandID = requestedCommandID;
		this.Refresh();
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x000BE430 File Offset: 0x000BC630
	public void Refresh()
	{
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		base.ChangeSize();
		this.Type.items = Session.MyPlayerData.LiveEventsData.Schema.CommandDisplayNames.ToList<string>();
		bool showDefault;
		if (this.commandID == -1)
		{
			showDefault = true;
			this.commandSchemaID = 0;
			this.IDLabel.text = "(ID will be chosen when saved)";
			this.Time.value = 0.0.ToString();
		}
		else
		{
			showDefault = false;
			LiveEvent liveEvent = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[this.liveEventID];
			int num = Array.IndexOf<int>(liveEvent.CommandIDs, this.commandID);
			int num2 = liveEvent.CommandSchemaIndices[num];
			this.commandSchemaID = schema.CommandSchemaIDs[num2];
			this.IDLabel.text = this.commandID.ToString();
			this.Time.value = liveEvent.CommandTimes[num].ToString();
		}
		EventDelegate.Remove(this.Type.onChange, new EventDelegate.Callback(this.OnCommandTypeChanged));
		EventDelegate.Add(this.Type.onChange, new EventDelegate.Callback(this.OnCommandTypeChanged));
		int key = schema.CommandSchemaIDs[this.commandSchemaID];
		int num3 = schema.CommandSchemaIndices[key];
		string text = schema.CommandDisplayNames[num3];
		this.Type.Set(text, false);
		this.TypeLabel.text = text;
		this.RefreshFields(showDefault);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x000BE5CC File Offset: 0x000BC7CC
	private ValueTuple<float, float, float> GetVectorComponents(LiveEventCommand cmd, LiveEventVector3 vector)
	{
		float @float = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.XFieldID);
		float float2 = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.YFieldID);
		float float3 = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, vector.ZFieldID);
		return new ValueTuple<float, float, float>(@float, float2, float3);
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x000BE639 File Offset: 0x000BC839
	private void AddVectorFields(LiveEventVector3 vector, HashSet<int> floatVectorFieldIDs)
	{
		floatVectorFieldIDs.Add(vector.XFieldID);
		floatVectorFieldIDs.Add(vector.YFieldID);
		floatVectorFieldIDs.Add(vector.ZFieldID);
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x000BE664 File Offset: 0x000BC864
	private Vector3 GetPosition(LiveEventCommand cmd, LiveEventVector3 vector)
	{
		if (cmd.ShowDefault)
		{
			return Entities.Instance.me.entitycontroller.transform.position;
		}
		ValueTuple<float, float, float> vectorComponents = this.GetVectorComponents(cmd, vector);
		float item = vectorComponents.Item1;
		float item2 = vectorComponents.Item2;
		float item3 = vectorComponents.Item3;
		return new Vector3(item, item2, item3);
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x000BE6B8 File Offset: 0x000BC8B8
	private Quaternion GetRotation(LiveEventCommand cmd, LiveEventVector3 vector)
	{
		if (cmd.ShowDefault)
		{
			return Entities.Instance.me.entitycontroller.transform.rotation;
		}
		ValueTuple<float, float, float> vectorComponents = this.GetVectorComponents(cmd, vector);
		float item = vectorComponents.Item1;
		float item2 = vectorComponents.Item2;
		float item3 = vectorComponents.Item3;
		return Quaternion.Euler(item, item2, item3);
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x000BE70C File Offset: 0x000BC90C
	private Vector3 GetScale(LiveEventCommand cmd, LiveEventVector3 vector)
	{
		if (cmd.ShowDefault)
		{
			return Entities.Instance.me.entitycontroller.transform.localScale;
		}
		ValueTuple<float, float, float> vectorComponents = this.GetVectorComponents(cmd, vector);
		float item = vectorComponents.Item1;
		float item2 = vectorComponents.Item2;
		float item3 = vectorComponents.Item3;
		return new Vector3(item, item2, item3);
	}

	// Token: 0x06001EF4 RID: 7924 RVA: 0x000BE760 File Offset: 0x000BC960
	private void RefreshGizmos(LiveEventCommand cmd)
	{
		foreach (UILiveEventCommandEditor.GizmoTracker gizmoTracker in this.GizmoTrackers.Values)
		{
			gizmoTracker.Destroy();
		}
		this.GizmoTrackers.Clear();
		int num = cmd.Schema.CommandGizmoCounts[cmd.SchemaIndex];
		for (int i = 0; i < num; i++)
		{
			LiveEventGizmo gizmo = cmd.Schema.GetGizmo(cmd.SchemaIndex, i);
			this.spawnPadGizmo = UnityEngine.Object.Instantiate<UILiveEventGizmo>(this.SpawnPadGizmoTemplate);
			if (cmd.ShowDefault)
			{
				this.spawnPadGizmo.transform.position = Entities.Instance.me.entitycontroller.transform.position;
				this.spawnPadGizmo.transform.rotation = Entities.Instance.me.entitycontroller.transform.rotation;
				this.spawnPadGizmo.transform.localScale = Entities.Instance.me.entitycontroller.transform.localScale;
			}
			else
			{
				if (gizmo.PositionVectorIdx != -1)
				{
					LiveEventVector3 vector = cmd.Schema.GetVector(cmd.SchemaIndex, gizmo.PositionVectorIdx);
					this.spawnPadGizmo.transform.position = this.GetPosition(cmd, vector);
				}
				if (gizmo.RotationVectorIdx != -1)
				{
					LiveEventVector3 vector2 = cmd.Schema.GetVector(cmd.SchemaIndex, gizmo.RotationVectorIdx);
					this.spawnPadGizmo.transform.rotation = this.GetRotation(cmd, vector2);
				}
				if (gizmo.ScaleVectorIdx != -1)
				{
					LiveEventVector3 vector3 = cmd.Schema.GetVector(cmd.SchemaIndex, gizmo.ScaleVectorIdx);
					this.spawnPadGizmo.transform.localScale = this.GetScale(cmd, vector3);
				}
			}
			UILiveEventCommandVector positionVector = null;
			UILiveEventCommandVector rotationVector = null;
			UILiveEventCommandVector scaleVector = null;
			if (gizmo.PositionVectorIdx != -1)
			{
				positionVector = this.Vectors[gizmo.PositionVectorIdx];
			}
			if (gizmo.RotationVectorIdx != -1)
			{
				rotationVector = this.Vectors[gizmo.RotationVectorIdx];
			}
			if (gizmo.ScaleVectorIdx != -1)
			{
				scaleVector = this.Vectors[gizmo.ScaleVectorIdx];
			}
			UILiveEventCommandEditor.GizmoTracker value = new UILiveEventCommandEditor.GizmoTracker(this.spawnPadGizmo, i, cmd, positionVector, rotationVector, scaleVector);
			this.GizmoTrackers.Add(i, value);
		}
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x000BE9C8 File Offset: 0x000BCBC8
	private void RefreshVectors(LiveEventCommand cmd, HashSet<int> floatVectorFieldIDs)
	{
		this.Vectors.Clear();
		int num = cmd.Schema.CommandVectorCounts[cmd.SchemaIndex];
		for (int i = 0; i < num; i++)
		{
			UILiveEventCommandVector uiliveEventCommandVector = UnityEngine.Object.Instantiate<UILiveEventCommandVector>(this.VectorTemplate);
			uiliveEventCommandVector.transform.SetParent(this.FieldTable.transform, false);
			this.Vectors.Add(i, uiliveEventCommandVector);
			LiveEventVector3 vector = cmd.Schema.GetVector(cmd.SchemaIndex, i);
			this.AddVectorFields(vector, floatVectorFieldIDs);
			uiliveEventCommandVector.Show(cmd, vector, i);
		}
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x000BEA54 File Offset: 0x000BCC54
	private void RefreshFloats(LiveEventCommand cmd, HashSet<int> floatVectorFieldIDs)
	{
		int num = cmd.Schema.CommandFloatCounts[cmd.SchemaIndex];
		for (int i = 0; i < num; i++)
		{
			if (!floatVectorFieldIDs.Contains(i))
			{
				UILiveEventCommandFloat uiliveEventCommandFloat = UnityEngine.Object.Instantiate<UILiveEventCommandFloat>(this.FloatTemplate);
				uiliveEventCommandFloat.transform.SetParent(this.FieldTable.transform, false);
				uiliveEventCommandFloat.Show(cmd, i);
			}
		}
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x000BEAB4 File Offset: 0x000BCCB4
	private void RefreshStrings(LiveEventCommand cmd)
	{
		int num = cmd.Schema.CommandStringCounts[cmd.SchemaIndex];
		for (int i = 0; i < num; i++)
		{
			UILiveEventCommandString uiliveEventCommandString = UnityEngine.Object.Instantiate<UILiveEventCommandString>(this.StringTemplate);
			uiliveEventCommandString.transform.SetParent(this.FieldTable.transform, false);
			uiliveEventCommandString.Show(cmd, i);
		}
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x000BEB0C File Offset: 0x000BCD0C
	private void RefreshInts(LiveEventCommand cmd)
	{
		int num = cmd.Schema.CommandIntCounts[cmd.SchemaIndex];
		for (int i = 0; i < num; i++)
		{
			UILiveEventCommandInteger uiliveEventCommandInteger = UnityEngine.Object.Instantiate<UILiveEventCommandInteger>(this.IntegerTemplate);
			uiliveEventCommandInteger.transform.SetParent(this.FieldTable.transform, false);
			uiliveEventCommandInteger.Show(cmd, i);
		}
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x000BEB64 File Offset: 0x000BCD64
	private void RefreshFields(bool showDefault)
	{
		for (int i = this.FieldTable.transform.childCount - 1; i >= 0; i--)
		{
			Transform child = this.FieldTable.transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
		this.floatVectorFieldIDs.Clear();
		LiveEvent liveEvent = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[this.liveEventID];
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		int key = schema.CommandSchemaIDs[this.commandSchemaID];
		int commandSchemaIndex = schema.CommandSchemaIndices[key];
		int commandIndex = -1;
		if (this.commandID != -1)
		{
			commandIndex = Array.IndexOf<int>(liveEvent.CommandIDs, this.commandID);
		}
		LiveEventCommand cmd = new LiveEventCommand(liveEvent, schema, commandIndex, commandSchemaIndex, showDefault);
		this.RefreshStrings(cmd);
		this.RefreshInts(cmd);
		this.RefreshVectors(cmd, this.floatVectorFieldIDs);
		this.RefreshFloats(cmd, this.floatVectorFieldIDs);
		this.RefreshGizmos(cmd);
		this.FieldTable.repositionNow = true;
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x000BEC7D File Offset: 0x000BCE7D
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000BEC8B File Offset: 0x000BCE8B
	public void OnBackgroundClick()
	{
		if (this.spawnPadGizmo != null)
		{
			this.spawnPadGizmo.Solidify();
			Gizmo.Disable(this.spawnPadGizmo.transform);
		}
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x000BECB8 File Offset: 0x000BCEB8
	private void OnEnable()
	{
		Game instance = Game.Instance;
		instance.onBackgroundClick = (Action)Delegate.Combine(instance.onBackgroundClick, new Action(this.OnBackgroundClick));
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SaveCommandBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSaveCommandClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.PlayCommandBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnPlayCommandClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.DuplicateCommandBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnDuplicateCommandClicked));
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x000BEDB0 File Offset: 0x000BCFB0
	private void OnDisable()
	{
		Game instance = Game.Instance;
		instance.onBackgroundClick = (Action)Delegate.Remove(instance.onBackgroundClick, new Action(this.OnBackgroundClick));
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SaveCommandBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSaveCommandClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.PlayCommandBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnPlayCommandClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.DuplicateCommandBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnDuplicateCommandClicked));
		EventDelegate.Remove(this.Type.onChange, new EventDelegate.Callback(this.OnCommandTypeChanged));
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x000BEEC4 File Offset: 0x000BD0C4
	private void OnPlayCommandClicked(GameObject go)
	{
		int startingCommand = Array.IndexOf<int>(Session.MyPlayerData.LiveEventsData.EditorLiveEvents[this.liveEventID].CommandIDs, this.commandID);
		AEC.getInstance().sendRequest(new RequestLiveEventPlay(this.liveEventID, startingCommand));
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x000BEF14 File Offset: 0x000BD114
	private void OnCommandTypeChanged()
	{
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		int num = this.Type.CurrentIndex();
		this.TypeLabel.text = schema.CommandDisplayNames[num];
		this.commandSchemaID = schema.CommandSchemaIDs[num];
		this.RefreshFields(true);
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000BEF65 File Offset: 0x000BD165
	private void OnCloseClicked(GameObject go)
	{
		this.ClosePanel();
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x000BEF70 File Offset: 0x000BD170
	private void Save(int commandID)
	{
		List<LiveEventDBManager.LiveEventIntField> list = new List<LiveEventDBManager.LiveEventIntField>();
		List<LiveEventDBManager.LiveEventFloatField> list2 = new List<LiveEventDBManager.LiveEventFloatField>();
		List<LiveEventDBManager.LiveEventStringField> list3 = new List<LiveEventDBManager.LiveEventStringField>();
		List<LiveEventDBManager.LiveEventBoolField> boolFields = new List<LiveEventDBManager.LiveEventBoolField>();
		foreach (object obj in this.FieldTable.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.gameObject.activeSelf)
			{
				UILiveEventCommandData component = transform.GetComponent<UILiveEventCommandData>();
				UILiveEventCommandInteger uiliveEventCommandInteger = component as UILiveEventCommandInteger;
				if (uiliveEventCommandInteger != null)
				{
					int data = int.Parse(uiliveEventCommandInteger.Integer.value);
					list.Add(new LiveEventDBManager.LiveEventIntField
					{
						FieldID = uiliveEventCommandInteger.FieldID,
						Data = data
					});
				}
				else
				{
					UILiveEventCommandFloat uiliveEventCommandFloat = component as UILiveEventCommandFloat;
					if (uiliveEventCommandFloat != null)
					{
						if (!this.floatVectorFieldIDs.Contains(uiliveEventCommandFloat.FieldID))
						{
							float data2 = float.Parse(uiliveEventCommandFloat.Float.value);
							list2.Add(new LiveEventDBManager.LiveEventFloatField
							{
								FieldID = uiliveEventCommandFloat.FieldID,
								Data = data2
							});
						}
					}
					else
					{
						UILiveEventCommandString uiliveEventCommandString = component as UILiveEventCommandString;
						if (uiliveEventCommandString != null)
						{
							string value = uiliveEventCommandString.String.value;
							list3.Add(new LiveEventDBManager.LiveEventStringField
							{
								FieldID = uiliveEventCommandString.FieldID,
								Data = value
							});
						}
						else
						{
							UILiveEventCommandVector uiliveEventCommandVector = component as UILiveEventCommandVector;
							if (uiliveEventCommandVector == null)
							{
								throw new NotImplementedException();
							}
							LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
							int commandSchemaIdx = schema.CommandSchemaIndices[this.commandSchemaID];
							LiveEventVector3 vector = schema.GetVector(commandSchemaIdx, uiliveEventCommandVector.FieldID);
							list2.Add(new LiveEventDBManager.LiveEventFloatField
							{
								FieldID = vector.XFieldID,
								Data = float.Parse(uiliveEventCommandVector.X.value)
							});
							list2.Add(new LiveEventDBManager.LiveEventFloatField
							{
								FieldID = vector.YFieldID,
								Data = float.Parse(uiliveEventCommandVector.Y.value)
							});
							list2.Add(new LiveEventDBManager.LiveEventFloatField
							{
								FieldID = vector.ZFieldID,
								Data = float.Parse(uiliveEventCommandVector.Z.value)
							});
						}
					}
				}
			}
		}
		int timeMilliseconds = int.Parse(this.Time.value);
		RequestLiveEventCommandAddUpdate r = new RequestLiveEventCommandAddUpdate(this.liveEventID, commandID, this.commandSchemaID, timeMilliseconds, list, list2, list3, boolFields);
		AEC.getInstance().sendRequest(r);
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x000BF228 File Offset: 0x000BD428
	private void OnSaveCommandClicked(GameObject go)
	{
		this.Save(this.commandID);
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x000BF236 File Offset: 0x000BD436
	private void OnDuplicateCommandClicked(GameObject go)
	{
		this.Save(-1);
	}

	// Token: 0x04001817 RID: 6167
	public UILiveEventGizmo SpawnPadGizmoTemplate;

	// Token: 0x04001818 RID: 6168
	public UIButton CloseBtn;

	// Token: 0x04001819 RID: 6169
	public UIButton SaveCommandBtn;

	// Token: 0x0400181A RID: 6170
	public UIButton PlayCommandBtn;

	// Token: 0x0400181B RID: 6171
	public UIButton DuplicateCommandBtn;

	// Token: 0x0400181C RID: 6172
	public UITable FieldTable;

	// Token: 0x0400181D RID: 6173
	public UILabel IDLabel;

	// Token: 0x0400181E RID: 6174
	public UIInput Time;

	// Token: 0x0400181F RID: 6175
	public UILabel TypeLabel;

	// Token: 0x04001820 RID: 6176
	public UIPopupList Type;

	// Token: 0x04001821 RID: 6177
	public UILiveEventCommandInteger IntegerTemplate;

	// Token: 0x04001822 RID: 6178
	public UILiveEventCommandFloat FloatTemplate;

	// Token: 0x04001823 RID: 6179
	public UILiveEventCommandString StringTemplate;

	// Token: 0x04001824 RID: 6180
	public UILiveEventCommandVector VectorTemplate;

	// Token: 0x04001825 RID: 6181
	public int liveEventID = -1;

	// Token: 0x04001826 RID: 6182
	public int commandID = -1;

	// Token: 0x04001827 RID: 6183
	public int commandSchemaID = -1;

	// Token: 0x04001828 RID: 6184
	private UILiveEventGizmo spawnPadGizmo;

	// Token: 0x04001829 RID: 6185
	private Dictionary<int, UILiveEventCommandVector> Vectors = new Dictionary<int, UILiveEventCommandVector>();

	// Token: 0x0400182A RID: 6186
	private Dictionary<int, UILiveEventCommandEditor.GizmoTracker> GizmoTrackers = new Dictionary<int, UILiveEventCommandEditor.GizmoTracker>();

	// Token: 0x0400182B RID: 6187
	private HashSet<int> floatVectorFieldIDs = new HashSet<int>();

	// Token: 0x02000B43 RID: 2883
	private class GizmoTracker
	{
		// Token: 0x06004592 RID: 17810 RVA: 0x001B7D2C File Offset: 0x001B5F2C
		public GizmoTracker(UILiveEventGizmo gizmoGO, int gizmoID, LiveEventCommand cmd, UILiveEventCommandVector positionVector, UILiveEventCommandVector rotationVector, UILiveEventCommandVector scaleVector)
		{
			this.GizmoGO = gizmoGO;
			LiveEventGizmo gizmo = cmd.Schema.GetGizmo(cmd.SchemaIndex, this.GizmoID);
			this.GizmoID = gizmoID;
			this.PositionVector = positionVector;
			this.RotationVector = rotationVector;
			this.ScaleVector = scaleVector;
			this.cmd = cmd;
			Gizmo.Enable(this.GizmoGO.transform, new Action<Transform>(this.OnGizmoUpdate), false, false, false);
			this.GizmoGO.Liquify();
			this.GizmoGO.gameObject.SetActive(true);
			if (gizmo.PositionVectorIdx != -1)
			{
				UILiveEventCommandVector positionVector2 = this.PositionVector;
				positionVector2.OnUpdate = (Action)Delegate.Combine(positionVector2.OnUpdate, new Action(this.OnVectorUpdate));
			}
			if (gizmo.RotationVectorIdx != -1)
			{
				UILiveEventCommandVector rotationVector2 = this.RotationVector;
				rotationVector2.OnUpdate = (Action)Delegate.Combine(rotationVector2.OnUpdate, new Action(this.OnVectorUpdate));
			}
			if (gizmo.ScaleVectorIdx != -1)
			{
				UILiveEventCommandVector scaleVector2 = this.ScaleVector;
				scaleVector2.OnUpdate = (Action)Delegate.Combine(scaleVector2.OnUpdate, new Action(this.OnVectorUpdate));
			}
			gizmoGO.OnUpdate = (Action<Transform>)Delegate.Combine(gizmoGO.OnUpdate, new Action<Transform>(this.OnGizmoUpdate));
			this.OnGizmoUpdate(gizmoGO.transform);
		}

		// Token: 0x06004593 RID: 17811 RVA: 0x001B7E7C File Offset: 0x001B607C
		public void OnGizmoUpdate(Transform transform)
		{
			LiveEventGizmo gizmo = this.cmd.Schema.GetGizmo(this.cmd.SchemaIndex, this.GizmoID);
			if (gizmo.PositionVectorIdx != -1)
			{
				this.PositionVector.Show(this.cmd, transform.position);
			}
			if (gizmo.RotationVectorIdx != -1)
			{
				this.RotationVector.Show(this.cmd, transform.rotation.eulerAngles);
			}
			if (gizmo.ScaleVectorIdx != -1)
			{
				this.ScaleVector.Show(this.cmd, transform.localScale);
			}
		}

		// Token: 0x06004594 RID: 17812 RVA: 0x001B7F11 File Offset: 0x001B6111
		public void OnVectorUpdate()
		{
			this.OnGizmoUpdate(this.GizmoGO.transform);
		}

		// Token: 0x06004595 RID: 17813 RVA: 0x001B7F24 File Offset: 0x001B6124
		public void Destroy()
		{
			Gizmo.Disable(this.GizmoGO.transform);
			UnityEngine.Object.DestroyImmediate(this.GizmoGO.gameObject);
		}

		// Token: 0x04004518 RID: 17688
		public readonly UILiveEventGizmo GizmoGO;

		// Token: 0x04004519 RID: 17689
		public readonly UILiveEventCommandVector PositionVector;

		// Token: 0x0400451A RID: 17690
		public readonly UILiveEventCommandVector RotationVector;

		// Token: 0x0400451B RID: 17691
		public readonly UILiveEventCommandVector ScaleVector;

		// Token: 0x0400451C RID: 17692
		public readonly int GizmoID;

		// Token: 0x0400451D RID: 17693
		private readonly LiveEventCommand cmd;
	}
}

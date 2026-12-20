using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Assets.Scripts.Game;
using Microsoft.CSharp.RuntimeBinder;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x020006A0 RID: 1696
public class UIMapEditor : UIWindow
{
	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x06002F22 RID: 12066 RVA: 0x0012EC97 File Offset: 0x0012CE97
	// (set) Token: 0x06002F23 RID: 12067 RVA: 0x0012EC9E File Offset: 0x0012CE9E
	public static UIMapEditor Instance { get; private set; }

	// Token: 0x06002F24 RID: 12068 RVA: 0x0012ECA8 File Offset: 0x0012CEA8
	public static void Load()
	{
		if (UIMapEditor.Instance == null)
		{
			UIWindow.ClearWindows();
			UIMapEditor.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/MapEditor"), UIManager.Instance.transform).GetComponent<UIMapEditor>();
			UIMapEditor.Instance.Init();
		}
		UIMapEditor.Instance.Refresh();
	}

	// Token: 0x06002F25 RID: 12069 RVA: 0x0012ECFE File Offset: 0x0012CEFE
	public static void Toggle()
	{
		if (UIMapEditor.Instance == null)
		{
			UIMapEditor.Load();
			return;
		}
		UIMapEditor.Instance.Close();
	}

	// Token: 0x06002F26 RID: 12070 RVA: 0x0012ED1D File Offset: 0x0012CF1D
	public static void AddPlayerSpawnerPlatformMesh(GameObject parent)
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/PlayerSpawnerMesh") as GameObject, parent.transform);
	}

	// Token: 0x06002F27 RID: 12071 RVA: 0x0012ED3C File Offset: 0x0012CF3C
	public void TeleToMachine()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestTeleport(this.selectedMapEntityItem.entity.Position.x, this.selectedMapEntityItem.entity.Position.y, this.selectedMapEntityItem.entity.Position.z, (int)this.selectedMapEntityItem.entity.RotationY, GameTime.realtimeSinceServerStartup));
		Player me = Entities.Instance.me;
		me.position = new Vector3(this.selectedMapEntityItem.entity.Position.x, this.selectedMapEntityItem.entity.Position.y, this.selectedMapEntityItem.entity.Position.z);
		me.rotation = Quaternion.Euler(0f, this.selectedMapEntityItem.entity.RotationY, 0f);
		me.wrapper.transform.SetPositionAndRotation(me.position, me.rotation);
	}

	// Token: 0x06002F28 RID: 12072 RVA: 0x0012EE54 File Offset: 0x0012D054
	public void MoveDismountToPlayerPosition()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		Player me = Entities.Instance.me;
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__140.<>p__2 == null)
		{
			UIMapEditor.<>o__140.<>p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target = UIMapEditor.<>o__140.<>p__2.Target;
		CallSite <>p__ = UIMapEditor.<>o__140.<>p__2;
		if (UIMapEditor.<>o__140.<>p__1 == null)
		{
			UIMapEditor.<>o__140.<>p__1 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target2 = UIMapEditor.<>o__140.<>p__1.Target;
		CallSite <>p__2 = UIMapEditor.<>o__140.<>p__1;
		if (UIMapEditor.<>o__140.<>p__0 == null)
		{
			UIMapEditor.<>o__140.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target(<>p__, target2(<>p__2, UIMapEditor.<>o__140.<>p__0.Target(UIMapEditor.<>o__140.<>p__0, obj, "DismountX"), null)))
		{
			if (UIMapEditor.<>o__140.<>p__3 == null)
			{
				UIMapEditor.<>o__140.<>p__3 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__140.<>p__3.Target(UIMapEditor.<>o__140.<>p__3, obj, "DismountX", new JValue(""));
		}
		if (UIMapEditor.<>o__140.<>p__5 == null)
		{
			UIMapEditor.<>o__140.<>p__5 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target3 = UIMapEditor.<>o__140.<>p__5.Target;
		CallSite <>p__3 = UIMapEditor.<>o__140.<>p__5;
		if (UIMapEditor.<>o__140.<>p__4 == null)
		{
			UIMapEditor.<>o__140.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target3(<>p__3, UIMapEditor.<>o__140.<>p__4.Target(UIMapEditor.<>o__140.<>p__4, obj, "DismountX")).Value = me.position.x;
		if (UIMapEditor.<>o__140.<>p__8 == null)
		{
			UIMapEditor.<>o__140.<>p__8 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target4 = UIMapEditor.<>o__140.<>p__8.Target;
		CallSite <>p__4 = UIMapEditor.<>o__140.<>p__8;
		if (UIMapEditor.<>o__140.<>p__7 == null)
		{
			UIMapEditor.<>o__140.<>p__7 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target5 = UIMapEditor.<>o__140.<>p__7.Target;
		CallSite <>p__5 = UIMapEditor.<>o__140.<>p__7;
		if (UIMapEditor.<>o__140.<>p__6 == null)
		{
			UIMapEditor.<>o__140.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target4(<>p__4, target5(<>p__5, UIMapEditor.<>o__140.<>p__6.Target(UIMapEditor.<>o__140.<>p__6, obj, "DismountY"), null)))
		{
			if (UIMapEditor.<>o__140.<>p__9 == null)
			{
				UIMapEditor.<>o__140.<>p__9 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__140.<>p__9.Target(UIMapEditor.<>o__140.<>p__9, obj, "DismountY", new JValue(""));
		}
		if (UIMapEditor.<>o__140.<>p__11 == null)
		{
			UIMapEditor.<>o__140.<>p__11 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target6 = UIMapEditor.<>o__140.<>p__11.Target;
		CallSite <>p__6 = UIMapEditor.<>o__140.<>p__11;
		if (UIMapEditor.<>o__140.<>p__10 == null)
		{
			UIMapEditor.<>o__140.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target6(<>p__6, UIMapEditor.<>o__140.<>p__10.Target(UIMapEditor.<>o__140.<>p__10, obj, "DismountY")).Value = me.position.y;
		if (UIMapEditor.<>o__140.<>p__14 == null)
		{
			UIMapEditor.<>o__140.<>p__14 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target7 = UIMapEditor.<>o__140.<>p__14.Target;
		CallSite <>p__7 = UIMapEditor.<>o__140.<>p__14;
		if (UIMapEditor.<>o__140.<>p__13 == null)
		{
			UIMapEditor.<>o__140.<>p__13 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target8 = UIMapEditor.<>o__140.<>p__13.Target;
		CallSite <>p__8 = UIMapEditor.<>o__140.<>p__13;
		if (UIMapEditor.<>o__140.<>p__12 == null)
		{
			UIMapEditor.<>o__140.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target7(<>p__7, target8(<>p__8, UIMapEditor.<>o__140.<>p__12.Target(UIMapEditor.<>o__140.<>p__12, obj, "DismountZ"), null)))
		{
			if (UIMapEditor.<>o__140.<>p__15 == null)
			{
				UIMapEditor.<>o__140.<>p__15 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__140.<>p__15.Target(UIMapEditor.<>o__140.<>p__15, obj, "DismountZ", new JValue(""));
		}
		if (UIMapEditor.<>o__140.<>p__17 == null)
		{
			UIMapEditor.<>o__140.<>p__17 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target9 = UIMapEditor.<>o__140.<>p__17.Target;
		CallSite <>p__9 = UIMapEditor.<>o__140.<>p__17;
		if (UIMapEditor.<>o__140.<>p__16 == null)
		{
			UIMapEditor.<>o__140.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target9(<>p__9, UIMapEditor.<>o__140.<>p__16.Target(UIMapEditor.<>o__140.<>p__16, obj, "DismountZ")).Value = me.position.z;
		if (UIMapEditor.<>o__140.<>p__20 == null)
		{
			UIMapEditor.<>o__140.<>p__20 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target10 = UIMapEditor.<>o__140.<>p__20.Target;
		CallSite <>p__10 = UIMapEditor.<>o__140.<>p__20;
		if (UIMapEditor.<>o__140.<>p__19 == null)
		{
			UIMapEditor.<>o__140.<>p__19 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target11 = UIMapEditor.<>o__140.<>p__19.Target;
		CallSite <>p__11 = UIMapEditor.<>o__140.<>p__19;
		if (UIMapEditor.<>o__140.<>p__18 == null)
		{
			UIMapEditor.<>o__140.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target10(<>p__10, target11(<>p__11, UIMapEditor.<>o__140.<>p__18.Target(UIMapEditor.<>o__140.<>p__18, obj, "DismountRotation"), null)))
		{
			if (UIMapEditor.<>o__140.<>p__21 == null)
			{
				UIMapEditor.<>o__140.<>p__21 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__140.<>p__21.Target(UIMapEditor.<>o__140.<>p__21, obj, "DismountRotation", new JValue(""));
		}
		if (UIMapEditor.<>o__140.<>p__23 == null)
		{
			UIMapEditor.<>o__140.<>p__23 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target12 = UIMapEditor.<>o__140.<>p__23.Target;
		CallSite <>p__12 = UIMapEditor.<>o__140.<>p__23;
		if (UIMapEditor.<>o__140.<>p__22 == null)
		{
			UIMapEditor.<>o__140.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target12(<>p__12, UIMapEditor.<>o__140.<>p__22.Target(UIMapEditor.<>o__140.<>p__22, obj, "DismountRotation")).Value = me.rotation.eulerAngles.y;
		if (UIMapEditor.<>o__140.<>p__25 == null)
		{
			UIMapEditor.<>o__140.<>p__25 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target13 = UIMapEditor.<>o__140.<>p__25.Target;
		CallSite <>p__13 = UIMapEditor.<>o__140.<>p__25;
		if (UIMapEditor.<>o__140.<>p__24 == null)
		{
			UIMapEditor.<>o__140.<>p__24 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target13(<>p__13, UIMapEditor.<>o__140.<>p__24.Target(UIMapEditor.<>o__140.<>p__24, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, this.selectedMapEntityItem.entity));
	}

	// Token: 0x06002F29 RID: 12073 RVA: 0x0012F774 File Offset: 0x0012D974
	public void DuplicateMachine()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		if (this.MachineTypeDropDownList.value.Trim() == "")
		{
			return;
		}
		int num = UnityEngine.Random.Range(1073741823, int.MaxValue);
		UIMapEditor.retainer["UniqueID"] = num.ToString(CultureInfo.InvariantCulture);
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__141.<>p__1 == null)
		{
			UIMapEditor.<>o__141.<>p__1 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target = UIMapEditor.<>o__141.<>p__1.Target;
		CallSite <>p__ = UIMapEditor.<>o__141.<>p__1;
		if (UIMapEditor.<>o__141.<>p__0 == null)
		{
			UIMapEditor.<>o__141.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target(<>p__, UIMapEditor.<>o__141.<>p__0.Target(UIMapEditor.<>o__141.<>p__0, obj, "MachineID")).Value = UIMapEditor.nextMachineId.ToString(CultureInfo.InvariantCulture);
		if (UIMapEditor.<>o__141.<>p__3 == null)
		{
			UIMapEditor.<>o__141.<>p__3 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target2 = UIMapEditor.<>o__141.<>p__3.Target;
		CallSite <>p__2 = UIMapEditor.<>o__141.<>p__3;
		if (UIMapEditor.<>o__141.<>p__2 == null)
		{
			UIMapEditor.<>o__141.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target2(<>p__2, UIMapEditor.<>o__141.<>p__2.Target(UIMapEditor.<>o__141.<>p__2, obj, "UniqueID")).Value = num;
		if (UIMapEditor.<>o__141.<>p__5 == null)
		{
			UIMapEditor.<>o__141.<>p__5 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target3 = UIMapEditor.<>o__141.<>p__5.Target;
		CallSite <>p__3 = UIMapEditor.<>o__141.<>p__5;
		if (UIMapEditor.<>o__141.<>p__4 == null)
		{
			UIMapEditor.<>o__141.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target3(<>p__3, UIMapEditor.<>o__141.<>p__4.Target(UIMapEditor.<>o__141.<>p__4, obj, "AssetBundle")).Value = this.AssetBundleInput.textField.value;
		if (UIMapEditor.<>o__141.<>p__7 == null)
		{
			UIMapEditor.<>o__141.<>p__7 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target4 = UIMapEditor.<>o__141.<>p__7.Target;
		CallSite <>p__4 = UIMapEditor.<>o__141.<>p__7;
		if (UIMapEditor.<>o__141.<>p__6 == null)
		{
			UIMapEditor.<>o__141.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target4(<>p__4, UIMapEditor.<>o__141.<>p__6.Target(UIMapEditor.<>o__141.<>p__6, obj, "AssetName")).Value = this.EditMachineChosenAssetName;
		if (UIMapEditor.<>o__141.<>p__9 == null)
		{
			UIMapEditor.<>o__141.<>p__9 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target5 = UIMapEditor.<>o__141.<>p__9.Target;
		CallSite <>p__5 = UIMapEditor.<>o__141.<>p__9;
		if (UIMapEditor.<>o__141.<>p__8 == null)
		{
			UIMapEditor.<>o__141.<>p__8 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target5(<>p__5, UIMapEditor.<>o__141.<>p__8.Target(UIMapEditor.<>o__141.<>p__8, obj, "MachineName")).Value = this.MachineNameInput.largeTextField.value;
		if (UIMapEditor.<>o__141.<>p__11 == null)
		{
			UIMapEditor.<>o__141.<>p__11 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target6 = UIMapEditor.<>o__141.<>p__11.Target;
		CallSite <>p__6 = UIMapEditor.<>o__141.<>p__11;
		if (UIMapEditor.<>o__141.<>p__10 == null)
		{
			UIMapEditor.<>o__141.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target6(<>p__6, UIMapEditor.<>o__141.<>p__10.Target(UIMapEditor.<>o__141.<>p__10, obj, "machineType")).Value = this.MachineTypeDropDownList.value;
		if (UIMapEditor.<>o__141.<>p__13 == null)
		{
			UIMapEditor.<>o__141.<>p__13 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target7 = UIMapEditor.<>o__141.<>p__13.Target;
		CallSite <>p__7 = UIMapEditor.<>o__141.<>p__13;
		if (UIMapEditor.<>o__141.<>p__12 == null)
		{
			UIMapEditor.<>o__141.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target7(<>p__7, UIMapEditor.<>o__141.<>p__12.Target(UIMapEditor.<>o__141.<>p__12, obj, "respawnTime")).Value = Convert.ToInt32(this.RespawnTimeInput.GetTextValue());
		if (UIMapEditor.<>o__141.<>p__15 == null)
		{
			UIMapEditor.<>o__141.<>p__15 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target8 = UIMapEditor.<>o__141.<>p__15.Target;
		CallSite <>p__8 = UIMapEditor.<>o__141.<>p__15;
		if (UIMapEditor.<>o__141.<>p__14 == null)
		{
			UIMapEditor.<>o__141.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target8(<>p__8, UIMapEditor.<>o__141.<>p__14.Target(UIMapEditor.<>o__141.<>p__14, obj, "combatBlocked")).Value = this.CombatBlockedInput.GetCheckValue();
		if (UIMapEditor.<>o__141.<>p__17 == null)
		{
			UIMapEditor.<>o__141.<>p__17 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target9 = UIMapEditor.<>o__141.<>p__17.Target;
		CallSite <>p__9 = UIMapEditor.<>o__141.<>p__17;
		if (UIMapEditor.<>o__141.<>p__16 == null)
		{
			UIMapEditor.<>o__141.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target9(<>p__9, UIMapEditor.<>o__141.<>p__16.Target(UIMapEditor.<>o__141.<>p__16, obj, "changeState")).Value = this.ChangeStateInput.GetCheckValue();
		if (UIMapEditor.<>o__141.<>p__19 == null)
		{
			UIMapEditor.<>o__141.<>p__19 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target10 = UIMapEditor.<>o__141.<>p__19.Target;
		CallSite <>p__10 = UIMapEditor.<>o__141.<>p__19;
		if (UIMapEditor.<>o__141.<>p__18 == null)
		{
			UIMapEditor.<>o__141.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target10(<>p__10, UIMapEditor.<>o__141.<>p__18.Target(UIMapEditor.<>o__141.<>p__18, obj, "ScaleX")).Value = float.Parse(this.EditMachineScaleX.value);
		if (UIMapEditor.<>o__141.<>p__21 == null)
		{
			UIMapEditor.<>o__141.<>p__21 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target11 = UIMapEditor.<>o__141.<>p__21.Target;
		CallSite <>p__11 = UIMapEditor.<>o__141.<>p__21;
		if (UIMapEditor.<>o__141.<>p__20 == null)
		{
			UIMapEditor.<>o__141.<>p__20 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target11(<>p__11, UIMapEditor.<>o__141.<>p__20.Target(UIMapEditor.<>o__141.<>p__20, obj, "ScaleY")).Value = float.Parse(this.EditMachineScaleY.value);
		if (UIMapEditor.<>o__141.<>p__23 == null)
		{
			UIMapEditor.<>o__141.<>p__23 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target12 = UIMapEditor.<>o__141.<>p__23.Target;
		CallSite <>p__12 = UIMapEditor.<>o__141.<>p__23;
		if (UIMapEditor.<>o__141.<>p__22 == null)
		{
			UIMapEditor.<>o__141.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target12(<>p__12, UIMapEditor.<>o__141.<>p__22.Target(UIMapEditor.<>o__141.<>p__22, obj, "ScaleZ")).Value = float.Parse(this.EditMachineScaleZ.value);
		if (UIMapEditor.<>o__141.<>p__26 == null)
		{
			UIMapEditor.<>o__141.<>p__26 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target13 = UIMapEditor.<>o__141.<>p__26.Target;
		CallSite <>p__13 = UIMapEditor.<>o__141.<>p__26;
		if (UIMapEditor.<>o__141.<>p__25 == null)
		{
			UIMapEditor.<>o__141.<>p__25 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target14 = UIMapEditor.<>o__141.<>p__25.Target;
		CallSite <>p__14 = UIMapEditor.<>o__141.<>p__25;
		if (UIMapEditor.<>o__141.<>p__24 == null)
		{
			UIMapEditor.<>o__141.<>p__24 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target13(<>p__13, target14(<>p__14, UIMapEditor.<>o__141.<>p__24.Target(UIMapEditor.<>o__141.<>p__24, obj, "Distance"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__27 == null)
			{
				UIMapEditor.<>o__141.<>p__27 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__27.Target(UIMapEditor.<>o__141.<>p__27, obj, "Distance", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__29 == null)
		{
			UIMapEditor.<>o__141.<>p__29 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target15 = UIMapEditor.<>o__141.<>p__29.Target;
		CallSite <>p__15 = UIMapEditor.<>o__141.<>p__29;
		if (UIMapEditor.<>o__141.<>p__28 == null)
		{
			UIMapEditor.<>o__141.<>p__28 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target15(<>p__15, UIMapEditor.<>o__141.<>p__28.Target(UIMapEditor.<>o__141.<>p__28, obj, "Distance")).Value = float.Parse(this.EditMachineDistance.value);
		if (UIMapEditor.<>o__141.<>p__32 == null)
		{
			UIMapEditor.<>o__141.<>p__32 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target16 = UIMapEditor.<>o__141.<>p__32.Target;
		CallSite <>p__16 = UIMapEditor.<>o__141.<>p__32;
		if (UIMapEditor.<>o__141.<>p__31 == null)
		{
			UIMapEditor.<>o__141.<>p__31 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target17 = UIMapEditor.<>o__141.<>p__31.Target;
		CallSite <>p__17 = UIMapEditor.<>o__141.<>p__31;
		if (UIMapEditor.<>o__141.<>p__30 == null)
		{
			UIMapEditor.<>o__141.<>p__30 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target16(<>p__16, target17(<>p__17, UIMapEditor.<>o__141.<>p__30.Target(UIMapEditor.<>o__141.<>p__30, obj, "Animation"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__33 == null)
			{
				UIMapEditor.<>o__141.<>p__33 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__33.Target(UIMapEditor.<>o__141.<>p__33, obj, "Animation", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__35 == null)
		{
			UIMapEditor.<>o__141.<>p__35 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target18 = UIMapEditor.<>o__141.<>p__35.Target;
		CallSite <>p__18 = UIMapEditor.<>o__141.<>p__35;
		if (UIMapEditor.<>o__141.<>p__34 == null)
		{
			UIMapEditor.<>o__141.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target18(<>p__18, UIMapEditor.<>o__141.<>p__34.Target(UIMapEditor.<>o__141.<>p__34, obj, "Animation")).Value = this.EditMachineAnimation.value.Trim();
		if (UIMapEditor.<>o__141.<>p__38 == null)
		{
			UIMapEditor.<>o__141.<>p__38 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target19 = UIMapEditor.<>o__141.<>p__38.Target;
		CallSite <>p__19 = UIMapEditor.<>o__141.<>p__38;
		if (UIMapEditor.<>o__141.<>p__37 == null)
		{
			UIMapEditor.<>o__141.<>p__37 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target20 = UIMapEditor.<>o__141.<>p__37.Target;
		CallSite <>p__20 = UIMapEditor.<>o__141.<>p__37;
		if (UIMapEditor.<>o__141.<>p__36 == null)
		{
			UIMapEditor.<>o__141.<>p__36 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target19(<>p__19, target20(<>p__20, UIMapEditor.<>o__141.<>p__36.Target(UIMapEditor.<>o__141.<>p__36, obj, "SFX"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__39 == null)
			{
				UIMapEditor.<>o__141.<>p__39 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__39.Target(UIMapEditor.<>o__141.<>p__39, obj, "SFX", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__41 == null)
		{
			UIMapEditor.<>o__141.<>p__41 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target21 = UIMapEditor.<>o__141.<>p__41.Target;
		CallSite <>p__21 = UIMapEditor.<>o__141.<>p__41;
		if (UIMapEditor.<>o__141.<>p__40 == null)
		{
			UIMapEditor.<>o__141.<>p__40 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target21(<>p__21, UIMapEditor.<>o__141.<>p__40.Target(UIMapEditor.<>o__141.<>p__40, obj, "SFX")).Value = this.EditMachineSFX.value.Trim();
		if (UIMapEditor.<>o__141.<>p__44 == null)
		{
			UIMapEditor.<>o__141.<>p__44 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target22 = UIMapEditor.<>o__141.<>p__44.Target;
		CallSite <>p__22 = UIMapEditor.<>o__141.<>p__44;
		if (UIMapEditor.<>o__141.<>p__43 == null)
		{
			UIMapEditor.<>o__141.<>p__43 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target23 = UIMapEditor.<>o__141.<>p__43.Target;
		CallSite <>p__23 = UIMapEditor.<>o__141.<>p__43;
		if (UIMapEditor.<>o__141.<>p__42 == null)
		{
			UIMapEditor.<>o__141.<>p__42 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target22(<>p__22, target23(<>p__23, UIMapEditor.<>o__141.<>p__42.Target(UIMapEditor.<>o__141.<>p__42, obj, "toggleMode"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__45 == null)
			{
				UIMapEditor.<>o__141.<>p__45 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__45.Target(UIMapEditor.<>o__141.<>p__45, obj, "toggleMode", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__47 == null)
		{
			UIMapEditor.<>o__141.<>p__47 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target24 = UIMapEditor.<>o__141.<>p__47.Target;
		CallSite <>p__24 = UIMapEditor.<>o__141.<>p__47;
		if (UIMapEditor.<>o__141.<>p__46 == null)
		{
			UIMapEditor.<>o__141.<>p__46 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target24(<>p__24, UIMapEditor.<>o__141.<>p__46.Target(UIMapEditor.<>o__141.<>p__46, obj, "toggleMode")).Value = this.ToggleModeDropDownList.value;
		if (UIMapEditor.<>o__141.<>p__50 == null)
		{
			UIMapEditor.<>o__141.<>p__50 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target25 = UIMapEditor.<>o__141.<>p__50.Target;
		CallSite <>p__25 = UIMapEditor.<>o__141.<>p__50;
		if (UIMapEditor.<>o__141.<>p__49 == null)
		{
			UIMapEditor.<>o__141.<>p__49 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target26 = UIMapEditor.<>o__141.<>p__49.Target;
		CallSite <>p__26 = UIMapEditor.<>o__141.<>p__49;
		if (UIMapEditor.<>o__141.<>p__48 == null)
		{
			UIMapEditor.<>o__141.<>p__48 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target25(<>p__25, target26(<>p__26, UIMapEditor.<>o__141.<>p__48.Target(UIMapEditor.<>o__141.<>p__48, obj, "collisionMode"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__51 == null)
			{
				UIMapEditor.<>o__141.<>p__51 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__51.Target(UIMapEditor.<>o__141.<>p__51, obj, "collisionMode", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__53 == null)
		{
			UIMapEditor.<>o__141.<>p__53 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target27 = UIMapEditor.<>o__141.<>p__53.Target;
		CallSite <>p__27 = UIMapEditor.<>o__141.<>p__53;
		if (UIMapEditor.<>o__141.<>p__52 == null)
		{
			UIMapEditor.<>o__141.<>p__52 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target27(<>p__27, UIMapEditor.<>o__141.<>p__52.Target(UIMapEditor.<>o__141.<>p__52, obj, "collisionMode")).Value = this.CollisionModeDropDownList.value;
		if (UIMapEditor.<>o__141.<>p__56 == null)
		{
			UIMapEditor.<>o__141.<>p__56 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target28 = UIMapEditor.<>o__141.<>p__56.Target;
		CallSite <>p__28 = UIMapEditor.<>o__141.<>p__56;
		if (UIMapEditor.<>o__141.<>p__55 == null)
		{
			UIMapEditor.<>o__141.<>p__55 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target29 = UIMapEditor.<>o__141.<>p__55.Target;
		CallSite <>p__29 = UIMapEditor.<>o__141.<>p__55;
		if (UIMapEditor.<>o__141.<>p__54 == null)
		{
			UIMapEditor.<>o__141.<>p__54 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target28(<>p__28, target29(<>p__29, UIMapEditor.<>o__141.<>p__54.Target(UIMapEditor.<>o__141.<>p__54, obj, "CastAnimation"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__57 == null)
			{
				UIMapEditor.<>o__141.<>p__57 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__57.Target(UIMapEditor.<>o__141.<>p__57, obj, "CastAnimation", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__59 == null)
		{
			UIMapEditor.<>o__141.<>p__59 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target30 = UIMapEditor.<>o__141.<>p__59.Target;
		CallSite <>p__30 = UIMapEditor.<>o__141.<>p__59;
		if (UIMapEditor.<>o__141.<>p__58 == null)
		{
			UIMapEditor.<>o__141.<>p__58 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target30(<>p__30, UIMapEditor.<>o__141.<>p__58.Target(UIMapEditor.<>o__141.<>p__58, obj, "CastAnimation")).Value = this.EditMachineCastAnimation.value.Trim();
		if (UIMapEditor.<>o__141.<>p__62 == null)
		{
			UIMapEditor.<>o__141.<>p__62 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target31 = UIMapEditor.<>o__141.<>p__62.Target;
		CallSite <>p__31 = UIMapEditor.<>o__141.<>p__62;
		if (UIMapEditor.<>o__141.<>p__61 == null)
		{
			UIMapEditor.<>o__141.<>p__61 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target32 = UIMapEditor.<>o__141.<>p__61.Target;
		CallSite <>p__32 = UIMapEditor.<>o__141.<>p__61;
		if (UIMapEditor.<>o__141.<>p__60 == null)
		{
			UIMapEditor.<>o__141.<>p__60 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target31(<>p__31, target32(<>p__32, UIMapEditor.<>o__141.<>p__60.Target(UIMapEditor.<>o__141.<>p__60, obj, "CastMessage"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__63 == null)
			{
				UIMapEditor.<>o__141.<>p__63 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__63.Target(UIMapEditor.<>o__141.<>p__63, obj, "CastMessage", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__65 == null)
		{
			UIMapEditor.<>o__141.<>p__65 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target33 = UIMapEditor.<>o__141.<>p__65.Target;
		CallSite <>p__33 = UIMapEditor.<>o__141.<>p__65;
		if (UIMapEditor.<>o__141.<>p__64 == null)
		{
			UIMapEditor.<>o__141.<>p__64 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target33(<>p__33, UIMapEditor.<>o__141.<>p__64.Target(UIMapEditor.<>o__141.<>p__64, obj, "CastMessage")).Value = this.EditMachineCastMessage.value.Trim();
		if (UIMapEditor.<>o__141.<>p__68 == null)
		{
			UIMapEditor.<>o__141.<>p__68 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target34 = UIMapEditor.<>o__141.<>p__68.Target;
		CallSite <>p__34 = UIMapEditor.<>o__141.<>p__68;
		if (UIMapEditor.<>o__141.<>p__67 == null)
		{
			UIMapEditor.<>o__141.<>p__67 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target35 = UIMapEditor.<>o__141.<>p__67.Target;
		CallSite <>p__35 = UIMapEditor.<>o__141.<>p__67;
		if (UIMapEditor.<>o__141.<>p__66 == null)
		{
			UIMapEditor.<>o__141.<>p__66 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target34(<>p__34, target35(<>p__35, UIMapEditor.<>o__141.<>p__66.Target(UIMapEditor.<>o__141.<>p__66, obj, "CastTime"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__69 == null)
			{
				UIMapEditor.<>o__141.<>p__69 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__69.Target(UIMapEditor.<>o__141.<>p__69, obj, "CastTime", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__71 == null)
		{
			UIMapEditor.<>o__141.<>p__71 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target36 = UIMapEditor.<>o__141.<>p__71.Target;
		CallSite <>p__36 = UIMapEditor.<>o__141.<>p__71;
		if (UIMapEditor.<>o__141.<>p__70 == null)
		{
			UIMapEditor.<>o__141.<>p__70 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target36(<>p__36, UIMapEditor.<>o__141.<>p__70.Target(UIMapEditor.<>o__141.<>p__70, obj, "CastTime")).Value = this.EditMachineCastTime.value.Trim();
		if (UIMapEditor.<>o__141.<>p__74 == null)
		{
			UIMapEditor.<>o__141.<>p__74 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target37 = UIMapEditor.<>o__141.<>p__74.Target;
		CallSite <>p__37 = UIMapEditor.<>o__141.<>p__74;
		if (UIMapEditor.<>o__141.<>p__73 == null)
		{
			UIMapEditor.<>o__141.<>p__73 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target38 = UIMapEditor.<>o__141.<>p__73.Target;
		CallSite <>p__38 = UIMapEditor.<>o__141.<>p__73;
		if (UIMapEditor.<>o__141.<>p__72 == null)
		{
			UIMapEditor.<>o__141.<>p__72 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target37(<>p__37, target38(<>p__38, UIMapEditor.<>o__141.<>p__72.Target(UIMapEditor.<>o__141.<>p__72, obj, "HideCastBar"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__75 == null)
			{
				UIMapEditor.<>o__141.<>p__75 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__75.Target(UIMapEditor.<>o__141.<>p__75, obj, "HideCastBar", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__77 == null)
		{
			UIMapEditor.<>o__141.<>p__77 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target39 = UIMapEditor.<>o__141.<>p__77.Target;
		CallSite <>p__39 = UIMapEditor.<>o__141.<>p__77;
		if (UIMapEditor.<>o__141.<>p__76 == null)
		{
			UIMapEditor.<>o__141.<>p__76 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target39(<>p__39, UIMapEditor.<>o__141.<>p__76.Target(UIMapEditor.<>o__141.<>p__76, obj, "HideCastBar")).Value = this.EditMachineHideCastBarInput.GetCheckValue();
		if (UIMapEditor.<>o__141.<>p__80 == null)
		{
			UIMapEditor.<>o__141.<>p__80 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target40 = UIMapEditor.<>o__141.<>p__80.Target;
		CallSite <>p__40 = UIMapEditor.<>o__141.<>p__80;
		if (UIMapEditor.<>o__141.<>p__79 == null)
		{
			UIMapEditor.<>o__141.<>p__79 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target41 = UIMapEditor.<>o__141.<>p__79.Target;
		CallSite <>p__41 = UIMapEditor.<>o__141.<>p__79;
		if (UIMapEditor.<>o__141.<>p__78 == null)
		{
			UIMapEditor.<>o__141.<>p__78 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target40(<>p__40, target41(<>p__41, UIMapEditor.<>o__141.<>p__78.Target(UIMapEditor.<>o__141.<>p__78, obj, "DismountX"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__81 == null)
			{
				UIMapEditor.<>o__141.<>p__81 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__81.Target(UIMapEditor.<>o__141.<>p__81, obj, "DismountX", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__83 == null)
		{
			UIMapEditor.<>o__141.<>p__83 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target42 = UIMapEditor.<>o__141.<>p__83.Target;
		CallSite <>p__42 = UIMapEditor.<>o__141.<>p__83;
		if (UIMapEditor.<>o__141.<>p__82 == null)
		{
			UIMapEditor.<>o__141.<>p__82 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target42(<>p__42, UIMapEditor.<>o__141.<>p__82.Target(UIMapEditor.<>o__141.<>p__82, obj, "DismountX")).Value = this.EditMachineDismountX.value.Trim();
		if (UIMapEditor.<>o__141.<>p__86 == null)
		{
			UIMapEditor.<>o__141.<>p__86 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target43 = UIMapEditor.<>o__141.<>p__86.Target;
		CallSite <>p__43 = UIMapEditor.<>o__141.<>p__86;
		if (UIMapEditor.<>o__141.<>p__85 == null)
		{
			UIMapEditor.<>o__141.<>p__85 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target44 = UIMapEditor.<>o__141.<>p__85.Target;
		CallSite <>p__44 = UIMapEditor.<>o__141.<>p__85;
		if (UIMapEditor.<>o__141.<>p__84 == null)
		{
			UIMapEditor.<>o__141.<>p__84 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target43(<>p__43, target44(<>p__44, UIMapEditor.<>o__141.<>p__84.Target(UIMapEditor.<>o__141.<>p__84, obj, "DismountY"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__87 == null)
			{
				UIMapEditor.<>o__141.<>p__87 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__87.Target(UIMapEditor.<>o__141.<>p__87, obj, "DismountY", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__89 == null)
		{
			UIMapEditor.<>o__141.<>p__89 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target45 = UIMapEditor.<>o__141.<>p__89.Target;
		CallSite <>p__45 = UIMapEditor.<>o__141.<>p__89;
		if (UIMapEditor.<>o__141.<>p__88 == null)
		{
			UIMapEditor.<>o__141.<>p__88 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target45(<>p__45, UIMapEditor.<>o__141.<>p__88.Target(UIMapEditor.<>o__141.<>p__88, obj, "DismountY")).Value = this.EditMachineDismountY.value.Trim();
		if (UIMapEditor.<>o__141.<>p__92 == null)
		{
			UIMapEditor.<>o__141.<>p__92 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target46 = UIMapEditor.<>o__141.<>p__92.Target;
		CallSite <>p__46 = UIMapEditor.<>o__141.<>p__92;
		if (UIMapEditor.<>o__141.<>p__91 == null)
		{
			UIMapEditor.<>o__141.<>p__91 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target47 = UIMapEditor.<>o__141.<>p__91.Target;
		CallSite <>p__47 = UIMapEditor.<>o__141.<>p__91;
		if (UIMapEditor.<>o__141.<>p__90 == null)
		{
			UIMapEditor.<>o__141.<>p__90 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target46(<>p__46, target47(<>p__47, UIMapEditor.<>o__141.<>p__90.Target(UIMapEditor.<>o__141.<>p__90, obj, "DismountZ"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__93 == null)
			{
				UIMapEditor.<>o__141.<>p__93 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__93.Target(UIMapEditor.<>o__141.<>p__93, obj, "DismountZ", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__95 == null)
		{
			UIMapEditor.<>o__141.<>p__95 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target48 = UIMapEditor.<>o__141.<>p__95.Target;
		CallSite <>p__48 = UIMapEditor.<>o__141.<>p__95;
		if (UIMapEditor.<>o__141.<>p__94 == null)
		{
			UIMapEditor.<>o__141.<>p__94 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target48(<>p__48, UIMapEditor.<>o__141.<>p__94.Target(UIMapEditor.<>o__141.<>p__94, obj, "DismountZ")).Value = this.EditMachineDismountZ.value.Trim();
		if (UIMapEditor.<>o__141.<>p__98 == null)
		{
			UIMapEditor.<>o__141.<>p__98 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target49 = UIMapEditor.<>o__141.<>p__98.Target;
		CallSite <>p__49 = UIMapEditor.<>o__141.<>p__98;
		if (UIMapEditor.<>o__141.<>p__97 == null)
		{
			UIMapEditor.<>o__141.<>p__97 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target50 = UIMapEditor.<>o__141.<>p__97.Target;
		CallSite <>p__50 = UIMapEditor.<>o__141.<>p__97;
		if (UIMapEditor.<>o__141.<>p__96 == null)
		{
			UIMapEditor.<>o__141.<>p__96 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target49(<>p__49, target50(<>p__50, UIMapEditor.<>o__141.<>p__96.Target(UIMapEditor.<>o__141.<>p__96, obj, "DismountRotation"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__99 == null)
			{
				UIMapEditor.<>o__141.<>p__99 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__99.Target(UIMapEditor.<>o__141.<>p__99, obj, "DismountRotation", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__101 == null)
		{
			UIMapEditor.<>o__141.<>p__101 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target51 = UIMapEditor.<>o__141.<>p__101.Target;
		CallSite <>p__51 = UIMapEditor.<>o__141.<>p__101;
		if (UIMapEditor.<>o__141.<>p__100 == null)
		{
			UIMapEditor.<>o__141.<>p__100 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target51(<>p__51, UIMapEditor.<>o__141.<>p__100.Target(UIMapEditor.<>o__141.<>p__100, obj, "DismountRotation")).Value = this.EditMachineDismountRotation.value.Trim();
		if (UIMapEditor.<>o__141.<>p__104 == null)
		{
			UIMapEditor.<>o__141.<>p__104 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target52 = UIMapEditor.<>o__141.<>p__104.Target;
		CallSite <>p__52 = UIMapEditor.<>o__141.<>p__104;
		if (UIMapEditor.<>o__141.<>p__103 == null)
		{
			UIMapEditor.<>o__141.<>p__103 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target53 = UIMapEditor.<>o__141.<>p__103.Target;
		CallSite <>p__53 = UIMapEditor.<>o__141.<>p__103;
		if (UIMapEditor.<>o__141.<>p__102 == null)
		{
			UIMapEditor.<>o__141.<>p__102 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target52(<>p__52, target53(<>p__53, UIMapEditor.<>o__141.<>p__102.Target(UIMapEditor.<>o__141.<>p__102, obj, "State"), null)))
		{
			if (UIMapEditor.<>o__141.<>p__105 == null)
			{
				UIMapEditor.<>o__141.<>p__105 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__141.<>p__105.Target(UIMapEditor.<>o__141.<>p__105, obj, "State", new JValue(""));
		}
		if (UIMapEditor.<>o__141.<>p__107 == null)
		{
			UIMapEditor.<>o__141.<>p__107 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target54 = UIMapEditor.<>o__141.<>p__107.Target;
		CallSite <>p__54 = UIMapEditor.<>o__141.<>p__107;
		if (UIMapEditor.<>o__141.<>p__106 == null)
		{
			UIMapEditor.<>o__141.<>p__106 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target54(<>p__54, UIMapEditor.<>o__141.<>p__106.Target(UIMapEditor.<>o__141.<>p__106, obj, "State")).Value = this.EditMachineStateInput.GetCheckValue();
		if (UIMapEditor.<>o__141.<>p__109 == null)
		{
			UIMapEditor.<>o__141.<>p__109 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target55 = UIMapEditor.<>o__141.<>p__109.Target;
		CallSite <>p__55 = UIMapEditor.<>o__141.<>p__109;
		if (UIMapEditor.<>o__141.<>p__108 == null)
		{
			UIMapEditor.<>o__141.<>p__108 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target55(<>p__55, UIMapEditor.<>o__141.<>p__108.Target(UIMapEditor.<>o__141.<>p__108, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestAddMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.Position.x, this.selectedMapEntityItem.entity.Position.y, this.selectedMapEntityItem.entity.Position.z, this.selectedMapEntityItem.entity.RotationY, 0f, 0f));
		this.HideEM();
	}

	// Token: 0x06002F2A RID: 12074 RVA: 0x00131D24 File Offset: 0x0012FF24
	public static void CreatePlayerSpawnerPlatformGO(GameObject parent, ComMapEntity cmEntity)
	{
		try
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/p_hexagonaltile") as GameObject, parent.transform, true);
			gameObject.layer = 10;
			JObject jobject = JObject.Parse(cmEntity.Data);
			TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
			PlayerSpawn playerSpawn = gameObject.AddComponent<PlayerSpawn>();
			playerSpawn.display = false;
			playerSpawn.ID = (int)jobject["SpawnID"];
			textMesh.transform.SetParent(gameObject.transform);
			textMesh.text = ((int)jobject["SpawnID"]).ToString(CultureInfo.InvariantCulture);
			textMesh.transform.localPosition = new Vector3(0f, -0.03f, 0f);
			textMesh.characterSize = 0.1f;
			textMesh.anchor = TextAnchor.MiddleCenter;
			textMesh.alignment = TextAlignment.Center;
			textMesh.fontStyle = FontStyle.Bold;
			textMesh.fontSize = 30;
			textMesh.color = new Color(0.16f, 0.71f, 0.96f, 1f);
			textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
			textMesh.gameObject.layer = 10;
			gameObject.transform.position = new Vector3(cmEntity.Position.x, cmEntity.Position.y, cmEntity.Position.z);
			gameObject.transform.rotation = Quaternion.Euler(cmEntity.RotationX, cmEntity.RotationY, cmEntity.RotationZ);
			UIMapEditor.go_dict.Add(cmEntity.ID, gameObject);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	// Token: 0x06002F2B RID: 12075 RVA: 0x00131ED8 File Offset: 0x001300D8
	public static IEnumerator LoadEntityAssets(GameObject parent, List<ComMapEntity> mapEntityMachines)
	{
		using (List<ComMapEntity>.Enumerator enumerator = mapEntityMachines.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ComMapEntity cmEntity = enumerator.Current;
				if (cmEntity == null || cmEntity.Bundle == null)
				{
					Debug.LogError("Error loading ComMapEntity!");
				}
				else if (string.IsNullOrEmpty(cmEntity.Bundle.FileName))
				{
					Debug.LogError("Machine bundle filename not set!");
				}
				else
				{
					JObject data = JObject.Parse(cmEntity.Data);
					if (data["AssetName"] == null || ((string)data["AssetName"]).Trim().Length < 1)
					{
						Debug.LogError("ERROR: AssetName cannot be null or empty!");
						yield break;
					}
					UIMapEditor.assetLoader.Get((string)data["AssetName"], cmEntity.Bundle, delegate(GameObject asset)
					{
						UIMapEditor.InitantiateMapEntity(asset, parent, cmEntity, data);
					}, true);
				}
			}
			goto IL_170;
		}
		IL_159:
		yield return null;
		IL_170:
		if (UIMapEditor.assetLoader.IsFinished)
		{
			yield break;
		}
		goto IL_159;
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x00131EF0 File Offset: 0x001300F0
	private static void InitantiateMapEntity(GameObject entity, GameObject parent, ComMapEntity cmEntity, JObject data)
	{
		if (entity == null)
		{
			Debug.LogError("LoadEntityAsset error! entity was null");
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(entity, parent.transform);
		gameObject.transform.localPosition = Vector3.zero;
		MapEntityTypes type = cmEntity.Type;
		if (type != MapEntityTypes.TransferPad)
		{
			if (type == MapEntityTypes.Machine)
			{
				UIMapEditor.ConfigureMachineAsset(gameObject, data, cmEntity);
			}
		}
		else
		{
			UIMapEditor.ConfigureTransferPadAsset(gameObject, data, cmEntity);
		}
		if (!UIMapEditor.go_dict.ContainsKey(cmEntity.ID))
		{
			UIMapEditor.go_dict.Add(cmEntity.ID, gameObject);
		}
		else
		{
			Debug.LogError("ATTEMPTING TO LOAD THE SAME ENTITY ID TWICE");
		}
		if (UIMapEditor.Instance != null)
		{
			UIMapEditor.Instance.BuildDetailsScreen();
		}
	}

	// Token: 0x06002F2D RID: 12077 RVA: 0x00131F97 File Offset: 0x00130197
	public static IEnumerator LoadEntityAsset(GameObject parent, ComMapEntity cmEntity)
	{
		yield return UIMapEditor.LoadEntityAssets(parent, new List<ComMapEntity>
		{
			cmEntity
		});
		if (cmEntity.Type == MapEntityTypes.Machine)
		{
			JObject jobject = JObject.Parse(cmEntity.Data);
			BaseMachine machine = BaseMachine.GetMachineByID((int)jobject["UniqueID"]);
			if (machine != null)
			{
				machine.Init(Game.Instance.ComMachines.FirstOrDefault((ComMachine x) => x.ID == machine.ID));
			}
		}
		yield break;
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x00131FB0 File Offset: 0x001301B0
	private static void ConfigureTransferPadAsset(GameObject transferPadGameObject, JObject data, ComMapEntity cmEntity)
	{
		transferPadGameObject.transform.localScale = new Vector3((float)data["ScaleX"], (float)data["ScaleY"], (float)data["ScaleZ"]);
		TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
		CTATransferMap componentInChildren = transferPadGameObject.GetComponentInChildren<CTATransferMap>();
		if (componentInChildren != null)
		{
			componentInChildren.UniqueID = (string)data["UniqueID"];
			componentInChildren.MapID = (int)data["AreaID"];
			componentInChildren.CellID = (int)data["CellID"];
			componentInChildren.SpawnID = (int)data["SpawnID"];
			componentInChildren.ShowConfirmation = (bool)data["ShowConfirmation"];
		}
		TransferPadControl componentInChildren2 = transferPadGameObject.GetComponentInChildren<TransferPadControl>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.UniqueID = (string)data["UniqueID"];
			componentInChildren2.AreaID = (int)data["AreaID"];
			componentInChildren2.CellID = (int)data["CellID"];
			componentInChildren2.SpawnID = (int)data["SpawnID"];
			componentInChildren2.setKillAllMonsters(data["KillAllMonsters"] != null && (bool)data["KillAllMonsters"]);
		}
		textMesh.transform.SetParent(transferPadGameObject.transform);
		textMesh.text = "Transfer Pad (" + cmEntity.ID.ToString(CultureInfo.InvariantCulture) + ")";
		textMesh.transform.localPosition = new Vector3(0f, 2f, 0f);
		textMesh.characterSize = 0.1f;
		textMesh.anchor = TextAnchor.MiddleCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 40;
		textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
		textMesh.gameObject.layer = 10;
		transferPadGameObject.transform.position = new Vector3(cmEntity.Position.x, cmEntity.Position.y, cmEntity.Position.z);
		transferPadGameObject.transform.rotation = Quaternion.Euler(cmEntity.RotationX, cmEntity.RotationY, cmEntity.RotationZ);
	}

	// Token: 0x06002F2F RID: 12079 RVA: 0x00132208 File Offset: 0x00130408
	private static void ConfigureMachineAsset(GameObject machineGameObject, JObject data, ComMapEntity cmEntity)
	{
		string text = ((string)data["machineType"]).Replace(" ", "");
		if (text == "Asset")
		{
			machineGameObject.name = "Asset - " + ((int)data["MachineID"]).ToString();
			machineGameObject.transform.localScale = new Vector3((float)data["ScaleX"], (float)data["ScaleY"], (float)data["ScaleZ"]);
			machineGameObject.transform.position = new Vector3(cmEntity.Position.x, cmEntity.Position.y, cmEntity.Position.z);
			machineGameObject.transform.rotation = Quaternion.Euler(cmEntity.RotationX, cmEntity.RotationY, cmEntity.RotationZ);
			if (!MachineGenCollider.DisablesAsset(data) && !UIMapEditor.HasVisibleRenderer(machineGameObject))
			{
				UIMapEditor.AddAssetColliderVisualizers(machineGameObject);
			}
			MachineGenCollider.Apply(machineGameObject, data, null);
			return;
		}
		machineGameObject.name = "Machine (" + text + ") - " + ((int)data["MachineID"]).ToString();
		BaseMachine baseMachine = null;
		SphereCollider sphereCollider = null;
		BoxCollider boxCollider = null;
		CapsuleCollider capsuleCollider = null;
		MeshCollider meshCollider = null;
		Type type = Type.GetType(text);
		if (typeof(BaseMachine).IsAssignableFrom(type))
		{
			baseMachine = (BaseMachine)machineGameObject.AddComponent(type);
			if (baseMachine is CollideMachine || baseMachine is ClickMachine)
			{
				sphereCollider = baseMachine.gameObject.GetComponent<SphereCollider>();
				boxCollider = baseMachine.gameObject.GetComponent<BoxCollider>();
				capsuleCollider = baseMachine.gameObject.GetComponent<CapsuleCollider>();
				meshCollider = baseMachine.gameObject.GetComponent<MeshCollider>();
			}
		}
		if (baseMachine == null)
		{
			return;
		}
		baseMachine.ID = (int)data["UniqueID"];
		baseMachine.MachineID = (int)data["MachineID"];
		baseMachine.RespawnTime = (int)data["respawnTime"];
		baseMachine.CombatBlocked = (bool)data["combatBlocked"];
		baseMachine.ChangeState = (bool)data["changeState"];
		baseMachine.Distance = ((data["Distance"] != null) ? ((float)data["Distance"]) : 7f);
		InteractiveMachine interactiveMachine = baseMachine as InteractiveMachine;
		if (interactiveMachine != null)
		{
			interactiveMachine.useDatabaseRecord = true;
			interactiveMachine.LoadDBData(data.GetValue("actions").ToString(), data.GetValue("ctaActions").ToString(), data.GetValue("requirements").ToString());
			baseMachine.RegisterRequirementListeners();
			if (data["toggleMode"] != null && ((string)data["toggleMode"]).Equals("Object Switch"))
			{
				MachineActiveGameObjectSwitch machineActiveGameObjectSwitch = machineGameObject.AddComponent<MachineActiveGameObjectSwitch>();
				machineActiveGameObjectSwitch.InteractiveObject = baseMachine;
				Transform transform = baseMachine.transform.Find("Inactive");
				if (transform != null)
				{
					machineActiveGameObjectSwitch.GameObjectToShowWhenMachineIsInactive = transform.gameObject;
				}
				Transform transform2 = baseMachine.transform.Find("Active");
				if (transform2 != null)
				{
					machineActiveGameObjectSwitch.GameObjectToShowWhenMachineIsActive = transform2.gameObject;
				}
			}
			else
			{
				machineGameObject.AddComponent<MachineActiveRenderersAndCollidersActive>().InteractiveObject = baseMachine;
			}
			CollideMachine collideMachine = baseMachine as CollideMachine;
			if (collideMachine != null)
			{
				collideMachine.isDb = true;
				CollideTriggerMachine collideTriggerMachine = baseMachine as CollideTriggerMachine;
				if (collideTriggerMachine != null)
				{
					baseMachine.gameObject.layer = 10;
					Collider component = baseMachine.gameObject.GetComponent<Collider>();
					if (component != null && !MachineGenCollider.ReplacesTriggerVolume(data))
					{
						component.isTrigger = true;
					}
					if (data["collisionMode"] != null)
					{
						Enum.TryParse<CollisionMode>((string)data["collisionMode"], out collideTriggerMachine.collisionMode);
					}
					PressureMachine pressureMachine = baseMachine as PressureMachine;
					if (pressureMachine != null)
					{
						string jsonExitCTActions = (data["exitCTActions"] == null) ? null : data.GetValue("exitCTActions").ToString();
						string jsonExitActions = (data["exitActions"] == null) ? null : data.GetValue("exitActions").ToString();
						string jsonStayCTActions = (data["stayCTActions"] == null) ? null : data.GetValue("stayCTActions").ToString();
						string jsonStayActions = (data["stayActions"] == null) ? null : data.GetValue("stayActions").ToString();
						pressureMachine.exitActions = new List<MachineAction>();
						pressureMachine.exitCTActions = new List<ClientTriggerAction>();
						pressureMachine.stayActions = new List<MachineAction>();
						pressureMachine.stayCTActions = new List<ClientTriggerAction>();
						pressureMachine.LoadExitAndStayActionDBData(jsonExitActions, jsonExitCTActions, jsonStayActions, jsonStayCTActions);
					}
				}
			}
			else if (baseMachine is ClickMachine)
			{
				baseMachine.gameObject.layer = 13;
				try
				{
					if (data["CastAnimation"] != null)
					{
						string[] array = ((string)data["CastAnimation"]).Split(',', StringSplitOptions.None);
						((ClickMachine)baseMachine).CastAnimation = array[UnityEngine.Random.Range(0, array.Length)];
						((ClickMachine)baseMachine).CastAnimations = array.ToList<string>();
					}
					if (data["CastMessage"] != null)
					{
						((ClickMachine)baseMachine).CastMessage = (string)data["CastMessage"];
					}
					float castTime;
					if (data["CastTime"] != null && float.TryParse((string)data["CastTime"], out castTime))
					{
						((ClickMachine)baseMachine).CastTime = castTime;
					}
					if (data["HideCastBar"] != null)
					{
						((ClickMachine)baseMachine).HideCastBar = (bool)data["HideCastBar"];
					}
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.ToString());
				}
				if (baseMachine is OwnerMachine)
				{
					MachineStateGOActive[] componentsInChildren = baseMachine.gameObject.GetComponentsInChildren<MachineStateGOActive>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						componentsInChildren[i].InteractiveObject = baseMachine;
					}
					if (data["DismountX"] != null && data["DismountY"] != null && data["DismountZ"] != null && data["DismountRotation"] != null)
					{
						GameObject gameObject = new GameObject();
						gameObject.transform.parent = baseMachine.transform.parent;
						gameObject.transform.position = new Vector3((float)data["DismountX"], (float)data["DismountY"], (float)data["DismountZ"]);
						gameObject.transform.rotation = Quaternion.Euler(0f, (float)data["DismountRotation"], 0f);
						((OwnerMachine)baseMachine).DisownPosition = gameObject.transform;
					}
					GameObject gameObject2 = new GameObject();
					gameObject2.transform.parent = baseMachine.transform;
					gameObject2.transform.position = baseMachine.transform.position + new Vector3(0f, -0.681f, 0f);
					gameObject2.transform.rotation = baseMachine.transform.rotation;
					((OwnerMachine)baseMachine).OwnPosition = gameObject2.transform;
				}
				ResourceMachine resourceMachine = baseMachine as ResourceMachine;
				if (resourceMachine != null)
				{
					TradeSkillType tradeSkillType;
					if (Enum.TryParse<TradeSkillType>((string)data["TradeSkillType"], out tradeSkillType))
					{
						resourceMachine.tradeSkillType = tradeSkillType;
					}
					EquipItemSlot equipItemSlot;
					if (Enum.TryParse<EquipItemSlot>((string)data["ResourceMachineEquipItemSlot"], out equipItemSlot))
					{
						resourceMachine.equipItemSlot = equipItemSlot;
					}
					ItemType itemType;
					if (Enum.TryParse<ItemType>((string)data["ResourceMachineItemType"], out itemType))
					{
						resourceMachine.itemType = itemType;
					}
					if (data["ResourceMachineRandomizeY"] != null)
					{
						resourceMachine.randomizeRotationY = (bool)data["ResourceMachineRandomizeY"];
					}
					if (data["ResourceMachinePower"] != null)
					{
						resourceMachine.power = (int)data["ResourceMachinePower"];
					}
					if (data["ResourceMachineTradeSkillLevel"] != null)
					{
						resourceMachine.tradeSkillLevel = (int)data["ResourceMachineTradeSkillLevel"];
					}
					if (data["ResourceMachineNodeID"] != null)
					{
						resourceMachine.nodeID = (int)data["ResourceMachineNodeID"];
					}
				}
			}
			baseMachine.Animation = (string)data["Animation"];
			baseMachine.SfxTrigger = (string)data["SFX"];
		}
		CountingMachine countingMachine = baseMachine as CountingMachine;
		if (countingMachine != null)
		{
			baseMachine.gameObject.layer = 13;
			int maxCount;
			if (data["CountMax"] != null && int.TryParse(data["CountMax"].ToString(), out maxCount))
			{
				countingMachine.maxCount = maxCount;
			}
			countingMachine.countText = ((data["CountText"] != null) ? ((string)data["CountText"]) : "");
			bool hideAtZero;
			if (data["CountHideAtZero"] != null && bool.TryParse(data["CountHideAtZero"].ToString(), out hideAtZero))
			{
				countingMachine.hideAtZero = hideAtZero;
			}
			bool alwaysShowText;
			if (data["CountAlwaysShowText"] != null && bool.TryParse(data["CountAlwaysShowText"].ToString(), out alwaysShowText))
			{
				countingMachine.alwaysShowText = alwaysShowText;
			}
		}
		machineGameObject.transform.localScale = new Vector3((float)data["ScaleX"], (float)data["ScaleY"], (float)data["ScaleZ"]);
		machineGameObject.transform.position = new Vector3(cmEntity.Position.x, cmEntity.Position.y, cmEntity.Position.z);
		machineGameObject.transform.rotation = Quaternion.Euler(cmEntity.RotationX, cmEntity.RotationY, cmEntity.RotationZ);
		MachineGenCollider.Apply(machineGameObject, data, baseMachine);
		baseMachine.AddMachineToMap();
		TextMesh textMesh = new GameObject("ID Label").AddComponent<TextMesh>();
		textMesh.transform.SetParent(machineGameObject.transform);
		textMesh.text = (string)data["MachineID"];
		textMesh.transform.localPosition = new Vector3(0f, -0.03f, 0f);
		textMesh.characterSize = 0.1f;
		textMesh.anchor = TextAnchor.MiddleCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 30;
		textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
		textMesh.gameObject.layer = 10;
		MachineRequirementsLabel.Attach(baseMachine, machineGameObject);
		bool flag = MachineGenCollider.DisablesAsset(data);
		GameObject gameObject3 = null;
		if (sphereCollider != null && !flag)
		{
			gameObject3 = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/p_temp_machine_visualizer") as GameObject, machineGameObject.transform, true);
			gameObject3.transform.localScale = Vector3.one * sphereCollider.radius * 2f;
		}
		if (boxCollider != null && !flag)
		{
			gameObject3 = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/p_temp_machine_visualizer_box") as GameObject, machineGameObject.transform, true);
			gameObject3.transform.localScale = boxCollider.size;
		}
		if (capsuleCollider != null && !flag)
		{
			gameObject3 = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/p_temp_machine_visualizer_capsule") as GameObject, machineGameObject.transform, true);
			gameObject3.transform.localScale = new Vector3(capsuleCollider.radius * 2f, capsuleCollider.height / 2f, capsuleCollider.radius * 2f);
		}
		if (meshCollider != null && !flag)
		{
			gameObject3 = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/MapEditor/p_temp_machine_visualizer_mesh") as GameObject, machineGameObject.transform, true);
			gameObject3.GetComponent<MeshFilter>().mesh = meshCollider.sharedMesh;
			gameObject3.transform.localScale = Vector3.one;
		}
		if (gameObject3 != null)
		{
			gameObject3.transform.localPosition = Vector3.zero;
			gameObject3.transform.localRotation = Quaternion.identity;
			gameObject3.layer = 10;
		}
		if (gameObject3 != null && gameObject3.GetComponent<MeshRenderer>() != null)
		{
			if (baseMachine is OwnerMachine || baseMachine is PressureMachine || baseMachine is ResourceMachine)
			{
				gameObject3.GetComponent<MeshRenderer>().material = (Material)Resources.Load("UIElements/MapEditor/temp_machine_visualizer-Other");
				return;
			}
			if (baseMachine is CollideMachine)
			{
				gameObject3.GetComponent<MeshRenderer>().material = (Material)Resources.Load("UIElements/MapEditor/temp_machine_visualizer-Collide");
			}
		}
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x00132E88 File Offset: 0x00131088
	private static void AddAssetColliderVisualizers(GameObject root)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Collider collider in root.GetComponentsInChildren<Collider>(true))
		{
			if (!(collider == null) && collider.gameObject.layer != 10 && !collider.gameObject.name.StartsWith("GenCollider"))
			{
				Quaternion quaternion = Quaternion.identity;
				Mesh mesh = null;
				BoxCollider boxCollider = collider as BoxCollider;
				string text;
				Vector3 vector;
				Vector3 vector2;
				if (boxCollider != null)
				{
					text = "p_temp_machine_visualizer_box";
					vector = boxCollider.center;
					vector2 = boxCollider.size;
				}
				else
				{
					SphereCollider sphereCollider = collider as SphereCollider;
					if (sphereCollider != null)
					{
						text = "p_temp_machine_visualizer";
						vector = sphereCollider.center;
						vector2 = Vector3.one * sphereCollider.radius * 2f;
					}
					else
					{
						CapsuleCollider capsuleCollider = collider as CapsuleCollider;
						if (capsuleCollider != null)
						{
							text = "p_temp_machine_visualizer_capsule";
							vector = capsuleCollider.center;
							vector2 = new Vector3(capsuleCollider.radius * 2f, capsuleCollider.height / 2f, capsuleCollider.radius * 2f);
							if (capsuleCollider.direction == 0)
							{
								quaternion = Quaternion.Euler(0f, 0f, 90f);
							}
							else if (capsuleCollider.direction == 2)
							{
								quaternion = Quaternion.Euler(90f, 0f, 0f);
							}
						}
						else
						{
							MeshCollider meshCollider = collider as MeshCollider;
							if (meshCollider == null || !(meshCollider.sharedMesh != null))
							{
								goto IL_2FF;
							}
							text = "p_temp_machine_visualizer_mesh";
							vector = Vector3.zero;
							vector2 = Vector3.one;
							mesh = meshCollider.sharedMesh;
						}
					}
				}
				Transform transform = collider.transform;
				Quaternion rotation = transform.rotation * quaternion;
				string item = string.Concat(new string[]
				{
					text,
					"|",
					(mesh != null) ? mesh.GetInstanceID().ToString(CultureInfo.InvariantCulture) : "",
					"|",
					UIMapEditor.VisKey(transform.TransformPoint(vector)),
					"|",
					UIMapEditor.VisKey(Vector3.Scale(vector2, transform.lossyScale)),
					"|",
					UIMapEditor.VisKey(rotation * Vector3.forward),
					"|",
					UIMapEditor.VisKey(rotation * Vector3.up)
				});
				if (hashSet.Add(item))
				{
					GameObject gameObject = Resources.Load("UIElements/MapEditor/" + text) as GameObject;
					if (!(gameObject == null))
					{
						GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, transform, false);
						gameObject2.name = "AssetCollider_Vis";
						gameObject2.transform.localPosition = vector;
						gameObject2.transform.localRotation = quaternion;
						gameObject2.transform.localScale = vector2;
						gameObject2.layer = 10;
						if (mesh != null)
						{
							MeshFilter component = gameObject2.GetComponent<MeshFilter>();
							if (component != null)
							{
								component.mesh = mesh;
							}
						}
					}
				}
			}
			IL_2FF:;
		}
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x001331A4 File Offset: 0x001313A4
	private static bool HasVisibleRenderer(GameObject root)
	{
		foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer != null && renderer.gameObject.layer != 10)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002F32 RID: 12082 RVA: 0x001331E8 File Offset: 0x001313E8
	private static string VisKey(Vector3 v)
	{
		return string.Concat(new string[]
		{
			v.x.ToString("F3", CultureInfo.InvariantCulture),
			",",
			v.y.ToString("F3", CultureInfo.InvariantCulture),
			",",
			v.z.ToString("F3", CultureInfo.InvariantCulture)
		});
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x0013325B File Offset: 0x0013145B
	public static void Clear()
	{
		UIMapEditor.assetLoader.DisposeAll();
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x00133268 File Offset: 0x00131468
	public void RefreshMachineLabels()
	{
		foreach (KeyValuePair<int, GameObject> keyValuePair in UIMapEditor.go_dict)
		{
			Transform transform = keyValuePair.Value.transform.Find("ID Label");
			if (transform != null)
			{
				transform.SetParent(null);
				transform.localScale = Vector3.one;
				transform.SetParent(keyValuePair.Value.transform);
			}
		}
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x001332F8 File Offset: 0x001314F8
	public static void DeleteGO(int ID)
	{
		if (UIMapEditor.go_dict.ContainsKey(ID))
		{
			UIMapEditor.go_dict[ID].SetActive(false);
			Util.SafeDestroy(UIMapEditor.go_dict[ID]);
			UIMapEditor.go_dict.Remove(ID);
		}
	}

	// Token: 0x06002F36 RID: 12086 RVA: 0x00133334 File Offset: 0x00131534
	public void ClearEmptyTextEntry()
	{
		UIButton.current.transform.parent.GetComponent<UIInput>().value = "";
	}

	// Token: 0x06002F37 RID: 12087 RVA: 0x00133354 File Offset: 0x00131554
	public void AddMachine()
	{
		if (this.NewMachineChosenAssetName == null || this.NewMachineChosenAssetName.Trim().Length < 1 || this.NewMachineAssetBundleIdInput.value == null || this.NewMachineAssetBundleIdInput.value.Trim().Length < 1)
		{
			Debug.LogError("ERROR: Asset Name cannot be empty!");
			return;
		}
		Player me = Entities.Instance.me;
		float x = me.position.x;
		float y = me.position.y;
		float z = me.position.z;
		int num = ((int)Math.Round((double)me.rotation.eulerAngles.y, 1) + 180) % 360;
		int num2 = UnityEngine.Random.Range(1073741823, int.MaxValue);
		UIMapEditor.retainer["UniqueID"] = num2.ToString(CultureInfo.InvariantCulture);
		AEC.getInstance().sendRequest(new RequestAddMapEntity(MapEntityTypes.Machine, string.Concat(new string[]
		{
			"{\"AreaID\":",
			Game.CurrentAreaID.ToString(CultureInfo.InvariantCulture),
			", \"MachineID\":",
			UIMapEditor.nextMachineId.ToString(CultureInfo.InvariantCulture),
			", \"MachineName\":\"",
			this.NewMachineNameInput.value,
			"\", \"UniqueID\":",
			num2.ToString(CultureInfo.InvariantCulture),
			", \"AssetName\":\"",
			this.NewMachineChosenAssetName,
			"\",\"AssetBundle\":",
			this.NewMachineAssetBundleIdInput.value,
			", \"combatBlocked\":false,\"changeState\":false, \"respawnTime\":20, \"machineType\":\"",
			this.NewMachineTypeDropDownList.value.Replace(" ", ""),
			"\",\"ScaleX\":",
			this.NewMachineScaleX.value,
			",\"ScaleY\":",
			this.NewMachineScaleY.value,
			",\"ScaleZ\":",
			this.NewMachineScaleZ.value,
			", \"Distance\":7, \"toggleMode\":\"Visibility\", \"collisionMode\":\"Enter\", \"CastAnimation\":\"\", \"CastMessage\":\"\", \"CastTime\":0, \"HideCastBar\":false, \"Animation\":",
			this.NewMachineTypeDropDownList.value.Equals("Owner Machine") ? "\"Seated\"" : "\"\"",
			", \"DismountX\":",
			me.position.x.ToString(CultureInfo.InvariantCulture),
			", \"DismountY\":",
			me.position.y.ToString(CultureInfo.InvariantCulture),
			", \"DismountZ\":",
			me.position.z.ToString(CultureInfo.InvariantCulture),
			", \"DismountRotation\":",
			me.rotation.eulerAngles.y.ToString(CultureInfo.InvariantCulture),
			", \"requirements\": [], \"actions\": [], \"ctaActions\": [] }"
		}), x, y, z, (float)num, 0f, 0f));
		this.MachineAdderWindow.SetActive(false);
	}

	// Token: 0x06002F38 RID: 12088 RVA: 0x00133630 File Offset: 0x00131830
	public void ShowAddTransferPadWindow()
	{
		if (UIMapEditor.retainer.ContainsKey("AssetBundle"))
		{
			this.TPA_AssetBundle.value = UIMapEditor.retainer["AssetBundle"];
			this.TPA_AssetName.value = UIMapEditor.retainer["AssetName"];
			this.TPA_SpawnID.value = UIMapEditor.retainer["SpawnID"];
			this.TPA_AreaID.value = UIMapEditor.retainer["AreaID"];
			this.TPA_CellID.value = UIMapEditor.retainer["CellID"];
			this.TPA_ShowConfirmation.value = bool.Parse(UIMapEditor.retainer["ShowConfirmation"]);
			this.TPA_ScaleX.value = UIMapEditor.retainer["ScaleX"];
			this.TPA_ScaleY.value = UIMapEditor.retainer["ScaleY"];
			this.TPA_ScaleZ.value = UIMapEditor.retainer["ScaleZ"];
		}
		this.TransferPadAdderWindow.SetActive(true);
	}

	// Token: 0x06002F39 RID: 12089 RVA: 0x0013374C File Offset: 0x0013194C
	public void ShowMachineAdder()
	{
		this.HideEM();
		this.resetMachineTypeDropdowns();
		this.NewMachineAssetDropDownList.Clear();
		this.NewMachineTypeDropDownList.value = this.NewMachineTypeDropDownList.items[0];
		this.MachineAdderWindow.SetActive(true);
		this.NewMachineAssetBundleIdInput.value = "";
		this.NewMachineFavoriteAssetDropDownList.items = new List<string>
		{
			"Favorite Assets"
		};
		this.NewMachineFavoriteAssetDropDownList.items.AddRange((from x in this.favoriteMapAssets
		select x.PrefabName).ToList<string>());
		this.NewMachineFavoriteAssetDropDownList.SetToIndex(0, true);
	}

	// Token: 0x06002F3A RID: 12090 RVA: 0x0013380F File Offset: 0x00131A0F
	public void OpenAssetBundlesInAdmin()
	{
		Application.OpenURL("https://admin.aq3d.com/content/MapAssets/");
	}

	// Token: 0x06002F3B RID: 12091 RVA: 0x0013381C File Offset: 0x00131A1C
	public void OnAssetBundleIdChanged()
	{
		int assetBundleID = 0;
		this.NewMachineAssetDropDownList.items = new List<string>
		{
			""
		};
		this.NewMachineAssetDropDownList.SetToIndex(0, true);
		this.EditMachineAssetDropDownList.items = new List<string>
		{
			""
		};
		this.EditMachineAssetDropDownList.SetToIndex(0, true);
		if (int.TryParse(this.NewMachineAssetBundleIdInput.value.Trim(), out assetBundleID))
		{
			AEC.getInstance().sendRequest(new RequestMapAssets(assetBundleID));
		}
	}

	// Token: 0x06002F3C RID: 12092 RVA: 0x001338A4 File Offset: 0x00131AA4
	public void OnEditAssetBundleIdChanged()
	{
		int assetBundleID = 0;
		this.NewMachineAssetDropDownList.items = new List<string>
		{
			""
		};
		this.NewMachineAssetDropDownList.SetToIndex(0, true);
		this.EditMachineAssetDropDownList.items = new List<string>
		{
			""
		};
		this.EditMachineAssetDropDownList.SetToIndex(0, true);
		if (int.TryParse(this.AssetBundleInput.textField.value.Trim(), out assetBundleID))
		{
			AEC.getInstance().sendRequest(new RequestMapAssets(assetBundleID));
		}
	}

	// Token: 0x06002F3D RID: 12093 RVA: 0x00133934 File Offset: 0x00131B34
	public void SetMapAssetChoices(List<MapAsset> mapAssets)
	{
		this.NewMachineAssetDropDownList.items = new List<string>
		{
			"Choose Asset"
		};
		this.NewMachineAssetDropDownList.items.AddRange((from x in mapAssets
		select x.PrefabName).ToList<string>());
		this.EditMachineListFromLoad.Clear();
		this.EditMachineListFromLoad.AddRange(this.NewMachineAssetDropDownList.items);
		this.RefreshEditMachineAssetList();
		if (this.NewMachineAssetDropDownList.items.Contains(this.NewMachineChosenAssetName))
		{
			this.NewMachineAssetDropDownList.value = this.NewMachineChosenAssetName;
		}
		else
		{
			this.NewMachineAssetDropDownList.SetToIndex(0, true);
		}
		this.EditMachineAssetDropDownList.items = new List<string>
		{
			"Choose Asset"
		};
		if (!string.IsNullOrEmpty(this.assetSearchText))
		{
			this.EditMachineAssetDropDownList.items.AddRange((from x in mapAssets
			select x.PrefabName into y
			where y.ToLower().Contains(this.assetSearchText.ToLower())
			select y).ToList<string>());
		}
		else
		{
			this.EditMachineAssetDropDownList.items.AddRange((from x in mapAssets
			select x.PrefabName).ToList<string>());
		}
		base.StartCoroutine(this.WaitThenUpdateEditMachineAssetName());
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x00133AB4 File Offset: 0x00131CB4
	public void UpdateEditMachineAssetDropDownListViaSearch()
	{
		if (!string.IsNullOrEmpty(this.assetSearchText))
		{
			List<string> list = new List<string>();
			list.AddRange(this.EditMachineListFromLoad);
			this.EditMachineAssetDropDownList.Clear();
			this.EditMachineAssetDropDownList.AddItem(list[0]);
			this.EditMachineAssetDropDownList.items.AddRange(from x in list
			where x.ToLower().Contains(this.assetSearchText.ToLower())
			select x);
			return;
		}
		this.EditMachineAssetDropDownList.Clear();
		this.EditMachineAssetDropDownList.items.AddRange(this.EditMachineListFromLoad);
	}

	// Token: 0x06002F3F RID: 12095 RVA: 0x00133B41 File Offset: 0x00131D41
	public void SetMapAssetFavorites(List<MapAsset> mapAssets)
	{
		this.favoriteMapAssets = new List<MapAsset>();
		this.favoriteMapAssets.AddRange(mapAssets);
	}

	// Token: 0x06002F40 RID: 12096 RVA: 0x00133B5A File Offset: 0x00131D5A
	private IEnumerator WaitThenUpdateEditMachineAssetName()
	{
		yield return new WaitForSeconds(0.1f);
		if (this.EditMachineAssetDropDownList.items.Contains(this.EditMachineChosenAssetName))
		{
			this.EditMachineAssetDropDownList.value = this.EditMachineChosenAssetName;
		}
		else
		{
			this.EditMachineAssetDropDownList.SetToIndex(0, true);
		}
		yield break;
	}

	// Token: 0x06002F41 RID: 12097 RVA: 0x00133B69 File Offset: 0x00131D69
	public void NewMachineMapAssetChosen()
	{
		if (this.NewMachineAssetDropDownList.CurrentIndex() > 0 && this.NewMachineAssetDropDownList.value.Trim().Length > 0)
		{
			this.NewMachineChosenAssetName = this.NewMachineAssetDropDownList.value;
		}
	}

	// Token: 0x06002F42 RID: 12098 RVA: 0x00133BA2 File Offset: 0x00131DA2
	public void EditMachineMapAssetChosen()
	{
		if (this.EditMachineAssetDropDownList.CurrentIndex() > 0 && this.EditMachineAssetDropDownList.value.Trim().Length > 0)
		{
			this.EditMachineChosenAssetName = this.EditMachineAssetDropDownList.value;
		}
	}

	// Token: 0x06002F43 RID: 12099 RVA: 0x00133BDC File Offset: 0x00131DDC
	public void NewMachineFavoriteMapAssetChosen()
	{
		try
		{
			if (this.NewMachineFavoriteAssetDropDownList.CurrentIndex() > 0 && this.NewMachineFavoriteAssetDropDownList.value.Trim().Length > 0)
			{
				MapAsset mapAsset = this.favoriteMapAssets.FirstOrDefault((MapAsset x) => x.PrefabName == this.NewMachineFavoriteAssetDropDownList.value);
				this.NewMachineAssetBundleIdInput.value = mapAsset.AssetBundleID.ToString(CultureInfo.InvariantCulture);
				this.NewMachineChosenAssetName = mapAsset.PrefabName;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("ERROR CHOOSING FAVORITE MAP ASSET: " + ex.ToString());
		}
	}

	// Token: 0x06002F44 RID: 12100 RVA: 0x00133C78 File Offset: 0x00131E78
	public void EditMachineFavoriteMapAssetChosen()
	{
		if (this.EditMachineFavoriteAssetDropDownList.CurrentIndex() > 0 && this.EditMachineFavoriteAssetDropDownList.value.Trim().Length > 0)
		{
			MapAsset mapAsset = this.favoriteMapAssets.FirstOrDefault((MapAsset x) => x.PrefabName == this.EditMachineFavoriteAssetDropDownList.value);
			this.AssetBundleInput.textField.value = mapAsset.AssetBundleID.ToString(CultureInfo.InvariantCulture);
			this.EditMachineChosenAssetName = mapAsset.PrefabName;
		}
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00133CEF File Offset: 0x00131EEF
	public void HideATP()
	{
		this.TransferPadAdderWindow.SetActive(false);
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x00133CFD File Offset: 0x00131EFD
	public void HideMachineAdderWindow()
	{
		this.MachineAdderWindow.SetActive(false);
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x00133D0B File Offset: 0x00131F0B
	public void GotoSpawnEditor()
	{
		this.Close();
		UINPCEditor.Toggle();
	}

	// Token: 0x06002F48 RID: 12104 RVA: 0x00133D18 File Offset: 0x00131F18
	public void ShowEditPlayerSpawner()
	{
		this.PSEditor.SetActive(true);
	}

	// Token: 0x06002F49 RID: 12105 RVA: 0x00133D26 File Offset: 0x00131F26
	public void HideEditPlayerSpawner()
	{
		this.PSEditor.SetActive(false);
	}

	// Token: 0x06002F4A RID: 12106 RVA: 0x00133D34 File Offset: 0x00131F34
	public void ShowMachineEditor()
	{
		this.MEditor.SetActive(true);
		JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		this.EditMachineFavoriteAssetDropDownList.items = new List<string>
		{
			"Favorite Assets"
		};
		this.EditMachineFavoriteAssetDropDownList.items.AddRange((from x in this.favoriteMapAssets
		select x.PrefabName).ToList<string>());
		this.EditMachineFavoriteAssetDropDownList.SetToIndex(0, true);
		this.ShowDetailsPage();
	}

	// Token: 0x06002F4B RID: 12107 RVA: 0x00133DD0 File Offset: 0x00131FD0
	private void HideMachineEditorPages()
	{
		this.DetailsTabHighlight.SetActive(false);
		this.RequirementsTabHighlight.SetActive(false);
		this.ActionsTabHighlight.SetActive(false);
		this.ResourceMachinePropertiesWindow.SetActive(false);
		this.DetailsScreen.SetActive(false);
		this.AddNewRequirementScreen.SetActive(false);
		this.CurrentActionsScreenV2.SetActive(false);
		this.AddActionsScreen.SetActive(false);
		this.CurrentRequirementsScreenV2.SetActive(false);
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x00133E49 File Offset: 0x00132049
	public void ShowCurrentRequirementsPage()
	{
		this.HideMachineEditorPages();
		this.RequirementsTabHighlight.SetActive(true);
		this.CurrentRequirementsScreenV2.SetActive(true);
		this.RefreshRequirements();
	}

	// Token: 0x06002F4D RID: 12109 RVA: 0x00133E6F File Offset: 0x0013206F
	public void ShowDetailsPage()
	{
		this.HideMachineEditorPages();
		this.DetailsTabHighlight.SetActive(true);
		this.DetailsScreen.SetActive(true);
	}

	// Token: 0x06002F4E RID: 12110 RVA: 0x00133E8F File Offset: 0x0013208F
	public void ShowActionsPage()
	{
		this.HideMachineEditorPages();
		this.ActionsTabHighlight.SetActive(true);
		this.CurrentActionsScreenV2.SetActive(true);
		this.RefreshActions();
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x00133EB8 File Offset: 0x001320B8
	public void ShowAddNewRequirementPage()
	{
		this.HideMachineEditorPages();
		this.RequirementsTabHighlight.SetActive(false);
		this.AddNewRequirementScreen.SetActive(true);
		this.EmptyAddRequirementPropertyEditItemList();
		List<string> list = new List<string>(this.RequirementLabelAndClassnameDictionary.Keys);
		list.Sort();
		this.AddRequirementDropDownList.items = list;
		this.AddRequirementDropDownList.value = this.AddRequirementDropDownList.items[13];
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x00133F2C File Offset: 0x0013212C
	private void EmptyAddRequirementPropertyEditItemList()
	{
		foreach (UINPCEditItem uinpceditItem in this.AddRequirementPropertyEditItemList)
		{
			this.NewRequirementEditItemPool.Release(uinpceditItem.gameObject);
		}
		this.AddRequirementPropertyEditItemList.Clear();
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x00133F94 File Offset: 0x00132194
	public void DeleteSelectedRequirementEntry()
	{
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__182.<>p__3 == null)
		{
			UIMapEditor.<>o__182.<>p__3 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target = UIMapEditor.<>o__182.<>p__3.Target;
		CallSite <>p__ = UIMapEditor.<>o__182.<>p__3;
		if (UIMapEditor.<>o__182.<>p__2 == null)
		{
			UIMapEditor.<>o__182.<>p__2 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, int, object> target2 = UIMapEditor.<>o__182.<>p__2.Target;
		CallSite <>p__2 = UIMapEditor.<>o__182.<>p__2;
		if (UIMapEditor.<>o__182.<>p__1 == null)
		{
			UIMapEditor.<>o__182.<>p__1 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Count", typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, object> target3 = UIMapEditor.<>o__182.<>p__1.Target;
		CallSite <>p__3 = UIMapEditor.<>o__182.<>p__1;
		if (UIMapEditor.<>o__182.<>p__0 == null)
		{
			UIMapEditor.<>o__182.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target(<>p__, target2(<>p__2, target3(<>p__3, UIMapEditor.<>o__182.<>p__0.Target(UIMapEditor.<>o__182.<>p__0, obj, "requirements")), 0)))
		{
			return;
		}
		if (UIMapEditor.<>o__182.<>p__10 == null)
		{
			UIMapEditor.<>o__182.<>p__10 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target4 = UIMapEditor.<>o__182.<>p__10.Target;
		CallSite <>p__4 = UIMapEditor.<>o__182.<>p__10;
		if (UIMapEditor.<>o__182.<>p__4 == null)
		{
			UIMapEditor.<>o__182.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object obj2 in target4(<>p__4, UIMapEditor.<>o__182.<>p__4.Target(UIMapEditor.<>o__182.<>p__4, obj, "requirements")))
		{
			if (UIMapEditor.<>o__182.<>p__5 == null)
			{
				UIMapEditor.<>o__182.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg = UIMapEditor.<>o__182.<>p__5.Target(UIMapEditor.<>o__182.<>p__5, obj2, "$type");
			if (UIMapEditor.<>o__182.<>p__6 == null)
			{
				UIMapEditor.<>o__182.<>p__6 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__182.<>p__6.Target(UIMapEditor.<>o__182.<>p__6, arg) == this.selectedExistingRequirementClassName)
			{
				if (UIMapEditor.<>o__182.<>p__9 == null)
				{
					UIMapEditor.<>o__182.<>p__9 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				Action<CallSite, JArray, object> target5 = UIMapEditor.<>o__182.<>p__9.Target;
				CallSite <>p__5 = UIMapEditor.<>o__182.<>p__9;
				if (UIMapEditor.<>o__182.<>p__8 == null)
				{
					UIMapEditor.<>o__182.<>p__8 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
				}
				Func<CallSite, object, JArray> target6 = UIMapEditor.<>o__182.<>p__8.Target;
				CallSite <>p__6 = UIMapEditor.<>o__182.<>p__8;
				if (UIMapEditor.<>o__182.<>p__7 == null)
				{
					UIMapEditor.<>o__182.<>p__7 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				target5(<>p__5, target6(<>p__6, UIMapEditor.<>o__182.<>p__7.Target(UIMapEditor.<>o__182.<>p__7, obj, "requirements")), obj2);
				break;
			}
		}
		if (UIMapEditor.<>o__182.<>p__12 == null)
		{
			UIMapEditor.<>o__182.<>p__12 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target7 = UIMapEditor.<>o__182.<>p__12.Target;
		CallSite <>p__7 = UIMapEditor.<>o__182.<>p__12;
		if (UIMapEditor.<>o__182.<>p__11 == null)
		{
			UIMapEditor.<>o__182.<>p__11 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target7(<>p__7, UIMapEditor.<>o__182.<>p__11.Target(UIMapEditor.<>o__182.<>p__11, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x00134434 File Offset: 0x00132634
	public void DeleteRequirementEntry(string deletedRequirementClassName, int index)
	{
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__183.<>p__3 == null)
		{
			UIMapEditor.<>o__183.<>p__3 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target = UIMapEditor.<>o__183.<>p__3.Target;
		CallSite <>p__ = UIMapEditor.<>o__183.<>p__3;
		if (UIMapEditor.<>o__183.<>p__2 == null)
		{
			UIMapEditor.<>o__183.<>p__2 = CallSite<Func<CallSite, object, int, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, int, object> target2 = UIMapEditor.<>o__183.<>p__2.Target;
		CallSite <>p__2 = UIMapEditor.<>o__183.<>p__2;
		if (UIMapEditor.<>o__183.<>p__1 == null)
		{
			UIMapEditor.<>o__183.<>p__1 = CallSite<Func<CallSite, object, object>>.Create(Binder.GetMember(CSharpBinderFlags.None, "Count", typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, object> target3 = UIMapEditor.<>o__183.<>p__1.Target;
		CallSite <>p__3 = UIMapEditor.<>o__183.<>p__1;
		if (UIMapEditor.<>o__183.<>p__0 == null)
		{
			UIMapEditor.<>o__183.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target(<>p__, target2(<>p__2, target3(<>p__3, UIMapEditor.<>o__183.<>p__0.Target(UIMapEditor.<>o__183.<>p__0, obj, "requirements")), 0)))
		{
			return;
		}
		int num = 0;
		if (UIMapEditor.<>o__183.<>p__10 == null)
		{
			UIMapEditor.<>o__183.<>p__10 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target4 = UIMapEditor.<>o__183.<>p__10.Target;
		CallSite <>p__4 = UIMapEditor.<>o__183.<>p__10;
		if (UIMapEditor.<>o__183.<>p__4 == null)
		{
			UIMapEditor.<>o__183.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object obj2 in target4(<>p__4, UIMapEditor.<>o__183.<>p__4.Target(UIMapEditor.<>o__183.<>p__4, obj, "requirements")))
		{
			num++;
			if (UIMapEditor.<>o__183.<>p__5 == null)
			{
				UIMapEditor.<>o__183.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg = UIMapEditor.<>o__183.<>p__5.Target(UIMapEditor.<>o__183.<>p__5, obj2, "$type");
			if (UIMapEditor.<>o__183.<>p__6 == null)
			{
				UIMapEditor.<>o__183.<>p__6 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__183.<>p__6.Target(UIMapEditor.<>o__183.<>p__6, arg) == deletedRequirementClassName && num == index)
			{
				if (UIMapEditor.<>o__183.<>p__9 == null)
				{
					UIMapEditor.<>o__183.<>p__9 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				Action<CallSite, JArray, object> target5 = UIMapEditor.<>o__183.<>p__9.Target;
				CallSite <>p__5 = UIMapEditor.<>o__183.<>p__9;
				if (UIMapEditor.<>o__183.<>p__8 == null)
				{
					UIMapEditor.<>o__183.<>p__8 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
				}
				Func<CallSite, object, JArray> target6 = UIMapEditor.<>o__183.<>p__8.Target;
				CallSite <>p__6 = UIMapEditor.<>o__183.<>p__8;
				if (UIMapEditor.<>o__183.<>p__7 == null)
				{
					UIMapEditor.<>o__183.<>p__7 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				target5(<>p__5, target6(<>p__6, UIMapEditor.<>o__183.<>p__7.Target(UIMapEditor.<>o__183.<>p__7, obj, "requirements")), obj2);
				break;
			}
		}
		if (UIMapEditor.<>o__183.<>p__12 == null)
		{
			UIMapEditor.<>o__183.<>p__12 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target7 = UIMapEditor.<>o__183.<>p__12.Target;
		CallSite <>p__7 = UIMapEditor.<>o__183.<>p__12;
		if (UIMapEditor.<>o__183.<>p__11 == null)
		{
			UIMapEditor.<>o__183.<>p__11 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target7(<>p__7, UIMapEditor.<>o__183.<>p__11.Target(UIMapEditor.<>o__183.<>p__11, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F53 RID: 12115 RVA: 0x001348E0 File Offset: 0x00132AE0
	public void DeleteActionEntry(string deletedActionClassName, int index)
	{
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__184.<>p__0 == null)
		{
			UIMapEditor.<>o__184.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg = UIMapEditor.<>o__184.<>p__0.Target(UIMapEditor.<>o__184.<>p__0, obj, "exitCTActions");
		if (UIMapEditor.<>o__184.<>p__1 == null)
		{
			UIMapEditor.<>o__184.<>p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg2 = UIMapEditor.<>o__184.<>p__1.Target(UIMapEditor.<>o__184.<>p__1, obj, "exitActions");
		if (UIMapEditor.<>o__184.<>p__2 == null)
		{
			UIMapEditor.<>o__184.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg3 = UIMapEditor.<>o__184.<>p__2.Target(UIMapEditor.<>o__184.<>p__2, obj, "stayCTActions");
		if (UIMapEditor.<>o__184.<>p__3 == null)
		{
			UIMapEditor.<>o__184.<>p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg4 = UIMapEditor.<>o__184.<>p__3.Target(UIMapEditor.<>o__184.<>p__3, obj, "stayActions");
		int num = 0;
		if (UIMapEditor.<>o__184.<>p__10 == null)
		{
			UIMapEditor.<>o__184.<>p__10 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target = UIMapEditor.<>o__184.<>p__10.Target;
		CallSite <>p__ = UIMapEditor.<>o__184.<>p__10;
		if (UIMapEditor.<>o__184.<>p__4 == null)
		{
			UIMapEditor.<>o__184.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object obj2 in target(<>p__, UIMapEditor.<>o__184.<>p__4.Target(UIMapEditor.<>o__184.<>p__4, obj, "actions")))
		{
			num++;
			if (UIMapEditor.<>o__184.<>p__5 == null)
			{
				UIMapEditor.<>o__184.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg5 = UIMapEditor.<>o__184.<>p__5.Target(UIMapEditor.<>o__184.<>p__5, obj2, "$type");
			if (UIMapEditor.<>o__184.<>p__6 == null)
			{
				UIMapEditor.<>o__184.<>p__6 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__184.<>p__6.Target(UIMapEditor.<>o__184.<>p__6, arg5) == deletedActionClassName && num == index)
			{
				if (UIMapEditor.<>o__184.<>p__9 == null)
				{
					UIMapEditor.<>o__184.<>p__9 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				Action<CallSite, JArray, object> target2 = UIMapEditor.<>o__184.<>p__9.Target;
				CallSite <>p__2 = UIMapEditor.<>o__184.<>p__9;
				if (UIMapEditor.<>o__184.<>p__8 == null)
				{
					UIMapEditor.<>o__184.<>p__8 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
				}
				Func<CallSite, object, JArray> target3 = UIMapEditor.<>o__184.<>p__8.Target;
				CallSite <>p__3 = UIMapEditor.<>o__184.<>p__8;
				if (UIMapEditor.<>o__184.<>p__7 == null)
				{
					UIMapEditor.<>o__184.<>p__7 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				target2(<>p__2, target3(<>p__3, UIMapEditor.<>o__184.<>p__7.Target(UIMapEditor.<>o__184.<>p__7, obj, "actions")), obj2);
				break;
			}
		}
		if (UIMapEditor.<>o__184.<>p__17 == null)
		{
			UIMapEditor.<>o__184.<>p__17 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target4 = UIMapEditor.<>o__184.<>p__17.Target;
		CallSite <>p__4 = UIMapEditor.<>o__184.<>p__17;
		if (UIMapEditor.<>o__184.<>p__11 == null)
		{
			UIMapEditor.<>o__184.<>p__11 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object obj3 in target4(<>p__4, UIMapEditor.<>o__184.<>p__11.Target(UIMapEditor.<>o__184.<>p__11, obj, "ctaActions")))
		{
			num++;
			if (UIMapEditor.<>o__184.<>p__12 == null)
			{
				UIMapEditor.<>o__184.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg6 = UIMapEditor.<>o__184.<>p__12.Target(UIMapEditor.<>o__184.<>p__12, obj3, "$type");
			if (UIMapEditor.<>o__184.<>p__13 == null)
			{
				UIMapEditor.<>o__184.<>p__13 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__184.<>p__13.Target(UIMapEditor.<>o__184.<>p__13, arg6) == deletedActionClassName && num == index)
			{
				if (UIMapEditor.<>o__184.<>p__16 == null)
				{
					UIMapEditor.<>o__184.<>p__16 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
					}));
				}
				Action<CallSite, JArray, object> target5 = UIMapEditor.<>o__184.<>p__16.Target;
				CallSite <>p__5 = UIMapEditor.<>o__184.<>p__16;
				if (UIMapEditor.<>o__184.<>p__15 == null)
				{
					UIMapEditor.<>o__184.<>p__15 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
				}
				Func<CallSite, object, JArray> target6 = UIMapEditor.<>o__184.<>p__15.Target;
				CallSite <>p__6 = UIMapEditor.<>o__184.<>p__15;
				if (UIMapEditor.<>o__184.<>p__14 == null)
				{
					UIMapEditor.<>o__184.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				target5(<>p__5, target6(<>p__6, UIMapEditor.<>o__184.<>p__14.Target(UIMapEditor.<>o__184.<>p__14, obj, "ctaActions")), obj3);
				break;
			}
		}
		if (UIMapEditor.<>o__184.<>p__19 == null)
		{
			UIMapEditor.<>o__184.<>p__19 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target7 = UIMapEditor.<>o__184.<>p__19.Target;
		CallSite <>p__7 = UIMapEditor.<>o__184.<>p__19;
		if (UIMapEditor.<>o__184.<>p__18 == null)
		{
			UIMapEditor.<>o__184.<>p__18 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target7(<>p__7, UIMapEditor.<>o__184.<>p__18.Target(UIMapEditor.<>o__184.<>p__18, arg, null)))
		{
			if (UIMapEditor.<>o__184.<>p__24 == null)
			{
				UIMapEditor.<>o__184.<>p__24 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj4 in UIMapEditor.<>o__184.<>p__24.Target(UIMapEditor.<>o__184.<>p__24, arg))
			{
				num++;
				if (UIMapEditor.<>o__184.<>p__20 == null)
				{
					UIMapEditor.<>o__184.<>p__20 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg7 = UIMapEditor.<>o__184.<>p__20.Target(UIMapEditor.<>o__184.<>p__20, obj4, "$type");
				if (UIMapEditor.<>o__184.<>p__21 == null)
				{
					UIMapEditor.<>o__184.<>p__21 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__184.<>p__21.Target(UIMapEditor.<>o__184.<>p__21, arg7) == deletedActionClassName && num == index)
				{
					if (UIMapEditor.<>o__184.<>p__23 == null)
					{
						UIMapEditor.<>o__184.<>p__23 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Action<CallSite, JArray, object> target8 = UIMapEditor.<>o__184.<>p__23.Target;
					CallSite <>p__8 = UIMapEditor.<>o__184.<>p__23;
					if (UIMapEditor.<>o__184.<>p__22 == null)
					{
						UIMapEditor.<>o__184.<>p__22 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
					}
					target8(<>p__8, UIMapEditor.<>o__184.<>p__22.Target(UIMapEditor.<>o__184.<>p__22, arg), obj4);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__184.<>p__26 == null)
		{
			UIMapEditor.<>o__184.<>p__26 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target9 = UIMapEditor.<>o__184.<>p__26.Target;
		CallSite <>p__9 = UIMapEditor.<>o__184.<>p__26;
		if (UIMapEditor.<>o__184.<>p__25 == null)
		{
			UIMapEditor.<>o__184.<>p__25 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target9(<>p__9, UIMapEditor.<>o__184.<>p__25.Target(UIMapEditor.<>o__184.<>p__25, arg2, null)))
		{
			if (UIMapEditor.<>o__184.<>p__31 == null)
			{
				UIMapEditor.<>o__184.<>p__31 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj5 in UIMapEditor.<>o__184.<>p__31.Target(UIMapEditor.<>o__184.<>p__31, arg2))
			{
				num++;
				if (UIMapEditor.<>o__184.<>p__27 == null)
				{
					UIMapEditor.<>o__184.<>p__27 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg8 = UIMapEditor.<>o__184.<>p__27.Target(UIMapEditor.<>o__184.<>p__27, obj5, "$type");
				if (UIMapEditor.<>o__184.<>p__28 == null)
				{
					UIMapEditor.<>o__184.<>p__28 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__184.<>p__28.Target(UIMapEditor.<>o__184.<>p__28, arg8) == deletedActionClassName && num == index)
				{
					if (UIMapEditor.<>o__184.<>p__30 == null)
					{
						UIMapEditor.<>o__184.<>p__30 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Action<CallSite, JArray, object> target10 = UIMapEditor.<>o__184.<>p__30.Target;
					CallSite <>p__10 = UIMapEditor.<>o__184.<>p__30;
					if (UIMapEditor.<>o__184.<>p__29 == null)
					{
						UIMapEditor.<>o__184.<>p__29 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
					}
					target10(<>p__10, UIMapEditor.<>o__184.<>p__29.Target(UIMapEditor.<>o__184.<>p__29, arg2), obj5);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__184.<>p__33 == null)
		{
			UIMapEditor.<>o__184.<>p__33 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target11 = UIMapEditor.<>o__184.<>p__33.Target;
		CallSite <>p__11 = UIMapEditor.<>o__184.<>p__33;
		if (UIMapEditor.<>o__184.<>p__32 == null)
		{
			UIMapEditor.<>o__184.<>p__32 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target11(<>p__11, UIMapEditor.<>o__184.<>p__32.Target(UIMapEditor.<>o__184.<>p__32, arg3, null)))
		{
			if (UIMapEditor.<>o__184.<>p__38 == null)
			{
				UIMapEditor.<>o__184.<>p__38 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj6 in UIMapEditor.<>o__184.<>p__38.Target(UIMapEditor.<>o__184.<>p__38, arg3))
			{
				num++;
				if (UIMapEditor.<>o__184.<>p__34 == null)
				{
					UIMapEditor.<>o__184.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg9 = UIMapEditor.<>o__184.<>p__34.Target(UIMapEditor.<>o__184.<>p__34, obj6, "$type");
				if (UIMapEditor.<>o__184.<>p__35 == null)
				{
					UIMapEditor.<>o__184.<>p__35 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__184.<>p__35.Target(UIMapEditor.<>o__184.<>p__35, arg9) == deletedActionClassName && num == index)
				{
					if (UIMapEditor.<>o__184.<>p__37 == null)
					{
						UIMapEditor.<>o__184.<>p__37 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Action<CallSite, JArray, object> target12 = UIMapEditor.<>o__184.<>p__37.Target;
					CallSite <>p__12 = UIMapEditor.<>o__184.<>p__37;
					if (UIMapEditor.<>o__184.<>p__36 == null)
					{
						UIMapEditor.<>o__184.<>p__36 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
					}
					target12(<>p__12, UIMapEditor.<>o__184.<>p__36.Target(UIMapEditor.<>o__184.<>p__36, arg3), obj6);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__184.<>p__40 == null)
		{
			UIMapEditor.<>o__184.<>p__40 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target13 = UIMapEditor.<>o__184.<>p__40.Target;
		CallSite <>p__13 = UIMapEditor.<>o__184.<>p__40;
		if (UIMapEditor.<>o__184.<>p__39 == null)
		{
			UIMapEditor.<>o__184.<>p__39 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target13(<>p__13, UIMapEditor.<>o__184.<>p__39.Target(UIMapEditor.<>o__184.<>p__39, arg4, null)))
		{
			if (UIMapEditor.<>o__184.<>p__45 == null)
			{
				UIMapEditor.<>o__184.<>p__45 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj7 in UIMapEditor.<>o__184.<>p__45.Target(UIMapEditor.<>o__184.<>p__45, arg4))
			{
				num++;
				if (UIMapEditor.<>o__184.<>p__41 == null)
				{
					UIMapEditor.<>o__184.<>p__41 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg10 = UIMapEditor.<>o__184.<>p__41.Target(UIMapEditor.<>o__184.<>p__41, obj7, "$type");
				if (UIMapEditor.<>o__184.<>p__42 == null)
				{
					UIMapEditor.<>o__184.<>p__42 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__184.<>p__42.Target(UIMapEditor.<>o__184.<>p__42, arg10) == deletedActionClassName && num == index)
				{
					if (UIMapEditor.<>o__184.<>p__44 == null)
					{
						UIMapEditor.<>o__184.<>p__44 = CallSite<Action<CallSite, JArray, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Remove", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Action<CallSite, JArray, object> target14 = UIMapEditor.<>o__184.<>p__44.Target;
					CallSite <>p__14 = UIMapEditor.<>o__184.<>p__44;
					if (UIMapEditor.<>o__184.<>p__43 == null)
					{
						UIMapEditor.<>o__184.<>p__43 = CallSite<Func<CallSite, object, JArray>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JArray), typeof(UIMapEditor)));
					}
					target14(<>p__14, UIMapEditor.<>o__184.<>p__43.Target(UIMapEditor.<>o__184.<>p__43, arg4), obj7);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__184.<>p__47 == null)
		{
			UIMapEditor.<>o__184.<>p__47 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target15 = UIMapEditor.<>o__184.<>p__47.Target;
		CallSite <>p__15 = UIMapEditor.<>o__184.<>p__47;
		if (UIMapEditor.<>o__184.<>p__46 == null)
		{
			UIMapEditor.<>o__184.<>p__46 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target15(<>p__15, UIMapEditor.<>o__184.<>p__46.Target(UIMapEditor.<>o__184.<>p__46, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x00135A40 File Offset: 0x00133C40
	public void OnAddRequirementDropdownListItemSelected()
	{
		this.EmptyAddRequirementPropertyEditItemList();
		string text = this.RequirementLabelAndClassnameDictionary[UIPopupList.current.value.Trim()];
		this.BuildEditItemsForNewRequirementProperties(null, this.GetRequirementProperites(text), text);
	}

	// Token: 0x06002F55 RID: 12117 RVA: 0x00135A80 File Offset: 0x00133C80
	private Dictionary<string, int> GetRequirementProperites(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		if (num <= 2628679208U)
		{
			if (num <= 1048016269U)
			{
				if (num <= 117362506U)
				{
					if (num != 85639793U)
					{
						if (num == 117362506U)
						{
							if (type == "IAMapRequired")
							{
								return new Dictionary<string, int>
								{
									{
										"MapID",
										0
									}
								};
							}
						}
					}
					else if (type == "IAItemRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"ItemID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"Quantity",
								0
							}
						};
					}
				}
				else if (num != 232590528U)
				{
					if (num != 693912372U)
					{
						if (num == 1048016269U)
						{
							if (type == "IABitFlagRequired")
							{
								return new Dictionary<string, int>
								{
									{
										"BitFlagName",
										0
									},
									{
										"BitFlagIndex",
										0
									}
								};
							}
						}
					}
					else if (type == "IAStateOnMultipleNPCsRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"NPCSpawnIDs",
								3
							},
							{
								"State",
								0
							}
						};
					}
				}
				else if (type == "IAItemEquippedRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num <= 2099546229U)
			{
				if (num != 1132177544U)
				{
					if (num != 1910570213U)
					{
						if (num == 2099546229U)
						{
							if (type == "IAClassEquippedRequired")
							{
								return new Dictionary<string, int>
								{
									{
										"ClassID",
										0
									},
									{
										"Not",
										1
									}
								};
							}
						}
					}
					else if (type == "IASpawnInteractRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"SpawnID",
								0
							},
							{
								"Not",
								1
							}
						};
					}
				}
				else if (type == "IABitFlagValueRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"BitFlagName",
							0
						},
						{
							"BitFlagIndex",
							0
						},
						{
							"Value",
							1
						}
					};
				}
			}
			else if (num != 2241122860U)
			{
				if (num != 2373448254U)
				{
					if (num == 2628679208U)
					{
						if (type == "IAPlayerCountRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"TargetCount",
									0
								},
								{
									"Comparison",
									2
								}
							};
						}
					}
				}
				else if (type == "IAPlayerStateRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"State",
							0
						}
					};
				}
			}
			else if (type == "IAMachineStateRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"MachineID",
						0
					},
					{
						"State",
						0
					}
				};
			}
		}
		else if (num <= 3110607759U)
		{
			if (num <= 2781027166U)
			{
				if (num != 2639157379U)
				{
					if (num == 2781027166U)
					{
						if (type == "IANPCStateRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"NPCSpawnID",
									0
								},
								{
									"State",
									0
								}
							};
						}
					}
				}
				else if (type == "IAQuestObjectiveRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"QuestID",
							0
						},
						{
							"QOID",
							0
						},
						{
							"Not",
							1
						}
					};
				}
			}
			else if (num != 2814334373U)
			{
				if (num != 2953798835U)
				{
					if (num == 3110607759U)
					{
						if (type == "IAQuestObjectiveCompleted")
						{
							return new Dictionary<string, int>
							{
								{
									"QuestID",
									0
								},
								{
									"QOID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IAQuestStringRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"QSIndex",
							0
						},
						{
							"Comparison",
							2
						},
						{
							"QSValue",
							0
						}
					};
				}
			}
			else if (type == "IAUserRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"UserID",
						0
					}
				};
			}
		}
		else if (num <= 3520960106U)
		{
			if (num != 3226850505U)
			{
				if (num != 3286275343U)
				{
					if (num == 3520960106U)
					{
						if (type == "IAQuestRequired")
						{
							return new Dictionary<string, int>
							{
								{
									"QuestID",
									0
								},
								{
									"Not",
									1
								}
							};
						}
					}
				}
				else if (type == "IATradeSkillLevelRequired")
				{
					return new Dictionary<string, int>
					{
						{
							"Level",
							0
						},
						{
							"Comparison",
							2
						},
						{
							"Type",
							0
						}
					};
				}
			}
			else if (type == "IANPCInteractRequired")
			{
				return new Dictionary<string, int>
				{
					{
						"NPCID",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (num != 3648439818U)
		{
			if (num != 4048132504U)
			{
				if (num == 4099548541U)
				{
					if (type == "IAWarProgressRequired")
					{
						return new Dictionary<string, int>
						{
							{
								"WarID",
								0
							},
							{
								"Comparison",
								2
							},
							{
								"WarProgress",
								0
							}
						};
					}
				}
			}
			else if (type == "IAQuestCompleted")
			{
				return new Dictionary<string, int>
				{
					{
						"QuestID",
						0
					},
					{
						"Not",
						1
					}
				};
			}
		}
		else if (type == "IALevelRequired")
		{
			return new Dictionary<string, int>
			{
				{
					"Level",
					0
				},
				{
					"Comparison",
					2
				}
			};
		}
		return new Dictionary<string, int>();
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x001360E4 File Offset: 0x001342E4
	public void BuildInlinePropertyEditItemsForRequirement(JObject requirementData, Dictionary<string, int> properties, string requirementType, List<UINPCEditItem> propertyItemList)
	{
		foreach (KeyValuePair<string, int> keyValuePair in properties)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ExistingRequirementPropertyItemPrefab);
			this.ExistingRequirementItems.Add(gameObject);
			gameObject.transform.SetParent(this.ExistingRequirementPropertyItemPrefab.transform.parent, false);
			gameObject.SetActive(true);
			UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
			propertyItemList.Add(component);
			List<string> list = new List<string>();
			if ((requirementType.Equals("IANPCStateRequired") || requirementType.Equals("IAStateOnMultipleNPCsRequired")) && keyValuePair.Key.Equals("State"))
			{
				list = new List<string>
				{
					"Dead",
					"Alive"
				};
				object obj;
				if (requirementData != null && requirementData[keyValuePair.Key] != null)
				{
					obj = (int)requirementData[keyValuePair.Key];
				}
				else
				{
					obj = 0;
				}
				component.ConfigurePropertyInputUI(keyValuePair.Key, 2, obj, list);
			}
			else if (requirementType.Equals("IAMachineStateRequired") && keyValuePair.Key.Equals("State"))
			{
				list = new List<string>
				{
					"Off",
					"On"
				};
				object obj;
				if (requirementData != null && requirementData[keyValuePair.Key] != null)
				{
					obj = (int)requirementData[keyValuePair.Key];
				}
				else
				{
					obj = 0;
				}
				component.ConfigurePropertyInputUI(keyValuePair.Key, 2, obj, list);
			}
			else if (requirementType.Equals("IAMachineStateRequired") && keyValuePair.Key.Equals("MachineID"))
			{
				object obj;
				if (requirementData != null)
				{
					obj = BaseMachine.GetMachineIDByID((int)requirementData[keyValuePair.Key]).ToString();
				}
				else
				{
					obj = "";
				}
				component.ConfigurePropertyInputUI(keyValuePair.Key, 0, obj, new List<string>());
			}
			else
			{
				object obj;
				if (requirementData != null)
				{
					string key = keyValuePair.Key;
					uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
					if (num <= 1006361435U)
					{
						if (num <= 502047894U)
						{
							if (num <= 382332869U)
							{
								if (num != 208968104U)
								{
									if (num != 369888997U)
									{
										if (num != 382332869U)
										{
											goto IL_78D;
										}
										if (!(key == "spawnID"))
										{
											goto IL_78D;
										}
									}
									else if (!(key == "SpawnID"))
									{
										goto IL_78D;
									}
								}
								else if (!(key == "QuestID"))
								{
									goto IL_78D;
								}
							}
							else if (num != 415739885U)
							{
								if (num != 469446022U)
								{
									if (num != 502047894U)
									{
										goto IL_78D;
									}
									if (!(key == "State"))
									{
										goto IL_78D;
									}
								}
								else if (!(key == "WarProgress"))
								{
									goto IL_78D;
								}
							}
							else if (!(key == "NPCID"))
							{
								goto IL_78D;
							}
						}
						else if (num <= 568453490U)
						{
							if (num != 525114439U)
							{
								if (num != 547132127U)
								{
									if (num != 568453490U)
									{
										goto IL_78D;
									}
									if (!(key == "NPCSpawnID"))
									{
										goto IL_78D;
									}
								}
								else if (!(key == "UserID"))
								{
									goto IL_78D;
								}
							}
							else if (!(key == "TargetCount"))
							{
								goto IL_78D;
							}
						}
						else if (num <= 737620728U)
						{
							if (num != 656736995U)
							{
								if (num != 737620728U)
								{
									goto IL_78D;
								}
								if (!(key == "Quantity"))
								{
									goto IL_78D;
								}
							}
							else if (!(key == "QSIndex"))
							{
								goto IL_78D;
							}
						}
						else if (num != 905420992U)
						{
							if (num != 1006361435U)
							{
								goto IL_78D;
							}
							if (!(key == "ItemID"))
							{
								goto IL_78D;
							}
						}
						else if (!(key == "WarID"))
						{
							goto IL_78D;
						}
					}
					else
					{
						if (num <= 2352858922U)
						{
							if (num <= 1470221459U)
							{
								if (num != 1096112509U)
								{
									if (num != 1110865427U)
									{
										if (num != 1470221459U)
										{
											goto IL_78D;
										}
										if (!(key == "NPCSpawnIDs"))
										{
											goto IL_78D;
										}
										obj = "";
										JArray jarray = (JArray)requirementData[keyValuePair.Key];
										for (int i = 0; i < jarray.Count; i++)
										{
											obj = ((obj != null) ? obj.ToString() : null) + jarray[i].ToString();
											if (i < jarray.Count - 1)
											{
												obj = ((obj != null) ? obj.ToString() : null) + ",";
											}
										}
										goto IL_855;
									}
									else
									{
										if (!(key == "MachineID"))
										{
											goto IL_78D;
										}
										goto IL_61B;
									}
								}
								else
								{
									if (!(key == "Level"))
									{
										goto IL_78D;
									}
									goto IL_61B;
								}
							}
							else if (num <= 1702660964U)
							{
								if (num != 1573582050U)
								{
									if (num != 1702660964U)
									{
										goto IL_78D;
									}
									if (!(key == "MapID"))
									{
										goto IL_78D;
									}
									goto IL_61B;
								}
								else
								{
									if (!(key == "QSValue"))
									{
										goto IL_78D;
									}
									goto IL_61B;
								}
							}
							else if (num != 1889551756U)
							{
								if (num != 2352858922U)
								{
									goto IL_78D;
								}
								if (!(key == "Not"))
								{
									goto IL_78D;
								}
							}
							else
							{
								if (!(key == "QOID"))
								{
									goto IL_78D;
								}
								goto IL_61B;
							}
						}
						else if (num <= 2683845202U)
						{
							if (num != 2496907785U)
							{
								if (num != 2624240904U)
								{
									if (num != 2683845202U)
									{
										goto IL_78D;
									}
									if (!(key == "ClassID"))
									{
										goto IL_78D;
									}
									goto IL_61B;
								}
								else
								{
									if (!(key == "questID"))
									{
										goto IL_78D;
									}
									goto IL_61B;
								}
							}
							else
							{
								if (!(key == "BitFlagName"))
								{
									goto IL_78D;
								}
								goto IL_61B;
							}
						}
						else if (num <= 3511155050U)
						{
							if (num != 2745760854U)
							{
								if (num != 3511155050U)
								{
									goto IL_78D;
								}
								if (!(key == "Value"))
								{
									goto IL_78D;
								}
							}
							else
							{
								if (!(key == "BitFlagIndex"))
								{
									goto IL_78D;
								}
								goto IL_61B;
							}
						}
						else if (num != 3512062061U)
						{
							if (num != 3983265124U)
							{
								goto IL_78D;
							}
							if (!(key == "Comparison"))
							{
								goto IL_78D;
							}
							list = new List<string>
							{
								"=",
								">=",
								"<=",
								">",
								"<"
							};
							if (requirementData[keyValuePair.Key] != null)
							{
								obj = list.IndexOf((string)requirementData[keyValuePair.Key]);
								goto IL_855;
							}
							obj = 0;
							goto IL_855;
						}
						else
						{
							if (!(key == "Type"))
							{
								goto IL_78D;
							}
							goto IL_61B;
						}
						if (requirementData[keyValuePair.Key] != null)
						{
							obj = bool.Parse((string)requirementData[keyValuePair.Key]);
							goto IL_855;
						}
						obj = false;
						goto IL_855;
					}
					IL_61B:
					if (requirementData[keyValuePair.Key] != null)
					{
						obj = (string)requirementData[keyValuePair.Key];
						goto IL_855;
					}
					obj = "";
					goto IL_855;
					IL_78D:
					if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
					{
						obj = "";
					}
					else if (keyValuePair.Value == 1)
					{
						obj = false;
					}
					else
					{
						list = new List<string>
						{
							"None"
						};
						obj = 0;
					}
				}
				else if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					obj = "";
				}
				else if (keyValuePair.Value == 1)
				{
					obj = false;
				}
				else
				{
					list = new List<string>
					{
						"=",
						">=",
						"<=",
						">",
						"<"
					};
					obj = 0;
				}
				IL_855:
				component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, obj, list);
			}
		}
	}

	// Token: 0x06002F57 RID: 12119 RVA: 0x00136998 File Offset: 0x00134B98
	public void BuildEditItemsForNewRequirementProperties(JObject jData, Dictionary<string, int> properties, string requirementType)
	{
		foreach (KeyValuePair<string, int> keyValuePair in properties)
		{
			GameObject gameObject = this.NewRequirementEditItemPool.Get();
			gameObject.transform.SetParent(this.AddRequirementPropertyItemPrefab.transform.parent, false);
			gameObject.SetActive(true);
			UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
			List<string> list = new List<string>();
			if ((requirementType.Equals("IANPCStateRequired") || requirementType.Equals("IAStateOnMultipleNPCsRequired")) && keyValuePair.Key.Equals("State"))
			{
				list = new List<string>
				{
					"Dead",
					"Alive"
				};
				object obj;
				if (jData != null && jData[keyValuePair.Key] != null)
				{
					obj = (int)jData[keyValuePair.Key];
				}
				else
				{
					obj = 0;
				}
				component.ConfigurePropertyInputUI(keyValuePair.Key, 2, obj, list);
			}
			else if (requirementType.Equals("IAMachineStateRequired") && keyValuePair.Key.Equals("State"))
			{
				list = new List<string>
				{
					"Off",
					"On"
				};
				object obj;
				if (jData != null && jData[keyValuePair.Key] != null)
				{
					obj = (int)jData[keyValuePair.Key];
				}
				else
				{
					obj = 0;
				}
				component.ConfigurePropertyInputUI(keyValuePair.Key, 2, obj, list);
			}
			else
			{
				object obj;
				if (jData != null)
				{
					string key = keyValuePair.Key;
					uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
					if (num <= 1096112509U)
					{
						if (num <= 547132127U)
						{
							if (num <= 469446022U)
							{
								if (num != 208968104U)
								{
									if (num != 369888997U)
									{
										if (num != 469446022U)
										{
											goto IL_69A;
										}
										if (!(key == "WarProgress"))
										{
											goto IL_69A;
										}
									}
									else if (!(key == "SpawnID"))
									{
										goto IL_69A;
									}
								}
								else if (!(key == "QuestID"))
								{
									goto IL_69A;
								}
							}
							else if (num != 502047894U)
							{
								if (num != 525114439U)
								{
									if (num != 547132127U)
									{
										goto IL_69A;
									}
									if (!(key == "UserID"))
									{
										goto IL_69A;
									}
								}
								else if (!(key == "TargetCount"))
								{
									goto IL_69A;
								}
							}
							else if (!(key == "State"))
							{
								goto IL_69A;
							}
						}
						else if (num <= 737620728U)
						{
							if (num != 568453490U)
							{
								if (num != 656736995U)
								{
									if (num != 737620728U)
									{
										goto IL_69A;
									}
									if (!(key == "Quantity"))
									{
										goto IL_69A;
									}
								}
								else if (!(key == "QSIndex"))
								{
									goto IL_69A;
								}
							}
							else if (!(key == "NPCSpawnID"))
							{
								goto IL_69A;
							}
						}
						else if (num != 905420992U)
						{
							if (num != 1006361435U)
							{
								if (num != 1096112509U)
								{
									goto IL_69A;
								}
								if (!(key == "Level"))
								{
									goto IL_69A;
								}
							}
							else if (!(key == "ItemID"))
							{
								goto IL_69A;
							}
						}
						else if (!(key == "WarID"))
						{
							goto IL_69A;
						}
					}
					else
					{
						if (num <= 2352858922U)
						{
							if (num <= 1573582050U)
							{
								if (num != 1110865427U)
								{
									if (num != 1470221459U)
									{
										if (num != 1573582050U)
										{
											goto IL_69A;
										}
										if (!(key == "QSValue"))
										{
											goto IL_69A;
										}
										goto IL_535;
									}
									else
									{
										if (!(key == "NPCSpawnIDs"))
										{
											goto IL_69A;
										}
										obj = "";
										JArray jarray = (JArray)jData[keyValuePair.Key];
										for (int i = 0; i < jarray.Count; i++)
										{
											obj = ((obj != null) ? obj.ToString() : null) + jarray[i].ToString();
											if (i < jarray.Count - 1)
											{
												obj = ((obj != null) ? obj.ToString() : null) + ",";
											}
										}
										goto IL_75C;
									}
								}
								else
								{
									if (!(key == "MachineID"))
									{
										goto IL_69A;
									}
									goto IL_535;
								}
							}
							else if (num != 1702660964U)
							{
								if (num != 1889551756U)
								{
									if (num != 2352858922U)
									{
										goto IL_69A;
									}
									if (!(key == "Not"))
									{
										goto IL_69A;
									}
								}
								else
								{
									if (!(key == "QOID"))
									{
										goto IL_69A;
									}
									goto IL_535;
								}
							}
							else
							{
								if (!(key == "MapID"))
								{
									goto IL_69A;
								}
								goto IL_535;
							}
						}
						else if (num <= 2683845202U)
						{
							if (num != 2496907785U)
							{
								if (num != 2624240904U)
								{
									if (num != 2683845202U)
									{
										goto IL_69A;
									}
									if (!(key == "ClassID"))
									{
										goto IL_69A;
									}
									goto IL_535;
								}
								else
								{
									if (!(key == "questID"))
									{
										goto IL_69A;
									}
									goto IL_535;
								}
							}
							else
							{
								if (!(key == "BitFlagName"))
								{
									goto IL_69A;
								}
								goto IL_535;
							}
						}
						else if (num <= 3511155050U)
						{
							if (num != 2745760854U)
							{
								if (num != 3511155050U)
								{
									goto IL_69A;
								}
								if (!(key == "Value"))
								{
									goto IL_69A;
								}
							}
							else
							{
								if (!(key == "BitFlagIndex"))
								{
									goto IL_69A;
								}
								goto IL_535;
							}
						}
						else if (num != 3512062061U)
						{
							if (num != 3983265124U)
							{
								goto IL_69A;
							}
							if (!(key == "Comparison"))
							{
								goto IL_69A;
							}
							list = new List<string>
							{
								"=",
								">=",
								"<=",
								">",
								"<"
							};
							if (jData[keyValuePair.Key] != null)
							{
								obj = list.IndexOf((string)jData[keyValuePair.Key]);
								goto IL_75C;
							}
							obj = 0;
							goto IL_75C;
						}
						else
						{
							if (!(key == "Type"))
							{
								goto IL_69A;
							}
							goto IL_535;
						}
						if (jData[keyValuePair.Key] != null)
						{
							obj = bool.Parse((string)jData[keyValuePair.Key]);
							goto IL_75C;
						}
						obj = false;
						goto IL_75C;
					}
					IL_535:
					if (jData[keyValuePair.Key] != null)
					{
						obj = (string)jData[keyValuePair.Key];
						goto IL_75C;
					}
					obj = "";
					goto IL_75C;
					IL_69A:
					if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
					{
						obj = "";
					}
					else if (keyValuePair.Value == 1)
					{
						obj = false;
					}
					else
					{
						list = new List<string>
						{
							"None"
						};
						obj = 0;
					}
				}
				else if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					obj = "";
				}
				else if (keyValuePair.Value == 1)
				{
					obj = false;
				}
				else
				{
					list = new List<string>
					{
						"=",
						">=",
						"<=",
						">",
						"<"
					};
					obj = 0;
				}
				IL_75C:
				component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, obj, list);
			}
			this.AddRequirementPropertyEditItemList.Add(component);
		}
		this.AddRequirementButton.transform.SetAsLastSibling();
		this.AddRequirementTable.Reposition();
		this.AddNewRequirementPropertyScrollView.ResetPosition();
	}

	// Token: 0x06002F58 RID: 12120 RVA: 0x00137184 File Offset: 0x00135384
	public void AddRequirementEntry()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		string text = this.RequirementLabelAndClassnameDictionary[this.AddRequirementDropDownList.value];
		JObject jobject = new JObject(new JProperty("$type", text));
		foreach (UINPCEditItem uinpceditItem in this.AddRequirementPropertyEditItemList)
		{
			object obj2;
			switch (uinpceditItem.type)
			{
			case 0:
			case 3:
				obj2 = uinpceditItem.GetTextValue();
				if (obj2.ToString().Trim().Length == 0)
				{
					Debug.LogError("Textfield cannot be blank!");
					return;
				}
				break;
			case 1:
				obj2 = uinpceditItem.GetCheckValue();
				break;
			case 2:
				obj2 = uinpceditItem.GetDropValue();
				break;
			default:
				obj2 = "";
				break;
			}
			if (uinpceditItem.name.text.Equals("NPCSpawnIDs"))
			{
				string[] array = ((string)obj2).Split(',', StringSplitOptions.None);
				JArray jarray = new JArray();
				foreach (string s in array)
				{
					jarray.Add(int.Parse(s));
				}
				obj2 = jarray;
			}
			if ((text.Equals("IANPCStateRequired") || text.Equals("IAStateOnMultipleNPCsRequired")) && uinpceditItem.name.text.Equals("State"))
			{
				obj2 = (uinpceditItem.GetDropValue().Equals("Dead") ? 0 : 1);
			}
			if (text.Equals("IAMachineStateRequired") && uinpceditItem.name.text.Equals("State"))
			{
				obj2 = (uinpceditItem.GetDropValue().Equals("Off") ? 0 : 1);
			}
			int machineID;
			if (text.Equals("IAMachineStateRequired") && uinpceditItem.name.text.Equals("MachineID") && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				obj2 = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject.Add(new JProperty(uinpceditItem.name.text, obj2));
		}
		if (UIMapEditor.<>o__189.<>p__1 == null)
		{
			UIMapEditor.<>o__189.<>p__1 = CallSite<Action<CallSite, object, JObject>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Add", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
			}));
		}
		Action<CallSite, object, JObject> target = UIMapEditor.<>o__189.<>p__1.Target;
		CallSite <>p__ = UIMapEditor.<>o__189.<>p__1;
		if (UIMapEditor.<>o__189.<>p__0 == null)
		{
			UIMapEditor.<>o__189.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target(<>p__, UIMapEditor.<>o__189.<>p__0.Target(UIMapEditor.<>o__189.<>p__0, obj, "requirements"), jobject);
		if (UIMapEditor.<>o__189.<>p__3 == null)
		{
			UIMapEditor.<>o__189.<>p__3 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target2 = UIMapEditor.<>o__189.<>p__3.Target;
		CallSite <>p__2 = UIMapEditor.<>o__189.<>p__3;
		if (UIMapEditor.<>o__189.<>p__2 == null)
		{
			UIMapEditor.<>o__189.<>p__2 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target2(<>p__2, UIMapEditor.<>o__189.<>p__2.Target(UIMapEditor.<>o__189.<>p__2, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
		this.ShowCurrentRequirementsPage();
	}

	// Token: 0x06002F59 RID: 12121 RVA: 0x00137574 File Offset: 0x00135774
	public void UpdateRequirementEntry(string requirementClassName, List<UINPCEditItem> editItems, int index)
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		JObject jobject = null;
		int num = 0;
		if (UIMapEditor.<>o__190.<>p__4 == null)
		{
			UIMapEditor.<>o__190.<>p__4 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target = UIMapEditor.<>o__190.<>p__4.Target;
		CallSite <>p__ = UIMapEditor.<>o__190.<>p__4;
		if (UIMapEditor.<>o__190.<>p__0 == null)
		{
			UIMapEditor.<>o__190.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object arg in target(<>p__, UIMapEditor.<>o__190.<>p__0.Target(UIMapEditor.<>o__190.<>p__0, obj, "requirements")))
		{
			num++;
			if (UIMapEditor.<>o__190.<>p__1 == null)
			{
				UIMapEditor.<>o__190.<>p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg2 = UIMapEditor.<>o__190.<>p__1.Target(UIMapEditor.<>o__190.<>p__1, arg, "$type");
			if (UIMapEditor.<>o__190.<>p__2 == null)
			{
				UIMapEditor.<>o__190.<>p__2 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__190.<>p__2.Target(UIMapEditor.<>o__190.<>p__2, arg2) == requirementClassName && num == index)
			{
				if (UIMapEditor.<>o__190.<>p__3 == null)
				{
					UIMapEditor.<>o__190.<>p__3 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
				}
				jobject = UIMapEditor.<>o__190.<>p__3.Target(UIMapEditor.<>o__190.<>p__3, arg);
				break;
			}
		}
		foreach (UINPCEditItem uinpceditItem in editItems)
		{
			string text;
			switch (uinpceditItem.type)
			{
			case 0:
			case 3:
				text = uinpceditItem.GetTextValue();
				break;
			case 1:
				text = (uinpceditItem.GetCheckValue() ? "true" : "false");
				break;
			case 2:
				text = uinpceditItem.GetDropValue();
				break;
			default:
				text = "";
				break;
			}
			if ((requirementClassName.Equals("IANPCStateRequired") || requirementClassName.Equals("IAStateOnMultipleNPCsRequired")) && uinpceditItem.name.text.Equals("State"))
			{
				text = (uinpceditItem.GetDropValue().Equals("Dead") ? "0" : "1");
			}
			if (requirementClassName.Equals("IAMachineStateRequired") && uinpceditItem.name.text.Equals("State"))
			{
				text = (uinpceditItem.GetDropValue().Equals("Off") ? "0" : "1");
			}
			int machineID;
			if (requirementClassName.Equals("IAMachineStateRequired") && uinpceditItem.name.text.Equals("MachineID") && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				text = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject[uinpceditItem.name.text] = text;
			if (uinpceditItem.name.text.Equals("NPCSpawnIDs"))
			{
				string[] array = text.Split(',', StringSplitOptions.None);
				JArray jarray = new JArray();
				foreach (string s in array)
				{
					jarray.Add(int.Parse(s));
				}
				jobject[uinpceditItem.name.text] = jarray;
			}
		}
		if (UIMapEditor.<>o__190.<>p__6 == null)
		{
			UIMapEditor.<>o__190.<>p__6 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target2 = UIMapEditor.<>o__190.<>p__6.Target;
		CallSite <>p__2 = UIMapEditor.<>o__190.<>p__6;
		if (UIMapEditor.<>o__190.<>p__5 == null)
		{
			UIMapEditor.<>o__190.<>p__5 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target2(<>p__2, UIMapEditor.<>o__190.<>p__5.Target(UIMapEditor.<>o__190.<>p__5, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x00137A4C File Offset: 0x00135C4C
	public void UpdateActionEntry(string actionClassName, List<UINPCEditItem> editItems, int index)
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		JObject jobject = null;
		int num = 0;
		if (UIMapEditor.<>o__191.<>p__4 == null)
		{
			UIMapEditor.<>o__191.<>p__4 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target = UIMapEditor.<>o__191.<>p__4.Target;
		CallSite <>p__ = UIMapEditor.<>o__191.<>p__4;
		if (UIMapEditor.<>o__191.<>p__0 == null)
		{
			UIMapEditor.<>o__191.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object arg in target(<>p__, UIMapEditor.<>o__191.<>p__0.Target(UIMapEditor.<>o__191.<>p__0, obj, "actions")))
		{
			num++;
			if (UIMapEditor.<>o__191.<>p__1 == null)
			{
				UIMapEditor.<>o__191.<>p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg2 = UIMapEditor.<>o__191.<>p__1.Target(UIMapEditor.<>o__191.<>p__1, arg, "$type");
			if (UIMapEditor.<>o__191.<>p__2 == null)
			{
				UIMapEditor.<>o__191.<>p__2 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__191.<>p__2.Target(UIMapEditor.<>o__191.<>p__2, arg2) == actionClassName && num == index)
			{
				if (UIMapEditor.<>o__191.<>p__3 == null)
				{
					UIMapEditor.<>o__191.<>p__3 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
				}
				jobject = UIMapEditor.<>o__191.<>p__3.Target(UIMapEditor.<>o__191.<>p__3, arg);
				break;
			}
		}
		if (UIMapEditor.<>o__191.<>p__9 == null)
		{
			UIMapEditor.<>o__191.<>p__9 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		Func<CallSite, object, IEnumerable> target2 = UIMapEditor.<>o__191.<>p__9.Target;
		CallSite <>p__2 = UIMapEditor.<>o__191.<>p__9;
		if (UIMapEditor.<>o__191.<>p__5 == null)
		{
			UIMapEditor.<>o__191.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		foreach (object arg3 in target2(<>p__2, UIMapEditor.<>o__191.<>p__5.Target(UIMapEditor.<>o__191.<>p__5, obj, "ctaActions")))
		{
			num++;
			if (UIMapEditor.<>o__191.<>p__6 == null)
			{
				UIMapEditor.<>o__191.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			object arg4 = UIMapEditor.<>o__191.<>p__6.Target(UIMapEditor.<>o__191.<>p__6, arg3, "$type");
			if (UIMapEditor.<>o__191.<>p__7 == null)
			{
				UIMapEditor.<>o__191.<>p__7 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			if (UIMapEditor.<>o__191.<>p__7.Target(UIMapEditor.<>o__191.<>p__7, arg4) == actionClassName && num == index)
			{
				if (UIMapEditor.<>o__191.<>p__8 == null)
				{
					UIMapEditor.<>o__191.<>p__8 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
				}
				jobject = UIMapEditor.<>o__191.<>p__8.Target(UIMapEditor.<>o__191.<>p__8, arg3);
				break;
			}
		}
		if (UIMapEditor.<>o__191.<>p__12 == null)
		{
			UIMapEditor.<>o__191.<>p__12 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target3 = UIMapEditor.<>o__191.<>p__12.Target;
		CallSite <>p__3 = UIMapEditor.<>o__191.<>p__12;
		if (UIMapEditor.<>o__191.<>p__11 == null)
		{
			UIMapEditor.<>o__191.<>p__11 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target4 = UIMapEditor.<>o__191.<>p__11.Target;
		CallSite <>p__4 = UIMapEditor.<>o__191.<>p__11;
		if (UIMapEditor.<>o__191.<>p__10 == null)
		{
			UIMapEditor.<>o__191.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target3(<>p__3, target4(<>p__4, UIMapEditor.<>o__191.<>p__10.Target(UIMapEditor.<>o__191.<>p__10, obj, "exitCTActions"), null)))
		{
			if (UIMapEditor.<>o__191.<>p__17 == null)
			{
				UIMapEditor.<>o__191.<>p__17 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			Func<CallSite, object, IEnumerable> target5 = UIMapEditor.<>o__191.<>p__17.Target;
			CallSite <>p__5 = UIMapEditor.<>o__191.<>p__17;
			if (UIMapEditor.<>o__191.<>p__13 == null)
			{
				UIMapEditor.<>o__191.<>p__13 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			foreach (object arg5 in target5(<>p__5, UIMapEditor.<>o__191.<>p__13.Target(UIMapEditor.<>o__191.<>p__13, obj, "exitCTActions")))
			{
				num++;
				if (UIMapEditor.<>o__191.<>p__14 == null)
				{
					UIMapEditor.<>o__191.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg6 = UIMapEditor.<>o__191.<>p__14.Target(UIMapEditor.<>o__191.<>p__14, arg5, "$type");
				if (UIMapEditor.<>o__191.<>p__15 == null)
				{
					UIMapEditor.<>o__191.<>p__15 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__191.<>p__15.Target(UIMapEditor.<>o__191.<>p__15, arg6) == actionClassName && num == index)
				{
					if (UIMapEditor.<>o__191.<>p__16 == null)
					{
						UIMapEditor.<>o__191.<>p__16 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
					}
					jobject = UIMapEditor.<>o__191.<>p__16.Target(UIMapEditor.<>o__191.<>p__16, arg5);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__191.<>p__20 == null)
		{
			UIMapEditor.<>o__191.<>p__20 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target6 = UIMapEditor.<>o__191.<>p__20.Target;
		CallSite <>p__6 = UIMapEditor.<>o__191.<>p__20;
		if (UIMapEditor.<>o__191.<>p__19 == null)
		{
			UIMapEditor.<>o__191.<>p__19 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target7 = UIMapEditor.<>o__191.<>p__19.Target;
		CallSite <>p__7 = UIMapEditor.<>o__191.<>p__19;
		if (UIMapEditor.<>o__191.<>p__18 == null)
		{
			UIMapEditor.<>o__191.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target6(<>p__6, target7(<>p__7, UIMapEditor.<>o__191.<>p__18.Target(UIMapEditor.<>o__191.<>p__18, obj, "exitActions"), null)))
		{
			if (UIMapEditor.<>o__191.<>p__25 == null)
			{
				UIMapEditor.<>o__191.<>p__25 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			Func<CallSite, object, IEnumerable> target8 = UIMapEditor.<>o__191.<>p__25.Target;
			CallSite <>p__8 = UIMapEditor.<>o__191.<>p__25;
			if (UIMapEditor.<>o__191.<>p__21 == null)
			{
				UIMapEditor.<>o__191.<>p__21 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			foreach (object arg7 in target8(<>p__8, UIMapEditor.<>o__191.<>p__21.Target(UIMapEditor.<>o__191.<>p__21, obj, "exitActions")))
			{
				num++;
				if (UIMapEditor.<>o__191.<>p__22 == null)
				{
					UIMapEditor.<>o__191.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg8 = UIMapEditor.<>o__191.<>p__22.Target(UIMapEditor.<>o__191.<>p__22, arg7, "$type");
				if (UIMapEditor.<>o__191.<>p__23 == null)
				{
					UIMapEditor.<>o__191.<>p__23 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__191.<>p__23.Target(UIMapEditor.<>o__191.<>p__23, arg8) == actionClassName && num == index)
				{
					if (UIMapEditor.<>o__191.<>p__24 == null)
					{
						UIMapEditor.<>o__191.<>p__24 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
					}
					jobject = UIMapEditor.<>o__191.<>p__24.Target(UIMapEditor.<>o__191.<>p__24, arg7);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__191.<>p__28 == null)
		{
			UIMapEditor.<>o__191.<>p__28 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target9 = UIMapEditor.<>o__191.<>p__28.Target;
		CallSite <>p__9 = UIMapEditor.<>o__191.<>p__28;
		if (UIMapEditor.<>o__191.<>p__27 == null)
		{
			UIMapEditor.<>o__191.<>p__27 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target10 = UIMapEditor.<>o__191.<>p__27.Target;
		CallSite <>p__10 = UIMapEditor.<>o__191.<>p__27;
		if (UIMapEditor.<>o__191.<>p__26 == null)
		{
			UIMapEditor.<>o__191.<>p__26 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target9(<>p__9, target10(<>p__10, UIMapEditor.<>o__191.<>p__26.Target(UIMapEditor.<>o__191.<>p__26, obj, "stayCTActions"), null)))
		{
			if (UIMapEditor.<>o__191.<>p__33 == null)
			{
				UIMapEditor.<>o__191.<>p__33 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			Func<CallSite, object, IEnumerable> target11 = UIMapEditor.<>o__191.<>p__33.Target;
			CallSite <>p__11 = UIMapEditor.<>o__191.<>p__33;
			if (UIMapEditor.<>o__191.<>p__29 == null)
			{
				UIMapEditor.<>o__191.<>p__29 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			foreach (object arg9 in target11(<>p__11, UIMapEditor.<>o__191.<>p__29.Target(UIMapEditor.<>o__191.<>p__29, obj, "stayCTActions")))
			{
				num++;
				if (UIMapEditor.<>o__191.<>p__30 == null)
				{
					UIMapEditor.<>o__191.<>p__30 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg10 = UIMapEditor.<>o__191.<>p__30.Target(UIMapEditor.<>o__191.<>p__30, arg9, "$type");
				if (UIMapEditor.<>o__191.<>p__31 == null)
				{
					UIMapEditor.<>o__191.<>p__31 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__191.<>p__31.Target(UIMapEditor.<>o__191.<>p__31, arg10) == actionClassName && num == index)
				{
					if (UIMapEditor.<>o__191.<>p__32 == null)
					{
						UIMapEditor.<>o__191.<>p__32 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
					}
					jobject = UIMapEditor.<>o__191.<>p__32.Target(UIMapEditor.<>o__191.<>p__32, arg9);
					break;
				}
			}
		}
		if (UIMapEditor.<>o__191.<>p__36 == null)
		{
			UIMapEditor.<>o__191.<>p__36 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target12 = UIMapEditor.<>o__191.<>p__36.Target;
		CallSite <>p__12 = UIMapEditor.<>o__191.<>p__36;
		if (UIMapEditor.<>o__191.<>p__35 == null)
		{
			UIMapEditor.<>o__191.<>p__35 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target13 = UIMapEditor.<>o__191.<>p__35.Target;
		CallSite <>p__13 = UIMapEditor.<>o__191.<>p__35;
		if (UIMapEditor.<>o__191.<>p__34 == null)
		{
			UIMapEditor.<>o__191.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target12(<>p__12, target13(<>p__13, UIMapEditor.<>o__191.<>p__34.Target(UIMapEditor.<>o__191.<>p__34, obj, "stayActions"), null)))
		{
			if (UIMapEditor.<>o__191.<>p__41 == null)
			{
				UIMapEditor.<>o__191.<>p__41 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			Func<CallSite, object, IEnumerable> target14 = UIMapEditor.<>o__191.<>p__41.Target;
			CallSite <>p__14 = UIMapEditor.<>o__191.<>p__41;
			if (UIMapEditor.<>o__191.<>p__37 == null)
			{
				UIMapEditor.<>o__191.<>p__37 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			foreach (object arg11 in target14(<>p__14, UIMapEditor.<>o__191.<>p__37.Target(UIMapEditor.<>o__191.<>p__37, obj, "stayActions")))
			{
				num++;
				if (UIMapEditor.<>o__191.<>p__38 == null)
				{
					UIMapEditor.<>o__191.<>p__38 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				object arg12 = UIMapEditor.<>o__191.<>p__38.Target(UIMapEditor.<>o__191.<>p__38, arg11, "$type");
				if (UIMapEditor.<>o__191.<>p__39 == null)
				{
					UIMapEditor.<>o__191.<>p__39 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				if (UIMapEditor.<>o__191.<>p__39.Target(UIMapEditor.<>o__191.<>p__39, arg12) == actionClassName && num == index)
				{
					if (UIMapEditor.<>o__191.<>p__40 == null)
					{
						UIMapEditor.<>o__191.<>p__40 = CallSite<Func<CallSite, object, JObject>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(JObject), typeof(UIMapEditor)));
					}
					jobject = UIMapEditor.<>o__191.<>p__40.Target(UIMapEditor.<>o__191.<>p__40, arg11);
					break;
				}
			}
		}
		foreach (UINPCEditItem uinpceditItem in editItems)
		{
			string value;
			switch (uinpceditItem.type)
			{
			case 0:
			case 3:
				value = uinpceditItem.GetTextValue();
				break;
			case 1:
				value = (uinpceditItem.GetCheckValue() ? "true" : "false");
				break;
			case 2:
				value = uinpceditItem.GetDropValue();
				break;
			default:
				value = "";
				break;
			}
			int machineID;
			if (uinpceditItem.name.text == "MachineID" && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				value = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject[uinpceditItem.name.text] = value;
		}
		if (UIMapEditor.<>o__191.<>p__43 == null)
		{
			UIMapEditor.<>o__191.<>p__43 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target15 = UIMapEditor.<>o__191.<>p__43.Target;
		CallSite <>p__15 = UIMapEditor.<>o__191.<>p__43;
		if (UIMapEditor.<>o__191.<>p__42 == null)
		{
			UIMapEditor.<>o__191.<>p__42 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target15(<>p__15, UIMapEditor.<>o__191.<>p__42.Target(UIMapEditor.<>o__191.<>p__42, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x00138AF8 File Offset: 0x00136CF8
	public void UpdateMachineDetails()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		if (this.MachineTypeDropDownList.value.Trim() == "")
		{
			return;
		}
		if (this.EditMachineChosenAssetName == null || this.EditMachineChosenAssetName.Trim().Length < 1 || this.AssetBundleInput.textField.value == null || this.AssetBundleInput.textField.value.Trim().Length < 1)
		{
			Debug.LogError("ERROR: Asset Name and Asset Bundle cannot be empty!");
			return;
		}
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__192.<>p__1 == null)
		{
			UIMapEditor.<>o__192.<>p__1 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target = UIMapEditor.<>o__192.<>p__1.Target;
		CallSite <>p__ = UIMapEditor.<>o__192.<>p__1;
		if (UIMapEditor.<>o__192.<>p__0 == null)
		{
			UIMapEditor.<>o__192.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target(<>p__, UIMapEditor.<>o__192.<>p__0.Target(UIMapEditor.<>o__192.<>p__0, obj, "UniqueID")).Value = int.Parse(UIMapEditor.retainer["UniqueID"]);
		if (UIMapEditor.<>o__192.<>p__3 == null)
		{
			UIMapEditor.<>o__192.<>p__3 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target2 = UIMapEditor.<>o__192.<>p__3.Target;
		CallSite <>p__2 = UIMapEditor.<>o__192.<>p__3;
		if (UIMapEditor.<>o__192.<>p__2 == null)
		{
			UIMapEditor.<>o__192.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target2(<>p__2, UIMapEditor.<>o__192.<>p__2.Target(UIMapEditor.<>o__192.<>p__2, obj, "AssetBundle")).Value = this.AssetBundleInput.textField.value;
		if (UIMapEditor.<>o__192.<>p__5 == null)
		{
			UIMapEditor.<>o__192.<>p__5 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target3 = UIMapEditor.<>o__192.<>p__5.Target;
		CallSite <>p__3 = UIMapEditor.<>o__192.<>p__5;
		if (UIMapEditor.<>o__192.<>p__4 == null)
		{
			UIMapEditor.<>o__192.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target3(<>p__3, UIMapEditor.<>o__192.<>p__4.Target(UIMapEditor.<>o__192.<>p__4, obj, "AssetName")).Value = this.EditMachineChosenAssetName;
		if (UIMapEditor.<>o__192.<>p__7 == null)
		{
			UIMapEditor.<>o__192.<>p__7 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target4 = UIMapEditor.<>o__192.<>p__7.Target;
		CallSite <>p__4 = UIMapEditor.<>o__192.<>p__7;
		if (UIMapEditor.<>o__192.<>p__6 == null)
		{
			UIMapEditor.<>o__192.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target4(<>p__4, UIMapEditor.<>o__192.<>p__6.Target(UIMapEditor.<>o__192.<>p__6, obj, "MachineName")).Value = this.MachineNameInput.largeTextField.value;
		if (UIMapEditor.<>o__192.<>p__9 == null)
		{
			UIMapEditor.<>o__192.<>p__9 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target5 = UIMapEditor.<>o__192.<>p__9.Target;
		CallSite <>p__5 = UIMapEditor.<>o__192.<>p__9;
		if (UIMapEditor.<>o__192.<>p__8 == null)
		{
			UIMapEditor.<>o__192.<>p__8 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target5(<>p__5, UIMapEditor.<>o__192.<>p__8.Target(UIMapEditor.<>o__192.<>p__8, obj, "machineType")).Value = this.MachineTypeDropDownList.value;
		if (UIMapEditor.<>o__192.<>p__11 == null)
		{
			UIMapEditor.<>o__192.<>p__11 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target6 = UIMapEditor.<>o__192.<>p__11.Target;
		CallSite <>p__6 = UIMapEditor.<>o__192.<>p__11;
		if (UIMapEditor.<>o__192.<>p__10 == null)
		{
			UIMapEditor.<>o__192.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target6(<>p__6, UIMapEditor.<>o__192.<>p__10.Target(UIMapEditor.<>o__192.<>p__10, obj, "respawnTime")).Value = Convert.ToInt32(this.RespawnTimeInput.GetTextValue());
		if (UIMapEditor.<>o__192.<>p__13 == null)
		{
			UIMapEditor.<>o__192.<>p__13 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target7 = UIMapEditor.<>o__192.<>p__13.Target;
		CallSite <>p__7 = UIMapEditor.<>o__192.<>p__13;
		if (UIMapEditor.<>o__192.<>p__12 == null)
		{
			UIMapEditor.<>o__192.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target7(<>p__7, UIMapEditor.<>o__192.<>p__12.Target(UIMapEditor.<>o__192.<>p__12, obj, "combatBlocked")).Value = this.CombatBlockedInput.GetCheckValue();
		if (UIMapEditor.<>o__192.<>p__15 == null)
		{
			UIMapEditor.<>o__192.<>p__15 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target8 = UIMapEditor.<>o__192.<>p__15.Target;
		CallSite <>p__8 = UIMapEditor.<>o__192.<>p__15;
		if (UIMapEditor.<>o__192.<>p__14 == null)
		{
			UIMapEditor.<>o__192.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target8(<>p__8, UIMapEditor.<>o__192.<>p__14.Target(UIMapEditor.<>o__192.<>p__14, obj, "changeState")).Value = this.ChangeStateInput.GetCheckValue();
		if (UIMapEditor.<>o__192.<>p__17 == null)
		{
			UIMapEditor.<>o__192.<>p__17 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target9 = UIMapEditor.<>o__192.<>p__17.Target;
		CallSite <>p__9 = UIMapEditor.<>o__192.<>p__17;
		if (UIMapEditor.<>o__192.<>p__16 == null)
		{
			UIMapEditor.<>o__192.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target9(<>p__9, UIMapEditor.<>o__192.<>p__16.Target(UIMapEditor.<>o__192.<>p__16, obj, "ScaleX")).Value = float.Parse(this.EditMachineScaleX.value);
		if (UIMapEditor.<>o__192.<>p__19 == null)
		{
			UIMapEditor.<>o__192.<>p__19 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target10 = UIMapEditor.<>o__192.<>p__19.Target;
		CallSite <>p__10 = UIMapEditor.<>o__192.<>p__19;
		if (UIMapEditor.<>o__192.<>p__18 == null)
		{
			UIMapEditor.<>o__192.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target10(<>p__10, UIMapEditor.<>o__192.<>p__18.Target(UIMapEditor.<>o__192.<>p__18, obj, "ScaleY")).Value = float.Parse(this.EditMachineScaleY.value);
		if (UIMapEditor.<>o__192.<>p__21 == null)
		{
			UIMapEditor.<>o__192.<>p__21 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target11 = UIMapEditor.<>o__192.<>p__21.Target;
		CallSite <>p__11 = UIMapEditor.<>o__192.<>p__21;
		if (UIMapEditor.<>o__192.<>p__20 == null)
		{
			UIMapEditor.<>o__192.<>p__20 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target11(<>p__11, UIMapEditor.<>o__192.<>p__20.Target(UIMapEditor.<>o__192.<>p__20, obj, "ScaleZ")).Value = float.Parse(this.EditMachineScaleZ.value);
		if (UIMapEditor.<>o__192.<>p__24 == null)
		{
			UIMapEditor.<>o__192.<>p__24 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target12 = UIMapEditor.<>o__192.<>p__24.Target;
		CallSite <>p__12 = UIMapEditor.<>o__192.<>p__24;
		if (UIMapEditor.<>o__192.<>p__23 == null)
		{
			UIMapEditor.<>o__192.<>p__23 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target13 = UIMapEditor.<>o__192.<>p__23.Target;
		CallSite <>p__13 = UIMapEditor.<>o__192.<>p__23;
		if (UIMapEditor.<>o__192.<>p__22 == null)
		{
			UIMapEditor.<>o__192.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target12(<>p__12, target13(<>p__13, UIMapEditor.<>o__192.<>p__22.Target(UIMapEditor.<>o__192.<>p__22, obj, "Distance"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__25 == null)
			{
				UIMapEditor.<>o__192.<>p__25 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__25.Target(UIMapEditor.<>o__192.<>p__25, obj, "Distance", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__27 == null)
		{
			UIMapEditor.<>o__192.<>p__27 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target14 = UIMapEditor.<>o__192.<>p__27.Target;
		CallSite <>p__14 = UIMapEditor.<>o__192.<>p__27;
		if (UIMapEditor.<>o__192.<>p__26 == null)
		{
			UIMapEditor.<>o__192.<>p__26 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target14(<>p__14, UIMapEditor.<>o__192.<>p__26.Target(UIMapEditor.<>o__192.<>p__26, obj, "Distance")).Value = float.Parse(this.EditMachineDistance.value);
		if (UIMapEditor.<>o__192.<>p__30 == null)
		{
			UIMapEditor.<>o__192.<>p__30 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target15 = UIMapEditor.<>o__192.<>p__30.Target;
		CallSite <>p__15 = UIMapEditor.<>o__192.<>p__30;
		if (UIMapEditor.<>o__192.<>p__29 == null)
		{
			UIMapEditor.<>o__192.<>p__29 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target16 = UIMapEditor.<>o__192.<>p__29.Target;
		CallSite <>p__16 = UIMapEditor.<>o__192.<>p__29;
		if (UIMapEditor.<>o__192.<>p__28 == null)
		{
			UIMapEditor.<>o__192.<>p__28 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target15(<>p__15, target16(<>p__16, UIMapEditor.<>o__192.<>p__28.Target(UIMapEditor.<>o__192.<>p__28, obj, "Animation"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__31 == null)
			{
				UIMapEditor.<>o__192.<>p__31 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__31.Target(UIMapEditor.<>o__192.<>p__31, obj, "Animation", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__33 == null)
		{
			UIMapEditor.<>o__192.<>p__33 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target17 = UIMapEditor.<>o__192.<>p__33.Target;
		CallSite <>p__17 = UIMapEditor.<>o__192.<>p__33;
		if (UIMapEditor.<>o__192.<>p__32 == null)
		{
			UIMapEditor.<>o__192.<>p__32 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target17(<>p__17, UIMapEditor.<>o__192.<>p__32.Target(UIMapEditor.<>o__192.<>p__32, obj, "Animation")).Value = this.EditMachineAnimation.value.Trim();
		if (UIMapEditor.<>o__192.<>p__36 == null)
		{
			UIMapEditor.<>o__192.<>p__36 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target18 = UIMapEditor.<>o__192.<>p__36.Target;
		CallSite <>p__18 = UIMapEditor.<>o__192.<>p__36;
		if (UIMapEditor.<>o__192.<>p__35 == null)
		{
			UIMapEditor.<>o__192.<>p__35 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target19 = UIMapEditor.<>o__192.<>p__35.Target;
		CallSite <>p__19 = UIMapEditor.<>o__192.<>p__35;
		if (UIMapEditor.<>o__192.<>p__34 == null)
		{
			UIMapEditor.<>o__192.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target18(<>p__18, target19(<>p__19, UIMapEditor.<>o__192.<>p__34.Target(UIMapEditor.<>o__192.<>p__34, obj, "SFX"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__37 == null)
			{
				UIMapEditor.<>o__192.<>p__37 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__37.Target(UIMapEditor.<>o__192.<>p__37, obj, "SFX", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__39 == null)
		{
			UIMapEditor.<>o__192.<>p__39 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target20 = UIMapEditor.<>o__192.<>p__39.Target;
		CallSite <>p__20 = UIMapEditor.<>o__192.<>p__39;
		if (UIMapEditor.<>o__192.<>p__38 == null)
		{
			UIMapEditor.<>o__192.<>p__38 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target20(<>p__20, UIMapEditor.<>o__192.<>p__38.Target(UIMapEditor.<>o__192.<>p__38, obj, "SFX")).Value = this.EditMachineSFX.value.Trim();
		if (UIMapEditor.<>o__192.<>p__42 == null)
		{
			UIMapEditor.<>o__192.<>p__42 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target21 = UIMapEditor.<>o__192.<>p__42.Target;
		CallSite <>p__21 = UIMapEditor.<>o__192.<>p__42;
		if (UIMapEditor.<>o__192.<>p__41 == null)
		{
			UIMapEditor.<>o__192.<>p__41 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target22 = UIMapEditor.<>o__192.<>p__41.Target;
		CallSite <>p__22 = UIMapEditor.<>o__192.<>p__41;
		if (UIMapEditor.<>o__192.<>p__40 == null)
		{
			UIMapEditor.<>o__192.<>p__40 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target21(<>p__21, target22(<>p__22, UIMapEditor.<>o__192.<>p__40.Target(UIMapEditor.<>o__192.<>p__40, obj, "toggleMode"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__43 == null)
			{
				UIMapEditor.<>o__192.<>p__43 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__43.Target(UIMapEditor.<>o__192.<>p__43, obj, "toggleMode", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__45 == null)
		{
			UIMapEditor.<>o__192.<>p__45 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target23 = UIMapEditor.<>o__192.<>p__45.Target;
		CallSite <>p__23 = UIMapEditor.<>o__192.<>p__45;
		if (UIMapEditor.<>o__192.<>p__44 == null)
		{
			UIMapEditor.<>o__192.<>p__44 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target23(<>p__23, UIMapEditor.<>o__192.<>p__44.Target(UIMapEditor.<>o__192.<>p__44, obj, "toggleMode")).Value = this.ToggleModeDropDownList.value;
		if (UIMapEditor.<>o__192.<>p__48 == null)
		{
			UIMapEditor.<>o__192.<>p__48 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target24 = UIMapEditor.<>o__192.<>p__48.Target;
		CallSite <>p__24 = UIMapEditor.<>o__192.<>p__48;
		if (UIMapEditor.<>o__192.<>p__47 == null)
		{
			UIMapEditor.<>o__192.<>p__47 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target25 = UIMapEditor.<>o__192.<>p__47.Target;
		CallSite <>p__25 = UIMapEditor.<>o__192.<>p__47;
		if (UIMapEditor.<>o__192.<>p__46 == null)
		{
			UIMapEditor.<>o__192.<>p__46 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target24(<>p__24, target25(<>p__25, UIMapEditor.<>o__192.<>p__46.Target(UIMapEditor.<>o__192.<>p__46, obj, "collisionMode"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__49 == null)
			{
				UIMapEditor.<>o__192.<>p__49 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__49.Target(UIMapEditor.<>o__192.<>p__49, obj, "collisionMode", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__51 == null)
		{
			UIMapEditor.<>o__192.<>p__51 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target26 = UIMapEditor.<>o__192.<>p__51.Target;
		CallSite <>p__26 = UIMapEditor.<>o__192.<>p__51;
		if (UIMapEditor.<>o__192.<>p__50 == null)
		{
			UIMapEditor.<>o__192.<>p__50 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target26(<>p__26, UIMapEditor.<>o__192.<>p__50.Target(UIMapEditor.<>o__192.<>p__50, obj, "collisionMode")).Value = this.CollisionModeDropDownList.value;
		if (UIMapEditor.<>o__192.<>p__54 == null)
		{
			UIMapEditor.<>o__192.<>p__54 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target27 = UIMapEditor.<>o__192.<>p__54.Target;
		CallSite <>p__27 = UIMapEditor.<>o__192.<>p__54;
		if (UIMapEditor.<>o__192.<>p__53 == null)
		{
			UIMapEditor.<>o__192.<>p__53 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target28 = UIMapEditor.<>o__192.<>p__53.Target;
		CallSite <>p__28 = UIMapEditor.<>o__192.<>p__53;
		if (UIMapEditor.<>o__192.<>p__52 == null)
		{
			UIMapEditor.<>o__192.<>p__52 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target27(<>p__27, target28(<>p__28, UIMapEditor.<>o__192.<>p__52.Target(UIMapEditor.<>o__192.<>p__52, obj, "CastAnimation"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__55 == null)
			{
				UIMapEditor.<>o__192.<>p__55 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__55.Target(UIMapEditor.<>o__192.<>p__55, obj, "CastAnimation", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__57 == null)
		{
			UIMapEditor.<>o__192.<>p__57 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target29 = UIMapEditor.<>o__192.<>p__57.Target;
		CallSite <>p__29 = UIMapEditor.<>o__192.<>p__57;
		if (UIMapEditor.<>o__192.<>p__56 == null)
		{
			UIMapEditor.<>o__192.<>p__56 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target29(<>p__29, UIMapEditor.<>o__192.<>p__56.Target(UIMapEditor.<>o__192.<>p__56, obj, "CastAnimation")).Value = this.EditMachineCastAnimation.value.Trim();
		if (UIMapEditor.<>o__192.<>p__60 == null)
		{
			UIMapEditor.<>o__192.<>p__60 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target30 = UIMapEditor.<>o__192.<>p__60.Target;
		CallSite <>p__30 = UIMapEditor.<>o__192.<>p__60;
		if (UIMapEditor.<>o__192.<>p__59 == null)
		{
			UIMapEditor.<>o__192.<>p__59 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target31 = UIMapEditor.<>o__192.<>p__59.Target;
		CallSite <>p__31 = UIMapEditor.<>o__192.<>p__59;
		if (UIMapEditor.<>o__192.<>p__58 == null)
		{
			UIMapEditor.<>o__192.<>p__58 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target30(<>p__30, target31(<>p__31, UIMapEditor.<>o__192.<>p__58.Target(UIMapEditor.<>o__192.<>p__58, obj, "CastMessage"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__61 == null)
			{
				UIMapEditor.<>o__192.<>p__61 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__61.Target(UIMapEditor.<>o__192.<>p__61, obj, "CastMessage", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__63 == null)
		{
			UIMapEditor.<>o__192.<>p__63 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target32 = UIMapEditor.<>o__192.<>p__63.Target;
		CallSite <>p__32 = UIMapEditor.<>o__192.<>p__63;
		if (UIMapEditor.<>o__192.<>p__62 == null)
		{
			UIMapEditor.<>o__192.<>p__62 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target32(<>p__32, UIMapEditor.<>o__192.<>p__62.Target(UIMapEditor.<>o__192.<>p__62, obj, "CastMessage")).Value = this.EditMachineCastMessage.value.Trim();
		if (UIMapEditor.<>o__192.<>p__66 == null)
		{
			UIMapEditor.<>o__192.<>p__66 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target33 = UIMapEditor.<>o__192.<>p__66.Target;
		CallSite <>p__33 = UIMapEditor.<>o__192.<>p__66;
		if (UIMapEditor.<>o__192.<>p__65 == null)
		{
			UIMapEditor.<>o__192.<>p__65 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target34 = UIMapEditor.<>o__192.<>p__65.Target;
		CallSite <>p__34 = UIMapEditor.<>o__192.<>p__65;
		if (UIMapEditor.<>o__192.<>p__64 == null)
		{
			UIMapEditor.<>o__192.<>p__64 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target33(<>p__33, target34(<>p__34, UIMapEditor.<>o__192.<>p__64.Target(UIMapEditor.<>o__192.<>p__64, obj, "CastTime"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__67 == null)
			{
				UIMapEditor.<>o__192.<>p__67 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__67.Target(UIMapEditor.<>o__192.<>p__67, obj, "CastTime", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__69 == null)
		{
			UIMapEditor.<>o__192.<>p__69 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target35 = UIMapEditor.<>o__192.<>p__69.Target;
		CallSite <>p__35 = UIMapEditor.<>o__192.<>p__69;
		if (UIMapEditor.<>o__192.<>p__68 == null)
		{
			UIMapEditor.<>o__192.<>p__68 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target35(<>p__35, UIMapEditor.<>o__192.<>p__68.Target(UIMapEditor.<>o__192.<>p__68, obj, "CastTime")).Value = this.EditMachineCastTime.value.Trim();
		if (UIMapEditor.<>o__192.<>p__72 == null)
		{
			UIMapEditor.<>o__192.<>p__72 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target36 = UIMapEditor.<>o__192.<>p__72.Target;
		CallSite <>p__36 = UIMapEditor.<>o__192.<>p__72;
		if (UIMapEditor.<>o__192.<>p__71 == null)
		{
			UIMapEditor.<>o__192.<>p__71 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target37 = UIMapEditor.<>o__192.<>p__71.Target;
		CallSite <>p__37 = UIMapEditor.<>o__192.<>p__71;
		if (UIMapEditor.<>o__192.<>p__70 == null)
		{
			UIMapEditor.<>o__192.<>p__70 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target36(<>p__36, target37(<>p__37, UIMapEditor.<>o__192.<>p__70.Target(UIMapEditor.<>o__192.<>p__70, obj, "HideCastBar"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__73 == null)
			{
				UIMapEditor.<>o__192.<>p__73 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__73.Target(UIMapEditor.<>o__192.<>p__73, obj, "HideCastBar", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__75 == null)
		{
			UIMapEditor.<>o__192.<>p__75 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target38 = UIMapEditor.<>o__192.<>p__75.Target;
		CallSite <>p__38 = UIMapEditor.<>o__192.<>p__75;
		if (UIMapEditor.<>o__192.<>p__74 == null)
		{
			UIMapEditor.<>o__192.<>p__74 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target38(<>p__38, UIMapEditor.<>o__192.<>p__74.Target(UIMapEditor.<>o__192.<>p__74, obj, "HideCastBar")).Value = this.EditMachineHideCastBarInput.GetCheckValue();
		if (UIMapEditor.<>o__192.<>p__78 == null)
		{
			UIMapEditor.<>o__192.<>p__78 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target39 = UIMapEditor.<>o__192.<>p__78.Target;
		CallSite <>p__39 = UIMapEditor.<>o__192.<>p__78;
		if (UIMapEditor.<>o__192.<>p__77 == null)
		{
			UIMapEditor.<>o__192.<>p__77 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target40 = UIMapEditor.<>o__192.<>p__77.Target;
		CallSite <>p__40 = UIMapEditor.<>o__192.<>p__77;
		if (UIMapEditor.<>o__192.<>p__76 == null)
		{
			UIMapEditor.<>o__192.<>p__76 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target39(<>p__39, target40(<>p__40, UIMapEditor.<>o__192.<>p__76.Target(UIMapEditor.<>o__192.<>p__76, obj, "DismountX"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__79 == null)
			{
				UIMapEditor.<>o__192.<>p__79 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__79.Target(UIMapEditor.<>o__192.<>p__79, obj, "DismountX", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__81 == null)
		{
			UIMapEditor.<>o__192.<>p__81 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target41 = UIMapEditor.<>o__192.<>p__81.Target;
		CallSite <>p__41 = UIMapEditor.<>o__192.<>p__81;
		if (UIMapEditor.<>o__192.<>p__80 == null)
		{
			UIMapEditor.<>o__192.<>p__80 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target41(<>p__41, UIMapEditor.<>o__192.<>p__80.Target(UIMapEditor.<>o__192.<>p__80, obj, "DismountX")).Value = this.EditMachineDismountX.value.Trim();
		if (UIMapEditor.<>o__192.<>p__84 == null)
		{
			UIMapEditor.<>o__192.<>p__84 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target42 = UIMapEditor.<>o__192.<>p__84.Target;
		CallSite <>p__42 = UIMapEditor.<>o__192.<>p__84;
		if (UIMapEditor.<>o__192.<>p__83 == null)
		{
			UIMapEditor.<>o__192.<>p__83 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target43 = UIMapEditor.<>o__192.<>p__83.Target;
		CallSite <>p__43 = UIMapEditor.<>o__192.<>p__83;
		if (UIMapEditor.<>o__192.<>p__82 == null)
		{
			UIMapEditor.<>o__192.<>p__82 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target42(<>p__42, target43(<>p__43, UIMapEditor.<>o__192.<>p__82.Target(UIMapEditor.<>o__192.<>p__82, obj, "DismountY"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__85 == null)
			{
				UIMapEditor.<>o__192.<>p__85 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__85.Target(UIMapEditor.<>o__192.<>p__85, obj, "DismountY", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__87 == null)
		{
			UIMapEditor.<>o__192.<>p__87 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target44 = UIMapEditor.<>o__192.<>p__87.Target;
		CallSite <>p__44 = UIMapEditor.<>o__192.<>p__87;
		if (UIMapEditor.<>o__192.<>p__86 == null)
		{
			UIMapEditor.<>o__192.<>p__86 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target44(<>p__44, UIMapEditor.<>o__192.<>p__86.Target(UIMapEditor.<>o__192.<>p__86, obj, "DismountY")).Value = this.EditMachineDismountY.value.Trim();
		if (UIMapEditor.<>o__192.<>p__90 == null)
		{
			UIMapEditor.<>o__192.<>p__90 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target45 = UIMapEditor.<>o__192.<>p__90.Target;
		CallSite <>p__45 = UIMapEditor.<>o__192.<>p__90;
		if (UIMapEditor.<>o__192.<>p__89 == null)
		{
			UIMapEditor.<>o__192.<>p__89 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target46 = UIMapEditor.<>o__192.<>p__89.Target;
		CallSite <>p__46 = UIMapEditor.<>o__192.<>p__89;
		if (UIMapEditor.<>o__192.<>p__88 == null)
		{
			UIMapEditor.<>o__192.<>p__88 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target45(<>p__45, target46(<>p__46, UIMapEditor.<>o__192.<>p__88.Target(UIMapEditor.<>o__192.<>p__88, obj, "DismountZ"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__91 == null)
			{
				UIMapEditor.<>o__192.<>p__91 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__91.Target(UIMapEditor.<>o__192.<>p__91, obj, "DismountZ", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__93 == null)
		{
			UIMapEditor.<>o__192.<>p__93 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target47 = UIMapEditor.<>o__192.<>p__93.Target;
		CallSite <>p__47 = UIMapEditor.<>o__192.<>p__93;
		if (UIMapEditor.<>o__192.<>p__92 == null)
		{
			UIMapEditor.<>o__192.<>p__92 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target47(<>p__47, UIMapEditor.<>o__192.<>p__92.Target(UIMapEditor.<>o__192.<>p__92, obj, "DismountZ")).Value = this.EditMachineDismountZ.value.Trim();
		if (UIMapEditor.<>o__192.<>p__96 == null)
		{
			UIMapEditor.<>o__192.<>p__96 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target48 = UIMapEditor.<>o__192.<>p__96.Target;
		CallSite <>p__48 = UIMapEditor.<>o__192.<>p__96;
		if (UIMapEditor.<>o__192.<>p__95 == null)
		{
			UIMapEditor.<>o__192.<>p__95 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target49 = UIMapEditor.<>o__192.<>p__95.Target;
		CallSite <>p__49 = UIMapEditor.<>o__192.<>p__95;
		if (UIMapEditor.<>o__192.<>p__94 == null)
		{
			UIMapEditor.<>o__192.<>p__94 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target48(<>p__48, target49(<>p__49, UIMapEditor.<>o__192.<>p__94.Target(UIMapEditor.<>o__192.<>p__94, obj, "DismountRotation"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__97 == null)
			{
				UIMapEditor.<>o__192.<>p__97 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__97.Target(UIMapEditor.<>o__192.<>p__97, obj, "DismountRotation", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__99 == null)
		{
			UIMapEditor.<>o__192.<>p__99 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target50 = UIMapEditor.<>o__192.<>p__99.Target;
		CallSite <>p__50 = UIMapEditor.<>o__192.<>p__99;
		if (UIMapEditor.<>o__192.<>p__98 == null)
		{
			UIMapEditor.<>o__192.<>p__98 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target50(<>p__50, UIMapEditor.<>o__192.<>p__98.Target(UIMapEditor.<>o__192.<>p__98, obj, "DismountRotation")).Value = this.EditMachineDismountRotation.value.Trim();
		if (UIMapEditor.<>o__192.<>p__102 == null)
		{
			UIMapEditor.<>o__192.<>p__102 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target51 = UIMapEditor.<>o__192.<>p__102.Target;
		CallSite <>p__51 = UIMapEditor.<>o__192.<>p__102;
		if (UIMapEditor.<>o__192.<>p__101 == null)
		{
			UIMapEditor.<>o__192.<>p__101 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target52 = UIMapEditor.<>o__192.<>p__101.Target;
		CallSite <>p__52 = UIMapEditor.<>o__192.<>p__101;
		if (UIMapEditor.<>o__192.<>p__100 == null)
		{
			UIMapEditor.<>o__192.<>p__100 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target51(<>p__51, target52(<>p__52, UIMapEditor.<>o__192.<>p__100.Target(UIMapEditor.<>o__192.<>p__100, obj, "State"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__103 == null)
			{
				UIMapEditor.<>o__192.<>p__103 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__103.Target(UIMapEditor.<>o__192.<>p__103, obj, "State", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__105 == null)
		{
			UIMapEditor.<>o__192.<>p__105 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target53 = UIMapEditor.<>o__192.<>p__105.Target;
		CallSite <>p__53 = UIMapEditor.<>o__192.<>p__105;
		if (UIMapEditor.<>o__192.<>p__104 == null)
		{
			UIMapEditor.<>o__192.<>p__104 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target53(<>p__53, UIMapEditor.<>o__192.<>p__104.Target(UIMapEditor.<>o__192.<>p__104, obj, "State")).Value = this.EditMachineStateInput.GetCheckValue();
		if (UIMapEditor.<>o__192.<>p__108 == null)
		{
			UIMapEditor.<>o__192.<>p__108 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target54 = UIMapEditor.<>o__192.<>p__108.Target;
		CallSite <>p__54 = UIMapEditor.<>o__192.<>p__108;
		if (UIMapEditor.<>o__192.<>p__107 == null)
		{
			UIMapEditor.<>o__192.<>p__107 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target55 = UIMapEditor.<>o__192.<>p__107.Target;
		CallSite <>p__55 = UIMapEditor.<>o__192.<>p__107;
		if (UIMapEditor.<>o__192.<>p__106 == null)
		{
			UIMapEditor.<>o__192.<>p__106 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target54(<>p__54, target55(<>p__55, UIMapEditor.<>o__192.<>p__106.Target(UIMapEditor.<>o__192.<>p__106, obj, "IsClientTriggerable"), null)))
		{
			if (UIMapEditor.<>o__192.<>p__109 == null)
			{
				UIMapEditor.<>o__192.<>p__109 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__192.<>p__109.Target(UIMapEditor.<>o__192.<>p__109, obj, "IsClientTriggerable", new JValue(""));
		}
		if (UIMapEditor.<>o__192.<>p__111 == null)
		{
			UIMapEditor.<>o__192.<>p__111 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target56 = UIMapEditor.<>o__192.<>p__111.Target;
		CallSite <>p__56 = UIMapEditor.<>o__192.<>p__111;
		if (UIMapEditor.<>o__192.<>p__110 == null)
		{
			UIMapEditor.<>o__192.<>p__110 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		target56(<>p__56, UIMapEditor.<>o__192.<>p__110.Target(UIMapEditor.<>o__192.<>p__110, obj, "IsClientTriggerable")).Value = this.EditMachineIsClientTriggerable.GetCheckValue();
		this.selectedMapEntityItem.entity.Position.x = float.Parse(this.EditMachinePosX.value);
		this.selectedMapEntityItem.entity.Position.y = float.Parse(this.EditMachinePosY.value);
		this.selectedMapEntityItem.entity.Position.z = float.Parse(this.EditMachinePosZ.value);
		this.selectedMapEntityItem.entity.RotationY = (float)int.Parse(this.EditMachineRotY.value);
		if (UIMapEditor.<>o__192.<>p__113 == null)
		{
			UIMapEditor.<>o__192.<>p__113 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target57 = UIMapEditor.<>o__192.<>p__113.Target;
		CallSite <>p__57 = UIMapEditor.<>o__192.<>p__113;
		if (UIMapEditor.<>o__192.<>p__112 == null)
		{
			UIMapEditor.<>o__192.<>p__112 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target57(<>p__57, UIMapEditor.<>o__192.<>p__112.Target(UIMapEditor.<>o__192.<>p__112, obj, "machineType")).Replace(" ", "").Equals("ResourceMachine"))
		{
			if (UIMapEditor.<>o__192.<>p__116 == null)
			{
				UIMapEditor.<>o__192.<>p__116 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target58 = UIMapEditor.<>o__192.<>p__116.Target;
			CallSite <>p__58 = UIMapEditor.<>o__192.<>p__116;
			if (UIMapEditor.<>o__192.<>p__115 == null)
			{
				UIMapEditor.<>o__192.<>p__115 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target59 = UIMapEditor.<>o__192.<>p__115.Target;
			CallSite <>p__59 = UIMapEditor.<>o__192.<>p__115;
			if (UIMapEditor.<>o__192.<>p__114 == null)
			{
				UIMapEditor.<>o__192.<>p__114 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target58(<>p__58, target59(<>p__59, UIMapEditor.<>o__192.<>p__114.Target(UIMapEditor.<>o__192.<>p__114, obj, "TradeSkillType"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__117 == null)
				{
					UIMapEditor.<>o__192.<>p__117 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__117.Target(UIMapEditor.<>o__192.<>p__117, obj, "TradeSkillType", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__119 == null)
			{
				UIMapEditor.<>o__192.<>p__119 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target60 = UIMapEditor.<>o__192.<>p__119.Target;
			CallSite <>p__60 = UIMapEditor.<>o__192.<>p__119;
			if (UIMapEditor.<>o__192.<>p__118 == null)
			{
				UIMapEditor.<>o__192.<>p__118 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target60(<>p__60, UIMapEditor.<>o__192.<>p__118.Target(UIMapEditor.<>o__192.<>p__118, obj, "TradeSkillType")).Value = this.ResourceMachineTradeSkillTypeDropDownList.value;
			if (UIMapEditor.<>o__192.<>p__122 == null)
			{
				UIMapEditor.<>o__192.<>p__122 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target61 = UIMapEditor.<>o__192.<>p__122.Target;
			CallSite <>p__61 = UIMapEditor.<>o__192.<>p__122;
			if (UIMapEditor.<>o__192.<>p__121 == null)
			{
				UIMapEditor.<>o__192.<>p__121 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target62 = UIMapEditor.<>o__192.<>p__121.Target;
			CallSite <>p__62 = UIMapEditor.<>o__192.<>p__121;
			if (UIMapEditor.<>o__192.<>p__120 == null)
			{
				UIMapEditor.<>o__192.<>p__120 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target61(<>p__61, target62(<>p__62, UIMapEditor.<>o__192.<>p__120.Target(UIMapEditor.<>o__192.<>p__120, obj, "ResourceMachineItemType"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__123 == null)
				{
					UIMapEditor.<>o__192.<>p__123 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__123.Target(UIMapEditor.<>o__192.<>p__123, obj, "ResourceMachineItemType", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__125 == null)
			{
				UIMapEditor.<>o__192.<>p__125 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target63 = UIMapEditor.<>o__192.<>p__125.Target;
			CallSite <>p__63 = UIMapEditor.<>o__192.<>p__125;
			if (UIMapEditor.<>o__192.<>p__124 == null)
			{
				UIMapEditor.<>o__192.<>p__124 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target63(<>p__63, UIMapEditor.<>o__192.<>p__124.Target(UIMapEditor.<>o__192.<>p__124, obj, "ResourceMachineItemType")).Value = this.ResourceMachineItemTypeDropDownList.value;
			if (UIMapEditor.<>o__192.<>p__128 == null)
			{
				UIMapEditor.<>o__192.<>p__128 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target64 = UIMapEditor.<>o__192.<>p__128.Target;
			CallSite <>p__64 = UIMapEditor.<>o__192.<>p__128;
			if (UIMapEditor.<>o__192.<>p__127 == null)
			{
				UIMapEditor.<>o__192.<>p__127 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target65 = UIMapEditor.<>o__192.<>p__127.Target;
			CallSite <>p__65 = UIMapEditor.<>o__192.<>p__127;
			if (UIMapEditor.<>o__192.<>p__126 == null)
			{
				UIMapEditor.<>o__192.<>p__126 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target64(<>p__64, target65(<>p__65, UIMapEditor.<>o__192.<>p__126.Target(UIMapEditor.<>o__192.<>p__126, obj, "ResourceMachineEquipItemSlot"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__129 == null)
				{
					UIMapEditor.<>o__192.<>p__129 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__129.Target(UIMapEditor.<>o__192.<>p__129, obj, "ResourceMachineEquipItemSlot", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__131 == null)
			{
				UIMapEditor.<>o__192.<>p__131 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target66 = UIMapEditor.<>o__192.<>p__131.Target;
			CallSite <>p__66 = UIMapEditor.<>o__192.<>p__131;
			if (UIMapEditor.<>o__192.<>p__130 == null)
			{
				UIMapEditor.<>o__192.<>p__130 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target66(<>p__66, UIMapEditor.<>o__192.<>p__130.Target(UIMapEditor.<>o__192.<>p__130, obj, "ResourceMachineEquipItemSlot")).Value = this.ResourceMachineEquipItemSlotDropDownList.value;
			if (UIMapEditor.<>o__192.<>p__134 == null)
			{
				UIMapEditor.<>o__192.<>p__134 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target67 = UIMapEditor.<>o__192.<>p__134.Target;
			CallSite <>p__67 = UIMapEditor.<>o__192.<>p__134;
			if (UIMapEditor.<>o__192.<>p__133 == null)
			{
				UIMapEditor.<>o__192.<>p__133 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target68 = UIMapEditor.<>o__192.<>p__133.Target;
			CallSite <>p__68 = UIMapEditor.<>o__192.<>p__133;
			if (UIMapEditor.<>o__192.<>p__132 == null)
			{
				UIMapEditor.<>o__192.<>p__132 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target67(<>p__67, target68(<>p__68, UIMapEditor.<>o__192.<>p__132.Target(UIMapEditor.<>o__192.<>p__132, obj, "ResourceMachineRandomizeY"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__135 == null)
				{
					UIMapEditor.<>o__192.<>p__135 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__135.Target(UIMapEditor.<>o__192.<>p__135, obj, "ResourceMachineRandomizeY", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__137 == null)
			{
				UIMapEditor.<>o__192.<>p__137 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target69 = UIMapEditor.<>o__192.<>p__137.Target;
			CallSite <>p__69 = UIMapEditor.<>o__192.<>p__137;
			if (UIMapEditor.<>o__192.<>p__136 == null)
			{
				UIMapEditor.<>o__192.<>p__136 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target69(<>p__69, UIMapEditor.<>o__192.<>p__136.Target(UIMapEditor.<>o__192.<>p__136, obj, "ResourceMachineRandomizeY")).Value = this.ResourceMachineRandomizeYToggle.value;
			if (UIMapEditor.<>o__192.<>p__140 == null)
			{
				UIMapEditor.<>o__192.<>p__140 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target70 = UIMapEditor.<>o__192.<>p__140.Target;
			CallSite <>p__70 = UIMapEditor.<>o__192.<>p__140;
			if (UIMapEditor.<>o__192.<>p__139 == null)
			{
				UIMapEditor.<>o__192.<>p__139 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target71 = UIMapEditor.<>o__192.<>p__139.Target;
			CallSite <>p__71 = UIMapEditor.<>o__192.<>p__139;
			if (UIMapEditor.<>o__192.<>p__138 == null)
			{
				UIMapEditor.<>o__192.<>p__138 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target70(<>p__70, target71(<>p__71, UIMapEditor.<>o__192.<>p__138.Target(UIMapEditor.<>o__192.<>p__138, obj, "ResourceMachinePower"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__141 == null)
				{
					UIMapEditor.<>o__192.<>p__141 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__141.Target(UIMapEditor.<>o__192.<>p__141, obj, "ResourceMachinePower", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__143 == null)
			{
				UIMapEditor.<>o__192.<>p__143 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target72 = UIMapEditor.<>o__192.<>p__143.Target;
			CallSite <>p__72 = UIMapEditor.<>o__192.<>p__143;
			if (UIMapEditor.<>o__192.<>p__142 == null)
			{
				UIMapEditor.<>o__192.<>p__142 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target72(<>p__72, UIMapEditor.<>o__192.<>p__142.Target(UIMapEditor.<>o__192.<>p__142, obj, "ResourceMachinePower")).Value = this.ResourceMachinePowerInput.value.Trim();
			if (UIMapEditor.<>o__192.<>p__146 == null)
			{
				UIMapEditor.<>o__192.<>p__146 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target73 = UIMapEditor.<>o__192.<>p__146.Target;
			CallSite <>p__73 = UIMapEditor.<>o__192.<>p__146;
			if (UIMapEditor.<>o__192.<>p__145 == null)
			{
				UIMapEditor.<>o__192.<>p__145 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target74 = UIMapEditor.<>o__192.<>p__145.Target;
			CallSite <>p__74 = UIMapEditor.<>o__192.<>p__145;
			if (UIMapEditor.<>o__192.<>p__144 == null)
			{
				UIMapEditor.<>o__192.<>p__144 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target73(<>p__73, target74(<>p__74, UIMapEditor.<>o__192.<>p__144.Target(UIMapEditor.<>o__192.<>p__144, obj, "ResourceMachineTradeSkillLevel"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__147 == null)
				{
					UIMapEditor.<>o__192.<>p__147 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__147.Target(UIMapEditor.<>o__192.<>p__147, obj, "ResourceMachineTradeSkillLevel", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__149 == null)
			{
				UIMapEditor.<>o__192.<>p__149 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target75 = UIMapEditor.<>o__192.<>p__149.Target;
			CallSite <>p__75 = UIMapEditor.<>o__192.<>p__149;
			if (UIMapEditor.<>o__192.<>p__148 == null)
			{
				UIMapEditor.<>o__192.<>p__148 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target75(<>p__75, UIMapEditor.<>o__192.<>p__148.Target(UIMapEditor.<>o__192.<>p__148, obj, "ResourceMachineTradeSkillLevel")).Value = this.ResourceMachineTradeSkillLevelInput.value.Trim();
			if (UIMapEditor.<>o__192.<>p__152 == null)
			{
				UIMapEditor.<>o__192.<>p__152 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
				}));
			}
			Func<CallSite, object, bool> target76 = UIMapEditor.<>o__192.<>p__152.Target;
			CallSite <>p__76 = UIMapEditor.<>o__192.<>p__152;
			if (UIMapEditor.<>o__192.<>p__151 == null)
			{
				UIMapEditor.<>o__192.<>p__151 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			Func<CallSite, object, object, object> target77 = UIMapEditor.<>o__192.<>p__151.Target;
			CallSite <>p__77 = UIMapEditor.<>o__192.<>p__151;
			if (UIMapEditor.<>o__192.<>p__150 == null)
			{
				UIMapEditor.<>o__192.<>p__150 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target76(<>p__76, target77(<>p__77, UIMapEditor.<>o__192.<>p__150.Target(UIMapEditor.<>o__192.<>p__150, obj, "ResourceMachineNodeID"), null)))
			{
				if (UIMapEditor.<>o__192.<>p__153 == null)
				{
					UIMapEditor.<>o__192.<>p__153 = CallSite<Func<CallSite, object, string, JValue, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__192.<>p__153.Target(UIMapEditor.<>o__192.<>p__153, obj, "ResourceMachineNodeID", new JValue(""));
			}
			if (UIMapEditor.<>o__192.<>p__155 == null)
			{
				UIMapEditor.<>o__192.<>p__155 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target78 = UIMapEditor.<>o__192.<>p__155.Target;
			CallSite <>p__78 = UIMapEditor.<>o__192.<>p__155;
			if (UIMapEditor.<>o__192.<>p__154 == null)
			{
				UIMapEditor.<>o__192.<>p__154 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target78(<>p__78, UIMapEditor.<>o__192.<>p__154.Target(UIMapEditor.<>o__192.<>p__154, obj, "ResourceMachineNodeID")).Value = this.ResourceMachineNodeIDInput.value.Trim();
		}
		if (UIMapEditor.<>o__192.<>p__157 == null)
		{
			UIMapEditor.<>o__192.<>p__157 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target79 = UIMapEditor.<>o__192.<>p__157.Target;
		CallSite <>p__79 = UIMapEditor.<>o__192.<>p__157;
		if (UIMapEditor.<>o__192.<>p__156 == null)
		{
			UIMapEditor.<>o__192.<>p__156 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target79(<>p__79, UIMapEditor.<>o__192.<>p__156.Target(UIMapEditor.<>o__192.<>p__156, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, this.selectedMapEntityItem.entity));
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x0013C150 File Offset: 0x0013A350
	public void MoveMachineToMe()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		if (this.MachineTypeDropDownList.value.Trim() == "")
		{
			return;
		}
		object arg = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__193.<>p__1 == null)
		{
			UIMapEditor.<>o__193.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target = UIMapEditor.<>o__193.<>p__1.Target;
		CallSite <>p__ = UIMapEditor.<>o__193.<>p__1;
		if (UIMapEditor.<>o__193.<>p__0 == null)
		{
			UIMapEditor.<>o__193.<>p__0 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target(<>p__, UIMapEditor.<>o__193.<>p__0.Target(UIMapEditor.<>o__193.<>p__0, typeof(JsonConvert), arg));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, true, null));
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0013C263 File Offset: 0x0013A463
	public void HideEM()
	{
		this.MEditor.SetActive(false);
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x0013C274 File Offset: 0x0013A474
	public void ShowETP()
	{
		if (UIMapEditor.retainer.ContainsKey("AssetBundle"))
		{
			this.TPE_AssetBundle.value = UIMapEditor.retainer["AssetBundle"];
			this.TPE_AssetName.value = UIMapEditor.retainer["AssetName"];
			this.TPE_SpawnID.value = UIMapEditor.retainer["SpawnID"];
			this.TPE_AreaID.value = UIMapEditor.retainer["AreaID"];
			this.TPE_CellID.value = UIMapEditor.retainer["CellID"];
			this.TPE_ShowConfirmation.value = bool.Parse(UIMapEditor.retainer["ShowConfirmation"]);
			this.TPE_ScaleX.value = UIMapEditor.retainer["ScaleX"];
			this.TPE_ScaleY.value = UIMapEditor.retainer["ScaleY"];
			this.TPE_ScaleZ.value = UIMapEditor.retainer["ScaleZ"];
			this.TPE_KillAllMonsters.value = bool.Parse(UIMapEditor.retainer["KillAllMonsters"]);
		}
		this.TPEditor.SetActive(true);
	}

	// Token: 0x06002F5F RID: 12127 RVA: 0x0013C3AF File Offset: 0x0013A5AF
	public void HideETP()
	{
		this.TPEditor.SetActive(false);
	}

	// Token: 0x06002F60 RID: 12128 RVA: 0x0013C3BD File Offset: 0x0013A5BD
	public void RefreshRequirements()
	{
		this.BuildCurrentRequirementsPage();
	}

	// Token: 0x06002F61 RID: 12129 RVA: 0x0013C3C8 File Offset: 0x0013A5C8
	private void resetMachineTypeDropdowns()
	{
		this.MachineTypeDropDownList.Clear();
		this.MachineTypeDropDownList.AddItem("Click Machine");
		this.MachineTypeDropDownList.AddItem("Collide Trigger Machine");
		this.MachineTypeDropDownList.AddItem("Owner Machine");
		this.MachineTypeDropDownList.AddItem("Pressure Machine");
		this.MachineTypeDropDownList.AddItem("Resource Machine");
		this.NewMachineTypeDropDownList.Clear();
		this.NewMachineTypeDropDownList.AddItem("Click Machine");
		this.NewMachineTypeDropDownList.AddItem("Collide Trigger Machine");
		this.NewMachineTypeDropDownList.AddItem("Owner Machine");
		this.NewMachineTypeDropDownList.AddItem("Pressure Machine");
		this.NewMachineTypeDropDownList.AddItem("Resource Machine");
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x0013C48C File Offset: 0x0013A68C
	private void BuildDetailsScreen()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		this.EnableGizmo();
		object arg = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		UILabel machineEditorTitle = this.MachineEditorTitle;
		if (UIMapEditor.<>o__199.<>p__1 == null)
		{
			UIMapEditor.<>o__199.<>p__1 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target = UIMapEditor.<>o__199.<>p__1.Target;
		CallSite <>p__ = UIMapEditor.<>o__199.<>p__1;
		if (UIMapEditor.<>o__199.<>p__0 == null)
		{
			UIMapEditor.<>o__199.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string str = target(<>p__, UIMapEditor.<>o__199.<>p__0.Target(UIMapEditor.<>o__199.<>p__0, arg, "MachineName"));
		string str2 = " (";
		if (UIMapEditor.<>o__199.<>p__3 == null)
		{
			UIMapEditor.<>o__199.<>p__3 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target2 = UIMapEditor.<>o__199.<>p__3.Target;
		CallSite <>p__2 = UIMapEditor.<>o__199.<>p__3;
		if (UIMapEditor.<>o__199.<>p__2 == null)
		{
			UIMapEditor.<>o__199.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		machineEditorTitle.text = str + str2 + target2(<>p__2, UIMapEditor.<>o__199.<>p__2.Target(UIMapEditor.<>o__199.<>p__2, arg, "MachineID")) + ")";
		if (UIMapEditor.<>o__199.<>p__5 == null)
		{
			UIMapEditor.<>o__199.<>p__5 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target3 = UIMapEditor.<>o__199.<>p__5.Target;
		CallSite <>p__3 = UIMapEditor.<>o__199.<>p__5;
		if (UIMapEditor.<>o__199.<>p__4 == null)
		{
			UIMapEditor.<>o__199.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string b = target3(<>p__3, UIMapEditor.<>o__199.<>p__4.Target(UIMapEditor.<>o__199.<>p__4, arg, "machineType")).ToString().Replace(" ", "");
		UIInput largeTextField = this.MachineNameInput.largeTextField;
		if (UIMapEditor.<>o__199.<>p__7 == null)
		{
			UIMapEditor.<>o__199.<>p__7 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target4 = UIMapEditor.<>o__199.<>p__7.Target;
		CallSite <>p__4 = UIMapEditor.<>o__199.<>p__7;
		if (UIMapEditor.<>o__199.<>p__6 == null)
		{
			UIMapEditor.<>o__199.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		largeTextField.value = target4(<>p__4, UIMapEditor.<>o__199.<>p__6.Target(UIMapEditor.<>o__199.<>p__6, arg, "MachineName")).ToString();
		UIInput textField = this.AssetBundleInput.textField;
		if (UIMapEditor.<>o__199.<>p__9 == null)
		{
			UIMapEditor.<>o__199.<>p__9 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target5 = UIMapEditor.<>o__199.<>p__9.Target;
		CallSite <>p__5 = UIMapEditor.<>o__199.<>p__9;
		if (UIMapEditor.<>o__199.<>p__8 == null)
		{
			UIMapEditor.<>o__199.<>p__8 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		textField.value = target5(<>p__5, UIMapEditor.<>o__199.<>p__8.Target(UIMapEditor.<>o__199.<>p__8, arg, "AssetBundle")).ToString();
		if (UIMapEditor.<>o__199.<>p__11 == null)
		{
			UIMapEditor.<>o__199.<>p__11 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target6 = UIMapEditor.<>o__199.<>p__11.Target;
		CallSite <>p__6 = UIMapEditor.<>o__199.<>p__11;
		if (UIMapEditor.<>o__199.<>p__10 == null)
		{
			UIMapEditor.<>o__199.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		this.EditMachineChosenAssetName = target6(<>p__6, UIMapEditor.<>o__199.<>p__10.Target(UIMapEditor.<>o__199.<>p__10, arg, "AssetName")).ToString(CultureInfo.InvariantCulture);
		if (this.EditMachineAssetDropDownList.items.Contains(this.EditMachineChosenAssetName))
		{
			this.EditMachineAssetDropDownList.value = this.EditMachineChosenAssetName;
		}
		UIInput textField2 = this.RespawnTimeInput.textField;
		if (UIMapEditor.<>o__199.<>p__13 == null)
		{
			UIMapEditor.<>o__199.<>p__13 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target7 = UIMapEditor.<>o__199.<>p__13.Target;
		CallSite <>p__7 = UIMapEditor.<>o__199.<>p__13;
		if (UIMapEditor.<>o__199.<>p__12 == null)
		{
			UIMapEditor.<>o__199.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		textField2.value = target7(<>p__7, UIMapEditor.<>o__199.<>p__12.Target(UIMapEditor.<>o__199.<>p__12, arg, "respawnTime")).ToString();
		UIToggle checkField = this.ChangeStateInput.checkField;
		if (UIMapEditor.<>o__199.<>p__15 == null)
		{
			UIMapEditor.<>o__199.<>p__15 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target8 = UIMapEditor.<>o__199.<>p__15.Target;
		CallSite <>p__8 = UIMapEditor.<>o__199.<>p__15;
		if (UIMapEditor.<>o__199.<>p__14 == null)
		{
			UIMapEditor.<>o__199.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		checkField.value = (bool)target8(<>p__8, UIMapEditor.<>o__199.<>p__14.Target(UIMapEditor.<>o__199.<>p__14, arg, "changeState")).Value;
		UIToggle checkField2 = this.CombatBlockedInput.checkField;
		if (UIMapEditor.<>o__199.<>p__17 == null)
		{
			UIMapEditor.<>o__199.<>p__17 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target9 = UIMapEditor.<>o__199.<>p__17.Target;
		CallSite <>p__9 = UIMapEditor.<>o__199.<>p__17;
		if (UIMapEditor.<>o__199.<>p__16 == null)
		{
			UIMapEditor.<>o__199.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		checkField2.value = (bool)target9(<>p__9, UIMapEditor.<>o__199.<>p__16.Target(UIMapEditor.<>o__199.<>p__16, arg, "combatBlocked")).Value;
		UIInput editMachineScaleX = this.EditMachineScaleX;
		if (UIMapEditor.<>o__199.<>p__19 == null)
		{
			UIMapEditor.<>o__199.<>p__19 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target10 = UIMapEditor.<>o__199.<>p__19.Target;
		CallSite <>p__10 = UIMapEditor.<>o__199.<>p__19;
		if (UIMapEditor.<>o__199.<>p__18 == null)
		{
			UIMapEditor.<>o__199.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		editMachineScaleX.value = target10(<>p__10, UIMapEditor.<>o__199.<>p__18.Target(UIMapEditor.<>o__199.<>p__18, arg, "ScaleX")).Value.ToString();
		UIInput editMachineScaleY = this.EditMachineScaleY;
		if (UIMapEditor.<>o__199.<>p__21 == null)
		{
			UIMapEditor.<>o__199.<>p__21 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target11 = UIMapEditor.<>o__199.<>p__21.Target;
		CallSite <>p__11 = UIMapEditor.<>o__199.<>p__21;
		if (UIMapEditor.<>o__199.<>p__20 == null)
		{
			UIMapEditor.<>o__199.<>p__20 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		editMachineScaleY.value = target11(<>p__11, UIMapEditor.<>o__199.<>p__20.Target(UIMapEditor.<>o__199.<>p__20, arg, "ScaleY")).Value.ToString();
		UIInput editMachineScaleZ = this.EditMachineScaleZ;
		if (UIMapEditor.<>o__199.<>p__23 == null)
		{
			UIMapEditor.<>o__199.<>p__23 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target12 = UIMapEditor.<>o__199.<>p__23.Target;
		CallSite <>p__12 = UIMapEditor.<>o__199.<>p__23;
		if (UIMapEditor.<>o__199.<>p__22 == null)
		{
			UIMapEditor.<>o__199.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		editMachineScaleZ.value = target12(<>p__12, UIMapEditor.<>o__199.<>p__22.Target(UIMapEditor.<>o__199.<>p__22, arg, "ScaleZ")).Value.ToString();
		UIInput editMachineDistance = this.EditMachineDistance;
		if (UIMapEditor.<>o__199.<>p__26 == null)
		{
			UIMapEditor.<>o__199.<>p__26 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target13 = UIMapEditor.<>o__199.<>p__26.Target;
		CallSite <>p__13 = UIMapEditor.<>o__199.<>p__26;
		if (UIMapEditor.<>o__199.<>p__25 == null)
		{
			UIMapEditor.<>o__199.<>p__25 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target14 = UIMapEditor.<>o__199.<>p__25.Target;
		CallSite <>p__14 = UIMapEditor.<>o__199.<>p__25;
		if (UIMapEditor.<>o__199.<>p__24 == null)
		{
			UIMapEditor.<>o__199.<>p__24 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value;
		if (!target13(<>p__13, target14(<>p__14, UIMapEditor.<>o__199.<>p__24.Target(UIMapEditor.<>o__199.<>p__24, arg, "Distance"), null)))
		{
			value = "7";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__28 == null)
			{
				UIMapEditor.<>o__199.<>p__28 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target15 = UIMapEditor.<>o__199.<>p__28.Target;
			CallSite <>p__15 = UIMapEditor.<>o__199.<>p__28;
			if (UIMapEditor.<>o__199.<>p__27 == null)
			{
				UIMapEditor.<>o__199.<>p__27 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value = target15(<>p__15, UIMapEditor.<>o__199.<>p__27.Target(UIMapEditor.<>o__199.<>p__27, arg, "Distance")).Value.ToString();
		}
		editMachineDistance.value = value;
		this.EditMachinePosX.value = this.selectedMapEntityItem.entity.Position.x.ToString();
		this.EditMachinePosY.value = this.selectedMapEntityItem.entity.Position.y.ToString();
		this.EditMachinePosZ.value = this.selectedMapEntityItem.entity.Position.z.ToString();
		this.EditMachineRotY.value = this.selectedMapEntityItem.entity.RotationY.ToString();
		UIInput editMachineAnimation = this.EditMachineAnimation;
		if (UIMapEditor.<>o__199.<>p__31 == null)
		{
			UIMapEditor.<>o__199.<>p__31 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target16 = UIMapEditor.<>o__199.<>p__31.Target;
		CallSite <>p__16 = UIMapEditor.<>o__199.<>p__31;
		if (UIMapEditor.<>o__199.<>p__30 == null)
		{
			UIMapEditor.<>o__199.<>p__30 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target17 = UIMapEditor.<>o__199.<>p__30.Target;
		CallSite <>p__17 = UIMapEditor.<>o__199.<>p__30;
		if (UIMapEditor.<>o__199.<>p__29 == null)
		{
			UIMapEditor.<>o__199.<>p__29 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value2;
		if (!target16(<>p__16, target17(<>p__17, UIMapEditor.<>o__199.<>p__29.Target(UIMapEditor.<>o__199.<>p__29, arg, "Animation"), null)))
		{
			value2 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__33 == null)
			{
				UIMapEditor.<>o__199.<>p__33 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target18 = UIMapEditor.<>o__199.<>p__33.Target;
			CallSite <>p__18 = UIMapEditor.<>o__199.<>p__33;
			if (UIMapEditor.<>o__199.<>p__32 == null)
			{
				UIMapEditor.<>o__199.<>p__32 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value2 = target18(<>p__18, UIMapEditor.<>o__199.<>p__32.Target(UIMapEditor.<>o__199.<>p__32, arg, "Animation")).Value.ToString();
		}
		editMachineAnimation.value = value2;
		UIInput editMachineSFX = this.EditMachineSFX;
		if (UIMapEditor.<>o__199.<>p__36 == null)
		{
			UIMapEditor.<>o__199.<>p__36 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target19 = UIMapEditor.<>o__199.<>p__36.Target;
		CallSite <>p__19 = UIMapEditor.<>o__199.<>p__36;
		if (UIMapEditor.<>o__199.<>p__35 == null)
		{
			UIMapEditor.<>o__199.<>p__35 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target20 = UIMapEditor.<>o__199.<>p__35.Target;
		CallSite <>p__20 = UIMapEditor.<>o__199.<>p__35;
		if (UIMapEditor.<>o__199.<>p__34 == null)
		{
			UIMapEditor.<>o__199.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value3;
		if (!target19(<>p__19, target20(<>p__20, UIMapEditor.<>o__199.<>p__34.Target(UIMapEditor.<>o__199.<>p__34, arg, "SFX"), null)))
		{
			value3 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__38 == null)
			{
				UIMapEditor.<>o__199.<>p__38 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target21 = UIMapEditor.<>o__199.<>p__38.Target;
			CallSite <>p__21 = UIMapEditor.<>o__199.<>p__38;
			if (UIMapEditor.<>o__199.<>p__37 == null)
			{
				UIMapEditor.<>o__199.<>p__37 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value3 = target21(<>p__21, UIMapEditor.<>o__199.<>p__37.Target(UIMapEditor.<>o__199.<>p__37, arg, "SFX")).Value.ToString();
		}
		editMachineSFX.value = value3;
		this.resetMachineTypeDropdowns();
		this.ToggleModeDropDownList.Clear();
		this.ToggleModeDropDownList.AddItem("Visibility");
		this.ToggleModeDropDownList.AddItem("Object Switch");
		this.CollisionModeDropDownList.Clear();
		this.CollisionModeDropDownList.AddItem("Enter");
		this.CollisionModeDropDownList.AddItem("Exit");
		this.CollisionModeDropDownList.AddItem("Stay");
		UIInput editMachineCastAnimation = this.EditMachineCastAnimation;
		if (UIMapEditor.<>o__199.<>p__41 == null)
		{
			UIMapEditor.<>o__199.<>p__41 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target22 = UIMapEditor.<>o__199.<>p__41.Target;
		CallSite <>p__22 = UIMapEditor.<>o__199.<>p__41;
		if (UIMapEditor.<>o__199.<>p__40 == null)
		{
			UIMapEditor.<>o__199.<>p__40 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target23 = UIMapEditor.<>o__199.<>p__40.Target;
		CallSite <>p__23 = UIMapEditor.<>o__199.<>p__40;
		if (UIMapEditor.<>o__199.<>p__39 == null)
		{
			UIMapEditor.<>o__199.<>p__39 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value4;
		if (!target22(<>p__22, target23(<>p__23, UIMapEditor.<>o__199.<>p__39.Target(UIMapEditor.<>o__199.<>p__39, arg, "CastAnimation"), null)))
		{
			value4 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__43 == null)
			{
				UIMapEditor.<>o__199.<>p__43 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target24 = UIMapEditor.<>o__199.<>p__43.Target;
			CallSite <>p__24 = UIMapEditor.<>o__199.<>p__43;
			if (UIMapEditor.<>o__199.<>p__42 == null)
			{
				UIMapEditor.<>o__199.<>p__42 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value4 = target24(<>p__24, UIMapEditor.<>o__199.<>p__42.Target(UIMapEditor.<>o__199.<>p__42, arg, "CastAnimation")).Value.ToString();
		}
		editMachineCastAnimation.value = value4;
		UIInput editMachineCastMessage = this.EditMachineCastMessage;
		if (UIMapEditor.<>o__199.<>p__46 == null)
		{
			UIMapEditor.<>o__199.<>p__46 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target25 = UIMapEditor.<>o__199.<>p__46.Target;
		CallSite <>p__25 = UIMapEditor.<>o__199.<>p__46;
		if (UIMapEditor.<>o__199.<>p__45 == null)
		{
			UIMapEditor.<>o__199.<>p__45 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target26 = UIMapEditor.<>o__199.<>p__45.Target;
		CallSite <>p__26 = UIMapEditor.<>o__199.<>p__45;
		if (UIMapEditor.<>o__199.<>p__44 == null)
		{
			UIMapEditor.<>o__199.<>p__44 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value5;
		if (!target25(<>p__25, target26(<>p__26, UIMapEditor.<>o__199.<>p__44.Target(UIMapEditor.<>o__199.<>p__44, arg, "CastMessage"), null)))
		{
			value5 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__48 == null)
			{
				UIMapEditor.<>o__199.<>p__48 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target27 = UIMapEditor.<>o__199.<>p__48.Target;
			CallSite <>p__27 = UIMapEditor.<>o__199.<>p__48;
			if (UIMapEditor.<>o__199.<>p__47 == null)
			{
				UIMapEditor.<>o__199.<>p__47 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value5 = target27(<>p__27, UIMapEditor.<>o__199.<>p__47.Target(UIMapEditor.<>o__199.<>p__47, arg, "CastMessage")).Value.ToString();
		}
		editMachineCastMessage.value = value5;
		UIInput editMachineCastTime = this.EditMachineCastTime;
		if (UIMapEditor.<>o__199.<>p__51 == null)
		{
			UIMapEditor.<>o__199.<>p__51 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target28 = UIMapEditor.<>o__199.<>p__51.Target;
		CallSite <>p__28 = UIMapEditor.<>o__199.<>p__51;
		if (UIMapEditor.<>o__199.<>p__50 == null)
		{
			UIMapEditor.<>o__199.<>p__50 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target29 = UIMapEditor.<>o__199.<>p__50.Target;
		CallSite <>p__29 = UIMapEditor.<>o__199.<>p__50;
		if (UIMapEditor.<>o__199.<>p__49 == null)
		{
			UIMapEditor.<>o__199.<>p__49 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value6;
		if (!target28(<>p__28, target29(<>p__29, UIMapEditor.<>o__199.<>p__49.Target(UIMapEditor.<>o__199.<>p__49, arg, "CastTime"), null)))
		{
			value6 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__53 == null)
			{
				UIMapEditor.<>o__199.<>p__53 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target30 = UIMapEditor.<>o__199.<>p__53.Target;
			CallSite <>p__30 = UIMapEditor.<>o__199.<>p__53;
			if (UIMapEditor.<>o__199.<>p__52 == null)
			{
				UIMapEditor.<>o__199.<>p__52 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value6 = target30(<>p__30, UIMapEditor.<>o__199.<>p__52.Target(UIMapEditor.<>o__199.<>p__52, arg, "CastTime")).Value.ToString();
		}
		editMachineCastTime.value = value6;
		UIToggle checkField3 = this.EditMachineHideCastBarInput.checkField;
		if (UIMapEditor.<>o__199.<>p__56 == null)
		{
			UIMapEditor.<>o__199.<>p__56 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target31 = UIMapEditor.<>o__199.<>p__56.Target;
		CallSite <>p__31 = UIMapEditor.<>o__199.<>p__56;
		if (UIMapEditor.<>o__199.<>p__55 == null)
		{
			UIMapEditor.<>o__199.<>p__55 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target32 = UIMapEditor.<>o__199.<>p__55.Target;
		CallSite <>p__32 = UIMapEditor.<>o__199.<>p__55;
		if (UIMapEditor.<>o__199.<>p__54 == null)
		{
			UIMapEditor.<>o__199.<>p__54 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		bool value7;
		if (!target31(<>p__31, target32(<>p__32, UIMapEditor.<>o__199.<>p__54.Target(UIMapEditor.<>o__199.<>p__54, arg, "HideCastBar"), null)))
		{
			value7 = false;
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__58 == null)
			{
				UIMapEditor.<>o__199.<>p__58 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target33 = UIMapEditor.<>o__199.<>p__58.Target;
			CallSite <>p__33 = UIMapEditor.<>o__199.<>p__58;
			if (UIMapEditor.<>o__199.<>p__57 == null)
			{
				UIMapEditor.<>o__199.<>p__57 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value7 = (bool)target33(<>p__33, UIMapEditor.<>o__199.<>p__57.Target(UIMapEditor.<>o__199.<>p__57, arg, "HideCastBar")).Value;
		}
		checkField3.value = value7;
		UIToggle checkField4 = this.EditMachineIsClientTriggerable.checkField;
		if (UIMapEditor.<>o__199.<>p__61 == null)
		{
			UIMapEditor.<>o__199.<>p__61 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target34 = UIMapEditor.<>o__199.<>p__61.Target;
		CallSite <>p__34 = UIMapEditor.<>o__199.<>p__61;
		if (UIMapEditor.<>o__199.<>p__60 == null)
		{
			UIMapEditor.<>o__199.<>p__60 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target35 = UIMapEditor.<>o__199.<>p__60.Target;
		CallSite <>p__35 = UIMapEditor.<>o__199.<>p__60;
		if (UIMapEditor.<>o__199.<>p__59 == null)
		{
			UIMapEditor.<>o__199.<>p__59 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		bool value8;
		if (!target34(<>p__34, target35(<>p__35, UIMapEditor.<>o__199.<>p__59.Target(UIMapEditor.<>o__199.<>p__59, arg, "IsClientTriggerable"), null)))
		{
			value8 = false;
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__63 == null)
			{
				UIMapEditor.<>o__199.<>p__63 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target36 = UIMapEditor.<>o__199.<>p__63.Target;
			CallSite <>p__36 = UIMapEditor.<>o__199.<>p__63;
			if (UIMapEditor.<>o__199.<>p__62 == null)
			{
				UIMapEditor.<>o__199.<>p__62 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value8 = (bool)target36(<>p__36, UIMapEditor.<>o__199.<>p__62.Target(UIMapEditor.<>o__199.<>p__62, arg, "IsClientTriggerable")).Value;
		}
		checkField4.value = value8;
		UIInput editMachineDismountX = this.EditMachineDismountX;
		if (UIMapEditor.<>o__199.<>p__66 == null)
		{
			UIMapEditor.<>o__199.<>p__66 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target37 = UIMapEditor.<>o__199.<>p__66.Target;
		CallSite <>p__37 = UIMapEditor.<>o__199.<>p__66;
		if (UIMapEditor.<>o__199.<>p__65 == null)
		{
			UIMapEditor.<>o__199.<>p__65 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target38 = UIMapEditor.<>o__199.<>p__65.Target;
		CallSite <>p__38 = UIMapEditor.<>o__199.<>p__65;
		if (UIMapEditor.<>o__199.<>p__64 == null)
		{
			UIMapEditor.<>o__199.<>p__64 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value9;
		if (!target37(<>p__37, target38(<>p__38, UIMapEditor.<>o__199.<>p__64.Target(UIMapEditor.<>o__199.<>p__64, arg, "DismountX"), null)))
		{
			value9 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__68 == null)
			{
				UIMapEditor.<>o__199.<>p__68 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target39 = UIMapEditor.<>o__199.<>p__68.Target;
			CallSite <>p__39 = UIMapEditor.<>o__199.<>p__68;
			if (UIMapEditor.<>o__199.<>p__67 == null)
			{
				UIMapEditor.<>o__199.<>p__67 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value9 = target39(<>p__39, UIMapEditor.<>o__199.<>p__67.Target(UIMapEditor.<>o__199.<>p__67, arg, "DismountX")).Value.ToString();
		}
		editMachineDismountX.value = value9;
		UIInput editMachineDismountY = this.EditMachineDismountY;
		if (UIMapEditor.<>o__199.<>p__71 == null)
		{
			UIMapEditor.<>o__199.<>p__71 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target40 = UIMapEditor.<>o__199.<>p__71.Target;
		CallSite <>p__40 = UIMapEditor.<>o__199.<>p__71;
		if (UIMapEditor.<>o__199.<>p__70 == null)
		{
			UIMapEditor.<>o__199.<>p__70 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target41 = UIMapEditor.<>o__199.<>p__70.Target;
		CallSite <>p__41 = UIMapEditor.<>o__199.<>p__70;
		if (UIMapEditor.<>o__199.<>p__69 == null)
		{
			UIMapEditor.<>o__199.<>p__69 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value10;
		if (!target40(<>p__40, target41(<>p__41, UIMapEditor.<>o__199.<>p__69.Target(UIMapEditor.<>o__199.<>p__69, arg, "DismountY"), null)))
		{
			value10 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__73 == null)
			{
				UIMapEditor.<>o__199.<>p__73 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target42 = UIMapEditor.<>o__199.<>p__73.Target;
			CallSite <>p__42 = UIMapEditor.<>o__199.<>p__73;
			if (UIMapEditor.<>o__199.<>p__72 == null)
			{
				UIMapEditor.<>o__199.<>p__72 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value10 = target42(<>p__42, UIMapEditor.<>o__199.<>p__72.Target(UIMapEditor.<>o__199.<>p__72, arg, "DismountY")).Value.ToString();
		}
		editMachineDismountY.value = value10;
		UIInput editMachineDismountZ = this.EditMachineDismountZ;
		if (UIMapEditor.<>o__199.<>p__76 == null)
		{
			UIMapEditor.<>o__199.<>p__76 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target43 = UIMapEditor.<>o__199.<>p__76.Target;
		CallSite <>p__43 = UIMapEditor.<>o__199.<>p__76;
		if (UIMapEditor.<>o__199.<>p__75 == null)
		{
			UIMapEditor.<>o__199.<>p__75 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target44 = UIMapEditor.<>o__199.<>p__75.Target;
		CallSite <>p__44 = UIMapEditor.<>o__199.<>p__75;
		if (UIMapEditor.<>o__199.<>p__74 == null)
		{
			UIMapEditor.<>o__199.<>p__74 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value11;
		if (!target43(<>p__43, target44(<>p__44, UIMapEditor.<>o__199.<>p__74.Target(UIMapEditor.<>o__199.<>p__74, arg, "DismountZ"), null)))
		{
			value11 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__78 == null)
			{
				UIMapEditor.<>o__199.<>p__78 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target45 = UIMapEditor.<>o__199.<>p__78.Target;
			CallSite <>p__45 = UIMapEditor.<>o__199.<>p__78;
			if (UIMapEditor.<>o__199.<>p__77 == null)
			{
				UIMapEditor.<>o__199.<>p__77 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value11 = target45(<>p__45, UIMapEditor.<>o__199.<>p__77.Target(UIMapEditor.<>o__199.<>p__77, arg, "DismountZ")).Value.ToString();
		}
		editMachineDismountZ.value = value11;
		UIInput editMachineDismountRotation = this.EditMachineDismountRotation;
		if (UIMapEditor.<>o__199.<>p__81 == null)
		{
			UIMapEditor.<>o__199.<>p__81 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target46 = UIMapEditor.<>o__199.<>p__81.Target;
		CallSite <>p__46 = UIMapEditor.<>o__199.<>p__81;
		if (UIMapEditor.<>o__199.<>p__80 == null)
		{
			UIMapEditor.<>o__199.<>p__80 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target47 = UIMapEditor.<>o__199.<>p__80.Target;
		CallSite <>p__47 = UIMapEditor.<>o__199.<>p__80;
		if (UIMapEditor.<>o__199.<>p__79 == null)
		{
			UIMapEditor.<>o__199.<>p__79 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value12;
		if (!target46(<>p__46, target47(<>p__47, UIMapEditor.<>o__199.<>p__79.Target(UIMapEditor.<>o__199.<>p__79, arg, "DismountRotation"), null)))
		{
			value12 = "";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__83 == null)
			{
				UIMapEditor.<>o__199.<>p__83 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target48 = UIMapEditor.<>o__199.<>p__83.Target;
			CallSite <>p__48 = UIMapEditor.<>o__199.<>p__83;
			if (UIMapEditor.<>o__199.<>p__82 == null)
			{
				UIMapEditor.<>o__199.<>p__82 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value12 = target48(<>p__48, UIMapEditor.<>o__199.<>p__82.Target(UIMapEditor.<>o__199.<>p__82, arg, "DismountRotation")).Value.ToString();
		}
		editMachineDismountRotation.value = value12;
		UIToggle checkField5 = this.EditMachineStateInput.checkField;
		if (UIMapEditor.<>o__199.<>p__86 == null)
		{
			UIMapEditor.<>o__199.<>p__86 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target49 = UIMapEditor.<>o__199.<>p__86.Target;
		CallSite <>p__49 = UIMapEditor.<>o__199.<>p__86;
		if (UIMapEditor.<>o__199.<>p__85 == null)
		{
			UIMapEditor.<>o__199.<>p__85 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target50 = UIMapEditor.<>o__199.<>p__85.Target;
		CallSite <>p__50 = UIMapEditor.<>o__199.<>p__85;
		if (UIMapEditor.<>o__199.<>p__84 == null)
		{
			UIMapEditor.<>o__199.<>p__84 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		bool value13;
		if (!target49(<>p__49, target50(<>p__50, UIMapEditor.<>o__199.<>p__84.Target(UIMapEditor.<>o__199.<>p__84, arg, "State"), null)))
		{
			value13 = true;
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__88 == null)
			{
				UIMapEditor.<>o__199.<>p__88 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target51 = UIMapEditor.<>o__199.<>p__88.Target;
			CallSite <>p__51 = UIMapEditor.<>o__199.<>p__88;
			if (UIMapEditor.<>o__199.<>p__87 == null)
			{
				UIMapEditor.<>o__199.<>p__87 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value13 = (bool)target51(<>p__51, UIMapEditor.<>o__199.<>p__87.Target(UIMapEditor.<>o__199.<>p__87, arg, "State")).Value;
		}
		checkField5.value = value13;
		for (int i = 0; i < this.MachineTypeDropDownList.items.Count; i++)
		{
			string pattern = "\\s";
			string replacement = "";
			if (Regex.Replace(this.MachineTypeDropDownList.items[i], pattern, replacement) == b)
			{
				this.MachineTypeDropDownList.value = this.MachineTypeDropDownList.items[i];
				break;
			}
		}
		if (UIMapEditor.<>o__199.<>p__91 == null)
		{
			UIMapEditor.<>o__199.<>p__91 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target52 = UIMapEditor.<>o__199.<>p__91.Target;
		CallSite <>p__52 = UIMapEditor.<>o__199.<>p__91;
		if (UIMapEditor.<>o__199.<>p__90 == null)
		{
			UIMapEditor.<>o__199.<>p__90 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target53 = UIMapEditor.<>o__199.<>p__90.Target;
		CallSite <>p__53 = UIMapEditor.<>o__199.<>p__90;
		if (UIMapEditor.<>o__199.<>p__89 == null)
		{
			UIMapEditor.<>o__199.<>p__89 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target52(<>p__52, target53(<>p__53, UIMapEditor.<>o__199.<>p__89.Target(UIMapEditor.<>o__199.<>p__89, arg, "toggleMode"), null)))
		{
			if (UIMapEditor.<>o__199.<>p__92 == null)
			{
				UIMapEditor.<>o__199.<>p__92 = CallSite<Func<CallSite, object, string, string, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			UIMapEditor.<>o__199.<>p__92.Target(UIMapEditor.<>o__199.<>p__92, arg, "toggleMode", "Visibility");
		}
		UIPopupList toggleModeDropDownList = this.ToggleModeDropDownList;
		if (UIMapEditor.<>o__199.<>p__94 == null)
		{
			UIMapEditor.<>o__199.<>p__94 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target54 = UIMapEditor.<>o__199.<>p__94.Target;
		CallSite <>p__54 = UIMapEditor.<>o__199.<>p__94;
		if (UIMapEditor.<>o__199.<>p__93 == null)
		{
			UIMapEditor.<>o__199.<>p__93 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		toggleModeDropDownList.value = target54(<>p__54, UIMapEditor.<>o__199.<>p__93.Target(UIMapEditor.<>o__199.<>p__93, arg, "toggleMode"));
		if (UIMapEditor.<>o__199.<>p__97 == null)
		{
			UIMapEditor.<>o__199.<>p__97 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target55 = UIMapEditor.<>o__199.<>p__97.Target;
		CallSite <>p__55 = UIMapEditor.<>o__199.<>p__97;
		if (UIMapEditor.<>o__199.<>p__96 == null)
		{
			UIMapEditor.<>o__199.<>p__96 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target56 = UIMapEditor.<>o__199.<>p__96.Target;
		CallSite <>p__56 = UIMapEditor.<>o__199.<>p__96;
		if (UIMapEditor.<>o__199.<>p__95 == null)
		{
			UIMapEditor.<>o__199.<>p__95 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target55(<>p__55, target56(<>p__56, UIMapEditor.<>o__199.<>p__95.Target(UIMapEditor.<>o__199.<>p__95, arg, "collisionMode"), null)))
		{
			if (UIMapEditor.<>o__199.<>p__98 == null)
			{
				UIMapEditor.<>o__199.<>p__98 = CallSite<Func<CallSite, object, string, string, object>>.Create(Binder.SetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			UIMapEditor.<>o__199.<>p__98.Target(UIMapEditor.<>o__199.<>p__98, arg, "collisionMode", "Enter");
		}
		UIPopupList collisionModeDropDownList = this.CollisionModeDropDownList;
		if (UIMapEditor.<>o__199.<>p__100 == null)
		{
			UIMapEditor.<>o__199.<>p__100 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target57 = UIMapEditor.<>o__199.<>p__100.Target;
		CallSite <>p__57 = UIMapEditor.<>o__199.<>p__100;
		if (UIMapEditor.<>o__199.<>p__99 == null)
		{
			UIMapEditor.<>o__199.<>p__99 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		collisionModeDropDownList.value = target57(<>p__57, UIMapEditor.<>o__199.<>p__99.Target(UIMapEditor.<>o__199.<>p__99, arg, "collisionMode"));
		UIPopupList resourceMachineTradeSkillTypeDropDownList = this.ResourceMachineTradeSkillTypeDropDownList;
		if (UIMapEditor.<>o__199.<>p__103 == null)
		{
			UIMapEditor.<>o__199.<>p__103 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target58 = UIMapEditor.<>o__199.<>p__103.Target;
		CallSite <>p__58 = UIMapEditor.<>o__199.<>p__103;
		if (UIMapEditor.<>o__199.<>p__102 == null)
		{
			UIMapEditor.<>o__199.<>p__102 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target59 = UIMapEditor.<>o__199.<>p__102.Target;
		CallSite <>p__59 = UIMapEditor.<>o__199.<>p__102;
		if (UIMapEditor.<>o__199.<>p__101 == null)
		{
			UIMapEditor.<>o__199.<>p__101 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value14;
		if (!target58(<>p__58, target59(<>p__59, UIMapEditor.<>o__199.<>p__101.Target(UIMapEditor.<>o__199.<>p__101, arg, "TradeSkillType"), null)))
		{
			value14 = this.ResourceMachineTradeSkillTypeDropDownList.items[0];
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__105 == null)
			{
				UIMapEditor.<>o__199.<>p__105 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target60 = UIMapEditor.<>o__199.<>p__105.Target;
			CallSite <>p__60 = UIMapEditor.<>o__199.<>p__105;
			if (UIMapEditor.<>o__199.<>p__104 == null)
			{
				UIMapEditor.<>o__199.<>p__104 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value14 = target60(<>p__60, UIMapEditor.<>o__199.<>p__104.Target(UIMapEditor.<>o__199.<>p__104, arg, "TradeSkillType")).Value.ToString();
		}
		resourceMachineTradeSkillTypeDropDownList.value = value14;
		UIPopupList resourceMachineItemTypeDropDownList = this.ResourceMachineItemTypeDropDownList;
		if (UIMapEditor.<>o__199.<>p__108 == null)
		{
			UIMapEditor.<>o__199.<>p__108 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target61 = UIMapEditor.<>o__199.<>p__108.Target;
		CallSite <>p__61 = UIMapEditor.<>o__199.<>p__108;
		if (UIMapEditor.<>o__199.<>p__107 == null)
		{
			UIMapEditor.<>o__199.<>p__107 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target62 = UIMapEditor.<>o__199.<>p__107.Target;
		CallSite <>p__62 = UIMapEditor.<>o__199.<>p__107;
		if (UIMapEditor.<>o__199.<>p__106 == null)
		{
			UIMapEditor.<>o__199.<>p__106 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value15;
		if (!target61(<>p__61, target62(<>p__62, UIMapEditor.<>o__199.<>p__106.Target(UIMapEditor.<>o__199.<>p__106, arg, "ResourceMachineItemType"), null)))
		{
			value15 = this.ResourceMachineItemTypeDropDownList.items[0];
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__110 == null)
			{
				UIMapEditor.<>o__199.<>p__110 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target63 = UIMapEditor.<>o__199.<>p__110.Target;
			CallSite <>p__63 = UIMapEditor.<>o__199.<>p__110;
			if (UIMapEditor.<>o__199.<>p__109 == null)
			{
				UIMapEditor.<>o__199.<>p__109 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value15 = target63(<>p__63, UIMapEditor.<>o__199.<>p__109.Target(UIMapEditor.<>o__199.<>p__109, arg, "ResourceMachineItemType")).Value.ToString();
		}
		resourceMachineItemTypeDropDownList.value = value15;
		UIPopupList resourceMachineEquipItemSlotDropDownList = this.ResourceMachineEquipItemSlotDropDownList;
		if (UIMapEditor.<>o__199.<>p__113 == null)
		{
			UIMapEditor.<>o__199.<>p__113 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target64 = UIMapEditor.<>o__199.<>p__113.Target;
		CallSite <>p__64 = UIMapEditor.<>o__199.<>p__113;
		if (UIMapEditor.<>o__199.<>p__112 == null)
		{
			UIMapEditor.<>o__199.<>p__112 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target65 = UIMapEditor.<>o__199.<>p__112.Target;
		CallSite <>p__65 = UIMapEditor.<>o__199.<>p__112;
		if (UIMapEditor.<>o__199.<>p__111 == null)
		{
			UIMapEditor.<>o__199.<>p__111 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value16;
		if (!target64(<>p__64, target65(<>p__65, UIMapEditor.<>o__199.<>p__111.Target(UIMapEditor.<>o__199.<>p__111, arg, "ResourceMachineEquipItemSlot"), null)))
		{
			value16 = this.ResourceMachineEquipItemSlotDropDownList.items[0];
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__115 == null)
			{
				UIMapEditor.<>o__199.<>p__115 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target66 = UIMapEditor.<>o__199.<>p__115.Target;
			CallSite <>p__66 = UIMapEditor.<>o__199.<>p__115;
			if (UIMapEditor.<>o__199.<>p__114 == null)
			{
				UIMapEditor.<>o__199.<>p__114 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value16 = target66(<>p__66, UIMapEditor.<>o__199.<>p__114.Target(UIMapEditor.<>o__199.<>p__114, arg, "ResourceMachineEquipItemSlot")).Value.ToString();
		}
		resourceMachineEquipItemSlotDropDownList.value = value16;
		UIToggle resourceMachineRandomizeYToggle = this.ResourceMachineRandomizeYToggle;
		if (UIMapEditor.<>o__199.<>p__118 == null)
		{
			UIMapEditor.<>o__199.<>p__118 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target67 = UIMapEditor.<>o__199.<>p__118.Target;
		CallSite <>p__67 = UIMapEditor.<>o__199.<>p__118;
		if (UIMapEditor.<>o__199.<>p__117 == null)
		{
			UIMapEditor.<>o__199.<>p__117 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target68 = UIMapEditor.<>o__199.<>p__117.Target;
		CallSite <>p__68 = UIMapEditor.<>o__199.<>p__117;
		if (UIMapEditor.<>o__199.<>p__116 == null)
		{
			UIMapEditor.<>o__199.<>p__116 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		bool value17;
		if (!target67(<>p__67, target68(<>p__68, UIMapEditor.<>o__199.<>p__116.Target(UIMapEditor.<>o__199.<>p__116, arg, "ResourceMachineRandomizeY"), null)))
		{
			value17 = false;
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__120 == null)
			{
				UIMapEditor.<>o__199.<>p__120 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target69 = UIMapEditor.<>o__199.<>p__120.Target;
			CallSite <>p__69 = UIMapEditor.<>o__199.<>p__120;
			if (UIMapEditor.<>o__199.<>p__119 == null)
			{
				UIMapEditor.<>o__199.<>p__119 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value17 = (bool)target69(<>p__69, UIMapEditor.<>o__199.<>p__119.Target(UIMapEditor.<>o__199.<>p__119, arg, "ResourceMachineRandomizeY")).Value;
		}
		resourceMachineRandomizeYToggle.value = value17;
		UIInput resourceMachinePowerInput = this.ResourceMachinePowerInput;
		if (UIMapEditor.<>o__199.<>p__123 == null)
		{
			UIMapEditor.<>o__199.<>p__123 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target70 = UIMapEditor.<>o__199.<>p__123.Target;
		CallSite <>p__70 = UIMapEditor.<>o__199.<>p__123;
		if (UIMapEditor.<>o__199.<>p__122 == null)
		{
			UIMapEditor.<>o__199.<>p__122 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target71 = UIMapEditor.<>o__199.<>p__122.Target;
		CallSite <>p__71 = UIMapEditor.<>o__199.<>p__122;
		if (UIMapEditor.<>o__199.<>p__121 == null)
		{
			UIMapEditor.<>o__199.<>p__121 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value18;
		if (!target70(<>p__70, target71(<>p__71, UIMapEditor.<>o__199.<>p__121.Target(UIMapEditor.<>o__199.<>p__121, arg, "ResourceMachinePower"), null)))
		{
			value18 = "1";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__125 == null)
			{
				UIMapEditor.<>o__199.<>p__125 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target72 = UIMapEditor.<>o__199.<>p__125.Target;
			CallSite <>p__72 = UIMapEditor.<>o__199.<>p__125;
			if (UIMapEditor.<>o__199.<>p__124 == null)
			{
				UIMapEditor.<>o__199.<>p__124 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value18 = target72(<>p__72, UIMapEditor.<>o__199.<>p__124.Target(UIMapEditor.<>o__199.<>p__124, arg, "ResourceMachinePower")).Value.ToString();
		}
		resourceMachinePowerInput.value = value18;
		UIInput resourceMachineTradeSkillLevelInput = this.ResourceMachineTradeSkillLevelInput;
		if (UIMapEditor.<>o__199.<>p__128 == null)
		{
			UIMapEditor.<>o__199.<>p__128 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target73 = UIMapEditor.<>o__199.<>p__128.Target;
		CallSite <>p__73 = UIMapEditor.<>o__199.<>p__128;
		if (UIMapEditor.<>o__199.<>p__127 == null)
		{
			UIMapEditor.<>o__199.<>p__127 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target74 = UIMapEditor.<>o__199.<>p__127.Target;
		CallSite <>p__74 = UIMapEditor.<>o__199.<>p__127;
		if (UIMapEditor.<>o__199.<>p__126 == null)
		{
			UIMapEditor.<>o__199.<>p__126 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value19;
		if (!target73(<>p__73, target74(<>p__74, UIMapEditor.<>o__199.<>p__126.Target(UIMapEditor.<>o__199.<>p__126, arg, "ResourceMachineTradeSkillLevel"), null)))
		{
			value19 = "1";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__130 == null)
			{
				UIMapEditor.<>o__199.<>p__130 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target75 = UIMapEditor.<>o__199.<>p__130.Target;
			CallSite <>p__75 = UIMapEditor.<>o__199.<>p__130;
			if (UIMapEditor.<>o__199.<>p__129 == null)
			{
				UIMapEditor.<>o__199.<>p__129 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value19 = target75(<>p__75, UIMapEditor.<>o__199.<>p__129.Target(UIMapEditor.<>o__199.<>p__129, arg, "ResourceMachineTradeSkillLevel")).Value.ToString();
		}
		resourceMachineTradeSkillLevelInput.value = value19;
		UIInput resourceMachineNodeIDInput = this.ResourceMachineNodeIDInput;
		if (UIMapEditor.<>o__199.<>p__133 == null)
		{
			UIMapEditor.<>o__199.<>p__133 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target76 = UIMapEditor.<>o__199.<>p__133.Target;
		CallSite <>p__76 = UIMapEditor.<>o__199.<>p__133;
		if (UIMapEditor.<>o__199.<>p__132 == null)
		{
			UIMapEditor.<>o__199.<>p__132 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		Func<CallSite, object, object, object> target77 = UIMapEditor.<>o__199.<>p__132.Target;
		CallSite <>p__77 = UIMapEditor.<>o__199.<>p__132;
		if (UIMapEditor.<>o__199.<>p__131 == null)
		{
			UIMapEditor.<>o__199.<>p__131 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		string value20;
		if (!target76(<>p__76, target77(<>p__77, UIMapEditor.<>o__199.<>p__131.Target(UIMapEditor.<>o__199.<>p__131, arg, "ResourceMachineNodeID"), null)))
		{
			value20 = "0";
		}
		else
		{
			if (UIMapEditor.<>o__199.<>p__135 == null)
			{
				UIMapEditor.<>o__199.<>p__135 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
			}
			Func<CallSite, object, JValue> target78 = UIMapEditor.<>o__199.<>p__135.Target;
			CallSite <>p__78 = UIMapEditor.<>o__199.<>p__135;
			if (UIMapEditor.<>o__199.<>p__134 == null)
			{
				UIMapEditor.<>o__199.<>p__134 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			value20 = target78(<>p__78, UIMapEditor.<>o__199.<>p__134.Target(UIMapEditor.<>o__199.<>p__134, arg, "ResourceMachineNodeID")).Value.ToString();
		}
		resourceMachineNodeIDInput.value = value20;
		AEC instance = AEC.getInstance();
		if (UIMapEditor.<>o__199.<>p__137 == null)
		{
			UIMapEditor.<>o__199.<>p__137 = CallSite<Func<CallSite, object, JValue>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(JValue), typeof(UIMapEditor)));
		}
		Func<CallSite, object, JValue> target79 = UIMapEditor.<>o__199.<>p__137.Target;
		CallSite <>p__79 = UIMapEditor.<>o__199.<>p__137;
		if (UIMapEditor.<>o__199.<>p__136 == null)
		{
			UIMapEditor.<>o__199.<>p__136 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		instance.sendRequest(new RequestMapAssets((int)target79(<>p__79, UIMapEditor.<>o__199.<>p__136.Target(UIMapEditor.<>o__199.<>p__136, arg, "AssetBundle"))));
	}

	// Token: 0x06002F63 RID: 12131 RVA: 0x0013F3C4 File Offset: 0x0013D5C4
	private void BuildCurrentRequirementsPage()
	{
		if (!this.CurrentRequirementsScreenV2.activeSelf)
		{
			return;
		}
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object arg = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__200.<>p__0 == null)
		{
			UIMapEditor.<>o__200.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg2 = UIMapEditor.<>o__200.<>p__0.Target(UIMapEditor.<>o__200.<>p__0, arg, "requirements");
		int num = 0;
		foreach (GameObject gameObject in this.ExistingRequirementItems)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.ExistingRequirementItems.Clear();
		if (UIMapEditor.<>o__200.<>p__2 == null)
		{
			UIMapEditor.<>o__200.<>p__2 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target = UIMapEditor.<>o__200.<>p__2.Target;
		CallSite <>p__ = UIMapEditor.<>o__200.<>p__2;
		if (UIMapEditor.<>o__200.<>p__1 == null)
		{
			UIMapEditor.<>o__200.<>p__1 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target(<>p__, UIMapEditor.<>o__200.<>p__1.Target(UIMapEditor.<>o__200.<>p__1, arg2, null)))
		{
			if (UIMapEditor.<>o__200.<>p__6 == null)
			{
				UIMapEditor.<>o__200.<>p__6 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj in UIMapEditor.<>o__200.<>p__6.Target(UIMapEditor.<>o__200.<>p__6, arg2))
			{
				UIMapEditor.<>c__DisplayClass200_0 CS$<>8__locals1 = new UIMapEditor.<>c__DisplayClass200_0();
				num++;
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingRequirementPrefab, this.ExistingRequirementsTableObject.transform);
				gameObject2.SetActive(true);
				UIMapEditorExistingRequirementItem component = gameObject2.GetComponent<UIMapEditorExistingRequirementItem>();
				component.index = num;
				UIMapEditor.<>c__DisplayClass200_0 CS$<>8__locals2 = CS$<>8__locals1;
				if (UIMapEditor.<>o__200.<>p__4 == null)
				{
					UIMapEditor.<>o__200.<>p__4 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				Func<CallSite, object, string> target2 = UIMapEditor.<>o__200.<>p__4.Target;
				CallSite <>p__2 = UIMapEditor.<>o__200.<>p__4;
				if (UIMapEditor.<>o__200.<>p__3 == null)
				{
					UIMapEditor.<>o__200.<>p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				CS$<>8__locals2.requirementType = target2(<>p__2, UIMapEditor.<>o__200.<>p__3.Target(UIMapEditor.<>o__200.<>p__3, obj, "$type"));
				component.LabelTitle.text = this.RequirementLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals1.requirementType).Key;
				component.RequirementClassName = CS$<>8__locals1.requirementType;
				this.ExistingRequirementItems.Add(gameObject2);
				if (UIMapEditor.<>o__200.<>p__5 == null)
				{
					UIMapEditor.<>o__200.<>p__5 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForRequirement", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				UIMapEditor.<>o__200.<>p__5.Target(UIMapEditor.<>o__200.<>p__5, this, obj, this.GetRequirementProperites(CS$<>8__locals1.requirementType), CS$<>8__locals1.requirementType, component.PropertyEditItems);
			}
			this.CurrentRequirementCountLabel.text = num.ToString(CultureInfo.InvariantCulture) + " REQUIREMENT(S)";
		}
		this.ExistingRequirementsTable.Reposition();
		this.ExistingRequirementsScrollView.UpdatePosition();
	}

	// Token: 0x06002F64 RID: 12132 RVA: 0x0013F7E8 File Offset: 0x0013D9E8
	protected override void Init()
	{
		base.Init();
		this.HideEM();
		this.HideMachineAdderWindow();
		EventDelegate.Add(this.SearchInput.onChange, new EventDelegate.Callback(this.UpdateSearch));
		EventDelegate.Add(this.assetSearchInput.onChange, new EventDelegate.Callback(this.UpdateAssetDropdownSearch));
		this.ActionLabelAndClassnameDictionary.Add("Quest Objective", "MAQuestObjectiveCore");
		this.ActionLabelAndClassnameDictionary.Add("Quest String Set", "MAQuestStringSetCore");
		this.ActionLabelAndClassnameDictionary.Add("Exit Instance", "MAExitInstanceCore");
		this.ActionLabelAndClassnameDictionary.Add("Set NPC State", "MASetNPCStateCore");
		this.ActionLabelAndClassnameDictionary.Add("Set NPC Reaction", "MASetNPCReactionCore");
		this.ActionLabelAndClassnameDictionary.Add("Close Instance", "MACloseInstanceCore");
		this.ActionLabelAndClassnameDictionary.Add("Complete Cell", "MACompleteCellCore");
		this.ActionLabelAndClassnameDictionary.Add("Notify Cell", "MANotifyCellCore");
		this.ActionLabelAndClassnameDictionary.Add("Npc Notify Cell", "MANpcNotifyCellCore");
		this.ActionLabelAndClassnameDictionary.Add("Transfer Cell", "MATransferCellCore");
		this.ActionLabelAndClassnameDictionary.Add("Cast Spell", "MACastSpellCore");
		this.ActionLabelAndClassnameDictionary.Add("Dialogue", "CTADialogue");
		this.ActionLabelAndClassnameDictionary.Add("OpenApop", "CTAOpenApop");
		this.ActionLabelAndClassnameDictionary.Add("CTA Transfer Map", "CTATransferMap");
		this.ActionLabelAndClassnameDictionary.Add("Set Machine State", "MASetMachineStateCore");
		this.ActionLabelAndClassnameDictionary.Add("Trigger Machine", "MATriggerMachineCore");
		this.ActionLabelAndClassnameDictionary.Add("Abandon Quest", "MAAbandonQuestCore");
		this.ActionLabelAndClassnameDictionary.Add("Set Player Spawn", "MASetPlayerSpawnCore");
		this.ActionLabelAndClassnameDictionary.Add("Adjust War Meter", "MAAdjustWarMeterCore");
		this.ActionLabelAndClassnameDictionary.Add("Set Player Team ID", "MASetPlayerTeamID");
		this.ActionLabelAndClassnameDictionary.Add("Set Badge", "CTASetBadge");
		this.ActionLabelAndClassnameDictionary.Add("Remove Item", "MARemoveItemCore");
		this.ActionLabelAndClassnameDictionary.Add("Reset Ultimate", "MAResetUltimateCore");
		this.ActionLabelAndClassnameDictionary.Add("Barber Shop", "CTACustomize");
		this.RequirementLabelAndClassnameDictionary.Add("Bit Flag Required", "IABitFlagRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Bit Flag Value Required", "IABitFlagValueRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Class Equipped Required", "IAClassEquippedRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Item Equipped Required", "IAItemEquippedRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Item Required", "IAItemRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Level Required", "IALevelRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Machine State Required", "IAMachineStateRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Map Required", "IAMapRequired");
		this.RequirementLabelAndClassnameDictionary.Add("NPC State Required", "IANPCStateRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Player State Required", "IAPlayerStateRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Quest Completed", "IAQuestCompleted");
		this.RequirementLabelAndClassnameDictionary.Add("Quest Objective Completed", "IAQuestObjectiveCompleted");
		this.RequirementLabelAndClassnameDictionary.Add("Quest Objective Required", "IAQuestObjectiveRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Quest Required", "IAQuestRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Quest String Required", "IAQuestStringRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Trade Skill Level Required", "IATradeSkillLevelRequired");
		this.RequirementLabelAndClassnameDictionary.Add("User Required", "IAUserRequired");
		this.RequirementLabelAndClassnameDictionary.Add("War Progress Required", "IAWarProgressRequired");
		this.RequirementLabelAndClassnameDictionary.Add("All Monsters Cleared", "IAAllMonstersCleared");
		this.RequirementLabelAndClassnameDictionary.Add("Player Count Required", "IAPlayerCountRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Multiple Monsters Dead", "IAStateOnMultipleNPCsRequired");
		this.RequirementLabelAndClassnameDictionary.Add("Spawn Interaction Required", "IASpawnInteractRequired");
		this.RequirementLabelAndClassnameDictionary.Add("NPC Interaction Required", "IANPCInteractRequired");
		this.EntityTemplate.SetActive(false);
		this.entityListPrefab.SetActive(false);
		this.entityCategories = new List<GameObject>();
		this.entityPool = new ObjectPool<GameObject>(this.EntityTemplate, 0);
		this.ExistingRequirementPrefab.SetActive(false);
		this.ExistingRequirementPropertyItemPrefab.SetActive(false);
		this.ExistingActionPrefab.SetActive(false);
		this.ExistingActionPropertyItemPrefab.SetActive(false);
		this.AddRequirementPropertyItemPrefab.SetActive(false);
		this.AddRequirementPropertyEditItemList = new List<UINPCEditItem>();
		this.NewRequirementEditItemPool = new ObjectPool<GameObject>(this.AddRequirementPropertyItemPrefab, 0);
		this.AddActionPropertyItemPrefab.SetActive(false);
		this.AddActionPropertyEditItemList = new List<UINPCEditItem>();
		this.A_S_Pool = new ObjectPool<GameObject>(this.AddActionPropertyItemPrefab, 0);
		this.TransferPadAdderWindow.SetActive(false);
		AudioManager.PlaySfx("UI_Bag_Open");
		this.Refresh();
		AEC.getInstance().sendRequest(new RequestFavoriteMapAssets());
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x0013FD00 File Offset: 0x0013DF00
	private void PopulateMapEntities()
	{
		List<ComMapEntity> list = Game.Instance.AreaData.mapEntityPlayerSpawners;
		List<ComMapEntity> source = Game.Instance.AreaData.mapEntityTransferPads;
		List<ComMapEntity> mapEntityMachines = Game.Instance.AreaData.mapEntityMachines;
		if (!string.IsNullOrEmpty(this.searchText))
		{
			list = (from x in list
			where this.DoesEntityContainText(x, this.searchText)
			select x).ToList<ComMapEntity>();
			source = (from x in source
			where this.DoesEntityContainText(x, this.searchText)
			select x).ToList<ComMapEntity>();
		}
		GameObject gameObject = this.entityPool.Get();
		gameObject.transform.SetParent(this.EntityTemplate.transform.parent, false);
		gameObject.SetActive(true);
		MapEntityDropDown component = gameObject.GetComponent<MapEntityDropDown>();
		component.Type = "Player Spawners";
		component.BuildList(list, this.searchText, null);
		this.entityCategories.Add(gameObject);
		gameObject = this.entityPool.Get();
		gameObject.transform.SetParent(this.EntityTemplate.transform.parent, false);
		gameObject.SetActive(true);
		UIMapEditor.nextMachineId = 1;
		MapEntityDropDown component2 = gameObject.GetComponent<MapEntityDropDown>();
		component2.Type = "Machines";
		component2.BuildList(mapEntityMachines, this.searchText, (this.selectedMapEntityItem != null) ? this.selectedMapEntityItem.entity : null);
		this.entityCategories.Add(gameObject);
	}

	// Token: 0x06002F66 RID: 12134 RVA: 0x0013FE4D File Offset: 0x0013E04D
	public void checkIfEntityWasSelected(UIMapEntityItem uiMapEntityItem)
	{
		if (uiMapEntityItem.entity.ID == this.lastSelectedMapEntityID)
		{
			this.selectedMapEntityItem = uiMapEntityItem;
		}
	}

	// Token: 0x06002F67 RID: 12135 RVA: 0x0013FE69 File Offset: 0x0013E069
	public void UpdateAndRefresh(ComMapEntity updatedMapEntity = null, bool machineAdded = false)
	{
		if (updatedMapEntity != null && this.selectedMapEntityItem != null)
		{
			this.selectedMapEntityItem.entity = updatedMapEntity;
		}
		this.wasResponseUpdate = true;
		this.Refresh();
	}

	// Token: 0x06002F68 RID: 12136 RVA: 0x0013FE98 File Offset: 0x0013E098
	protected void Refresh()
	{
		this.EmptyList();
		this.PopulateMapEntities();
		this.EntityTable.Reposition();
		if (this.wasResponseUpdate)
		{
			this.wasResponseUpdate = false;
			this.ScrollView.GetComponent<UIScrollView>().UpdatePosition();
		}
		else
		{
			this.ScrollView.GetComponent<UIScrollView>().ResetPosition();
		}
		this.RefreshRequirements();
		this.RefreshActions();
		if (Game.Instance.TesterMode)
		{
			this.RefreshMachineLabels();
		}
	}

	// Token: 0x06002F69 RID: 12137 RVA: 0x0013FF0B File Offset: 0x0013E10B
	public void ClearSearch()
	{
		this.searchText = "";
		this.SearchInput.value = "";
		this.Refresh();
	}

	// Token: 0x06002F6A RID: 12138 RVA: 0x0013FF2E File Offset: 0x0013E12E
	public void ClearAssetDropdownSearch()
	{
		this.assetSearchText = "";
		this.assetSearchInput.value = "";
		this.UpdateEditMachineAssetDropDownListViaSearch();
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x0013FF51 File Offset: 0x0013E151
	private void UpdateSearch()
	{
		this.searchText = this.SearchInput.value.ToLower();
		this.Refresh();
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x0013FF6F File Offset: 0x0013E16F
	private void UpdateAssetDropdownSearch()
	{
		this.assetSearchText = this.assetSearchInput.value;
		this.UpdateEditMachineAssetDropDownListViaSearch();
		this.Refresh();
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x0013FF8E File Offset: 0x0013E18E
	private bool DoesEntityContainText(ComMapEntity entity, string text)
	{
		text = text.ToLower();
		return entity.MapID.ToString(CultureInfo.InvariantCulture).Contains(text) || entity.CellID.ToString(CultureInfo.InvariantCulture).Contains(text);
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x0013FFC8 File Offset: 0x0013E1C8
	private void EmptyList()
	{
		foreach (GameObject gameObject in this.entityCategories)
		{
			gameObject.GetComponent<MapEntityDropDown>().Clear();
			this.entityPool.Release(gameObject);
		}
		this.entityCategories.Clear();
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x00140038 File Offset: 0x0013E238
	public void AddPlayerSpawner()
	{
		Player me = Entities.Instance.me;
		float x = me.position.x;
		float y = me.position.y;
		float z = me.position.z;
		int num = (int)Math.Round((double)me.rotation.eulerAngles.y, 1);
		AEC.getInstance().sendRequest(new RequestAddMapEntity(MapEntityTypes.PlayerSpawner, "", x, y, z, (float)num, 0f, 0f));
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x001400B0 File Offset: 0x0013E2B0
	public void AddTransferPad()
	{
		if (string.IsNullOrEmpty(this.TPA_AssetBundle.value))
		{
			this.TPA_AssetBundle.value = "2240";
		}
		if (string.IsNullOrEmpty(this.TPA_AssetName.value))
		{
			this.TPA_AssetName.value = "TransferPad";
		}
		if (string.IsNullOrEmpty(this.TPA_ScaleX.value))
		{
			this.TPA_ScaleX.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPA_ScaleY.value))
		{
			this.TPA_ScaleY.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPA_ScaleZ.value))
		{
			this.TPA_ScaleZ.value = "1";
		}
		string text = Guid.NewGuid().ToString();
		JObject jobject = new JObject(new object[]
		{
			new JProperty("AssetBundle", int.Parse(this.TPA_AssetBundle.value)),
			new JProperty("AssetName", this.TPA_AssetName.value),
			new JProperty("UniqueID", text),
			new JProperty("SpawnID", int.Parse(this.TPA_SpawnID.value)),
			new JProperty("AreaID", int.Parse(this.TPA_AreaID.value)),
			new JProperty("CellID", int.Parse(this.TPA_CellID.value)),
			new JProperty("ShowConfirmation", this.TPA_ShowConfirmation.value),
			new JProperty("ScaleX", int.Parse(this.TPA_ScaleX.value)),
			new JProperty("ScaleY", int.Parse(this.TPA_ScaleY.value)),
			new JProperty("ScaleZ", int.Parse(this.TPA_ScaleZ.value)),
			new JProperty("KillAllMonsters", false)
		});
		UIMapEditor.retainer["AssetBundle"] = this.TPA_AssetBundle.value;
		UIMapEditor.retainer["AssetName"] = this.TPA_AssetName.value;
		UIMapEditor.retainer["UniqueID"] = text;
		UIMapEditor.retainer["SpawnID"] = this.TPA_SpawnID.value;
		UIMapEditor.retainer["AreaID"] = this.TPA_AreaID.value;
		UIMapEditor.retainer["CellID"] = this.TPA_CellID.value;
		UIMapEditor.retainer["ShowConfirmation"] = this.TPA_ShowConfirmation.value.ToString(CultureInfo.InvariantCulture);
		UIMapEditor.retainer["ScaleX"] = this.TPA_ScaleX.value;
		UIMapEditor.retainer["ScaleY"] = this.TPA_ScaleY.value;
		UIMapEditor.retainer["ScaleZ"] = this.TPA_ScaleZ.value;
		UIMapEditor.retainer["KillAllMonsters"] = false.ToString(CultureInfo.InvariantCulture);
		Player me = Entities.Instance.me;
		float x = me.position.x;
		float y = me.position.y;
		float z = me.position.z;
		int num = (int)Math.Round((double)me.rotation.eulerAngles.y, 1);
		AEC.getInstance().sendRequest(new RequestAddMapEntity(MapEntityTypes.TransferPad, jobject.ToString(), x, y, z, (float)num, 0f, 0f));
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x00140464 File Offset: 0x0013E664
	public void UpdatePlayerSpawner()
	{
		this.HideEditPlayerSpawner();
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.PlayerSpawner, this.selectedMapEntityItem.entity.Data, this.selectedMapEntityItem.entity.ID, true, null));
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x001404A0 File Offset: 0x0013E6A0
	public void UpdateTransferPad()
	{
		if (!UIMapEditor.retainer.ContainsKey("UniqueID"))
		{
			Debug.LogError("No uniqueID found. Update transfer pad failed");
			return;
		}
		if (string.IsNullOrEmpty(this.TPE_AssetBundle.value))
		{
			this.TPE_AssetBundle.value = "2240";
		}
		if (string.IsNullOrEmpty(this.TPE_AssetName.value))
		{
			this.TPE_AssetName.value = "TransferPad";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleX.value))
		{
			this.TPE_ScaleX.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleY.value))
		{
			this.TPE_ScaleY.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleZ.value))
		{
			this.TPE_ScaleZ.value = "1";
		}
		JObject jobject = new JObject(new object[]
		{
			new JProperty("AssetBundle", int.Parse(this.TPE_AssetBundle.value)),
			new JProperty("MapEntityID", this.selectedMapEntityItem.entity.ID),
			new JProperty("AssetName", this.TPE_AssetName.value),
			new JProperty("UniqueID", UIMapEditor.retainer["UniqueID"]),
			new JProperty("SpawnID", int.Parse(this.TPE_SpawnID.value)),
			new JProperty("AreaID", int.Parse(this.TPE_AreaID.value)),
			new JProperty("CellID", int.Parse(this.TPE_CellID.value)),
			new JProperty("ShowConfirmation", this.TPE_ShowConfirmation.value),
			new JProperty("ScaleX", int.Parse(this.TPE_ScaleX.value)),
			new JProperty("ScaleY", int.Parse(this.TPE_ScaleY.value)),
			new JProperty("ScaleZ", int.Parse(this.TPE_ScaleZ.value)),
			new JProperty("KillAllMonsters", this.TPE_KillAllMonsters.value)
		});
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.TransferPad, jobject.ToString(), this.selectedMapEntityItem.entity.ID, false, null));
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x0014072C File Offset: 0x0013E92C
	public void MoveTransferPadToPlayerLocation()
	{
		if (string.IsNullOrEmpty(this.TPE_AssetBundle.value))
		{
			this.TPE_AssetBundle.value = "2240";
		}
		if (string.IsNullOrEmpty(this.TPE_AssetName.value))
		{
			this.TPE_AssetName.value = "TransferPad";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleX.value))
		{
			this.TPE_ScaleX.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleY.value))
		{
			this.TPE_ScaleY.value = "1";
		}
		if (string.IsNullOrEmpty(this.TPE_ScaleZ.value))
		{
			this.TPE_ScaleZ.value = "1";
		}
		JObject jobject = new JObject(new object[]
		{
			new JProperty("AssetBundle", int.Parse(this.TPE_AssetBundle.value)),
			new JProperty("MapEntityID", this.selectedMapEntityItem.entity.ID),
			new JProperty("AssetName", this.TPE_AssetName.value),
			new JProperty("UniqueID", Guid.NewGuid().ToString()),
			new JProperty("SpawnID", int.Parse(this.TPE_SpawnID.value)),
			new JProperty("AreaID", int.Parse(this.TPE_AreaID.value)),
			new JProperty("CellID", int.Parse(this.TPE_CellID.value)),
			new JProperty("ShowConfirmation", this.TPE_ShowConfirmation.value),
			new JProperty("ScaleX", int.Parse(this.TPE_ScaleX.value)),
			new JProperty("ScaleY", int.Parse(this.TPE_ScaleY.value)),
			new JProperty("ScaleZ", int.Parse(this.TPE_ScaleZ.value)),
			new JProperty("KillAllMonsters", this.TPE_KillAllMonsters.value)
		});
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.TransferPad, jobject.ToString(), this.selectedMapEntityItem.entity.ID, true, null));
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x001409A0 File Offset: 0x0013EBA0
	private void EnableGizmo()
	{
		if (this.selectedMapEntityItem != null)
		{
			if (this.gizmoTarget != null)
			{
				Gizmo.Disable(this.gizmoTarget);
			}
			this.gizmoTarget = UIMapEditor.go_dict[this.selectedMapEntityItem.entity.ID].transform;
			Gizmo.Enable(this.gizmoTarget, delegate(Transform onUpdate)
			{
				UIInput editMachinePosX = this.EditMachinePosX;
				Vector3 vector = onUpdate.position;
				editMachinePosX.value = vector.x.ToString();
				UIInput editMachinePosY = this.EditMachinePosY;
				vector = onUpdate.position;
				editMachinePosY.value = vector.y.ToString();
				UIInput editMachinePosZ = this.EditMachinePosZ;
				vector = onUpdate.position;
				editMachinePosZ.value = vector.z.ToString();
				UIInput editMachineScaleX = this.EditMachineScaleX;
				vector = onUpdate.localScale;
				editMachineScaleX.value = vector.x.ToString();
				UIInput editMachineScaleY = this.EditMachineScaleY;
				vector = onUpdate.localScale;
				editMachineScaleY.value = vector.y.ToString();
				UIInput editMachineScaleZ = this.EditMachineScaleZ;
				vector = onUpdate.localScale;
				editMachineScaleZ.value = vector.z.ToString();
				this.EditMachineRotY.value = ((int)onUpdate.rotation.eulerAngles.y).ToString();
			}, false, true, false);
		}
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x00140A14 File Offset: 0x0013EC14
	public void OnMapEntityClicked(UIMapEntityItem selected)
	{
		if (selected == null)
		{
			return;
		}
		this.selectedMapEntityItem = selected;
		this.lastSelectedMapEntityID = selected.entity.ID;
		foreach (GameObject gameObject in this.entityCategories)
		{
			foreach (GameObject gameObject2 in gameObject.GetComponent<MapEntityDropDown>().Contents)
			{
				UIMapEntityItem component = gameObject2.GetComponent<UIMapEntityItem>();
				if (component.entity == selected.entity)
				{
					component.Highlight.SetActive(true);
				}
				else
				{
					component.Highlight.SetActive(false);
				}
			}
		}
		if (selected.entity.Type == MapEntityTypes.TransferPad)
		{
			this.ShowETP();
			object arg = JsonConvert.DeserializeObject<object>(selected.entity.Data);
			UIToggle tpe_ShowConfirmation = this.TPE_ShowConfirmation;
			if (UIMapEditor.<>o__219.<>p__1 == null)
			{
				UIMapEditor.<>o__219.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(bool), typeof(UIMapEditor)));
			}
			Func<CallSite, object, bool> target = UIMapEditor.<>o__219.<>p__1.Target;
			CallSite <>p__ = UIMapEditor.<>o__219.<>p__1;
			if (UIMapEditor.<>o__219.<>p__0 == null)
			{
				UIMapEditor.<>o__219.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			tpe_ShowConfirmation.value = target(<>p__, UIMapEditor.<>o__219.<>p__0.Target(UIMapEditor.<>o__219.<>p__0, arg, "ShowConfirmation"));
			UIMapEditor.retainer["ShowConfirmation"] = this.TPE_ShowConfirmation.value.ToString(CultureInfo.InvariantCulture);
			Dictionary<string, string> dictionary = UIMapEditor.retainer;
			string key = "AssetBundle";
			UIInput tpe_AssetBundle = this.TPE_AssetBundle;
			if (UIMapEditor.<>o__219.<>p__3 == null)
			{
				UIMapEditor.<>o__219.<>p__3 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target2 = UIMapEditor.<>o__219.<>p__3.Target;
			CallSite <>p__2 = UIMapEditor.<>o__219.<>p__3;
			if (UIMapEditor.<>o__219.<>p__2 == null)
			{
				UIMapEditor.<>o__219.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary[key] = (tpe_AssetBundle.value = target2(<>p__2, UIMapEditor.<>o__219.<>p__2.Target(UIMapEditor.<>o__219.<>p__2, arg, "AssetBundle")));
			Dictionary<string, string> dictionary2 = UIMapEditor.retainer;
			string key2 = "AssetName";
			UIInput tpe_AssetName = this.TPE_AssetName;
			if (UIMapEditor.<>o__219.<>p__5 == null)
			{
				UIMapEditor.<>o__219.<>p__5 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target3 = UIMapEditor.<>o__219.<>p__5.Target;
			CallSite <>p__3 = UIMapEditor.<>o__219.<>p__5;
			if (UIMapEditor.<>o__219.<>p__4 == null)
			{
				UIMapEditor.<>o__219.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary2[key2] = (tpe_AssetName.value = target3(<>p__3, UIMapEditor.<>o__219.<>p__4.Target(UIMapEditor.<>o__219.<>p__4, arg, "AssetName")));
			Dictionary<string, string> dictionary3 = UIMapEditor.retainer;
			string key3 = "UniqueID";
			if (UIMapEditor.<>o__219.<>p__7 == null)
			{
				UIMapEditor.<>o__219.<>p__7 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target4 = UIMapEditor.<>o__219.<>p__7.Target;
			CallSite <>p__4 = UIMapEditor.<>o__219.<>p__7;
			if (UIMapEditor.<>o__219.<>p__6 == null)
			{
				UIMapEditor.<>o__219.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary3[key3] = target4(<>p__4, UIMapEditor.<>o__219.<>p__6.Target(UIMapEditor.<>o__219.<>p__6, arg, "UniqueID"));
			Dictionary<string, string> dictionary4 = UIMapEditor.retainer;
			string key4 = "SpawnID";
			UIInput tpe_SpawnID = this.TPE_SpawnID;
			if (UIMapEditor.<>o__219.<>p__9 == null)
			{
				UIMapEditor.<>o__219.<>p__9 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target5 = UIMapEditor.<>o__219.<>p__9.Target;
			CallSite <>p__5 = UIMapEditor.<>o__219.<>p__9;
			if (UIMapEditor.<>o__219.<>p__8 == null)
			{
				UIMapEditor.<>o__219.<>p__8 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary4[key4] = (tpe_SpawnID.value = target5(<>p__5, UIMapEditor.<>o__219.<>p__8.Target(UIMapEditor.<>o__219.<>p__8, arg, "SpawnID")));
			Dictionary<string, string> dictionary5 = UIMapEditor.retainer;
			string key5 = "AreaID";
			UIInput tpe_AreaID = this.TPE_AreaID;
			if (UIMapEditor.<>o__219.<>p__11 == null)
			{
				UIMapEditor.<>o__219.<>p__11 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target6 = UIMapEditor.<>o__219.<>p__11.Target;
			CallSite <>p__6 = UIMapEditor.<>o__219.<>p__11;
			if (UIMapEditor.<>o__219.<>p__10 == null)
			{
				UIMapEditor.<>o__219.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary5[key5] = (tpe_AreaID.value = target6(<>p__6, UIMapEditor.<>o__219.<>p__10.Target(UIMapEditor.<>o__219.<>p__10, arg, "AreaID")));
			Dictionary<string, string> dictionary6 = UIMapEditor.retainer;
			string key6 = "CellID";
			UIInput tpe_CellID = this.TPE_CellID;
			if (UIMapEditor.<>o__219.<>p__13 == null)
			{
				UIMapEditor.<>o__219.<>p__13 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target7 = UIMapEditor.<>o__219.<>p__13.Target;
			CallSite <>p__7 = UIMapEditor.<>o__219.<>p__13;
			if (UIMapEditor.<>o__219.<>p__12 == null)
			{
				UIMapEditor.<>o__219.<>p__12 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary6[key6] = (tpe_CellID.value = target7(<>p__7, UIMapEditor.<>o__219.<>p__12.Target(UIMapEditor.<>o__219.<>p__12, arg, "CellID")));
			Dictionary<string, string> dictionary7 = UIMapEditor.retainer;
			string key7 = "ScaleX";
			UIInput tpe_ScaleX = this.TPE_ScaleX;
			if (UIMapEditor.<>o__219.<>p__15 == null)
			{
				UIMapEditor.<>o__219.<>p__15 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target8 = UIMapEditor.<>o__219.<>p__15.Target;
			CallSite <>p__8 = UIMapEditor.<>o__219.<>p__15;
			if (UIMapEditor.<>o__219.<>p__14 == null)
			{
				UIMapEditor.<>o__219.<>p__14 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary7[key7] = (tpe_ScaleX.value = target8(<>p__8, UIMapEditor.<>o__219.<>p__14.Target(UIMapEditor.<>o__219.<>p__14, arg, "ScaleX")));
			Dictionary<string, string> dictionary8 = UIMapEditor.retainer;
			string key8 = "ScaleY";
			UIInput tpe_ScaleY = this.TPE_ScaleY;
			if (UIMapEditor.<>o__219.<>p__17 == null)
			{
				UIMapEditor.<>o__219.<>p__17 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target9 = UIMapEditor.<>o__219.<>p__17.Target;
			CallSite <>p__9 = UIMapEditor.<>o__219.<>p__17;
			if (UIMapEditor.<>o__219.<>p__16 == null)
			{
				UIMapEditor.<>o__219.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary8[key8] = (tpe_ScaleY.value = target9(<>p__9, UIMapEditor.<>o__219.<>p__16.Target(UIMapEditor.<>o__219.<>p__16, arg, "ScaleY")));
			Dictionary<string, string> dictionary9 = UIMapEditor.retainer;
			string key9 = "ScaleZ";
			UIInput tpe_ScaleZ = this.TPE_ScaleZ;
			if (UIMapEditor.<>o__219.<>p__19 == null)
			{
				UIMapEditor.<>o__219.<>p__19 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target10 = UIMapEditor.<>o__219.<>p__19.Target;
			CallSite <>p__10 = UIMapEditor.<>o__219.<>p__19;
			if (UIMapEditor.<>o__219.<>p__18 == null)
			{
				UIMapEditor.<>o__219.<>p__18 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary9[key9] = (tpe_ScaleZ.value = target10(<>p__10, UIMapEditor.<>o__219.<>p__18.Target(UIMapEditor.<>o__219.<>p__18, arg, "ScaleZ")));
			UIToggle tpe_KillAllMonsters = this.TPE_KillAllMonsters;
			if (UIMapEditor.<>o__219.<>p__21 == null)
			{
				UIMapEditor.<>o__219.<>p__21 = CallSite<Func<CallSite, object, bool>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(bool), typeof(UIMapEditor)));
			}
			Func<CallSite, object, bool> target11 = UIMapEditor.<>o__219.<>p__21.Target;
			CallSite <>p__11 = UIMapEditor.<>o__219.<>p__21;
			if (UIMapEditor.<>o__219.<>p__20 == null)
			{
				UIMapEditor.<>o__219.<>p__20 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			tpe_KillAllMonsters.value = target11(<>p__11, UIMapEditor.<>o__219.<>p__20.Target(UIMapEditor.<>o__219.<>p__20, arg, "KillAllMonsters"));
			UIMapEditor.retainer["KillAllMonsters"] = this.TPE_KillAllMonsters.value.ToString(CultureInfo.InvariantCulture);
			return;
		}
		if (selected.entity.Type == MapEntityTypes.PlayerSpawner)
		{
			this.ShowEditPlayerSpawner();
			return;
		}
		if (selected.entity.Type == MapEntityTypes.Machine)
		{
			object arg2 = JsonConvert.DeserializeObject<object>(selected.entity.Data);
			Dictionary<string, string> dictionary10 = UIMapEditor.retainer;
			string key10 = "UniqueID";
			if (UIMapEditor.<>o__219.<>p__23 == null)
			{
				UIMapEditor.<>o__219.<>p__23 = CallSite<Func<CallSite, object, int>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(int), typeof(UIMapEditor)));
			}
			Func<CallSite, object, int> target12 = UIMapEditor.<>o__219.<>p__23.Target;
			CallSite <>p__12 = UIMapEditor.<>o__219.<>p__23;
			if (UIMapEditor.<>o__219.<>p__22 == null)
			{
				UIMapEditor.<>o__219.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			dictionary10[key10] = target12(<>p__12, UIMapEditor.<>o__219.<>p__22.Target(UIMapEditor.<>o__219.<>p__22, arg2, "UniqueID")).ToString(CultureInfo.InvariantCulture);
			this.BuildDetailsScreen();
			this.RefreshRequirements();
			this.RefreshActions();
			if (!this.MEditor.activeSelf)
			{
				this.ShowMachineEditor();
			}
			else if (this.AddNewRequirementScreen.activeSelf || this.CurrentRequirementsScreenV2.activeSelf)
			{
				this.ShowCurrentRequirementsPage();
			}
			else if (this.AddActionsScreen.activeSelf || this.CurrentActionsScreenV2.activeSelf)
			{
				this.ShowActionsPage();
			}
			if (UIMapEditor.<>o__219.<>p__25 == null)
			{
				UIMapEditor.<>o__219.<>p__25 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target13 = UIMapEditor.<>o__219.<>p__25.Target;
			CallSite <>p__13 = UIMapEditor.<>o__219.<>p__25;
			if (UIMapEditor.<>o__219.<>p__24 == null)
			{
				UIMapEditor.<>o__219.<>p__24 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			if (target13(<>p__13, UIMapEditor.<>o__219.<>p__24.Target(UIMapEditor.<>o__219.<>p__24, arg2, "machineType")).Replace(" ", "").Equals("ResourceMachine"))
			{
				this.ResourceMachinePropertiesWindow.SetActive(true);
				if (this.ResourceMachineTradeSkillTypeDropDownList.items.Count < 2)
				{
					this.ResourceMachineTradeSkillTypeDropDownList.items.AddRange(Enum.GetNames(typeof(TradeSkillType)).ToList<string>());
					if (UIMapEditor.<>o__219.<>p__28 == null)
					{
						UIMapEditor.<>o__219.<>p__28 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					Func<CallSite, object, bool> target14 = UIMapEditor.<>o__219.<>p__28.Target;
					CallSite <>p__14 = UIMapEditor.<>o__219.<>p__28;
					if (UIMapEditor.<>o__219.<>p__27 == null)
					{
						UIMapEditor.<>o__219.<>p__27 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.Equal, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
						}));
					}
					Func<CallSite, object, object, object> target15 = UIMapEditor.<>o__219.<>p__27.Target;
					CallSite <>p__15 = UIMapEditor.<>o__219.<>p__27;
					if (UIMapEditor.<>o__219.<>p__26 == null)
					{
						UIMapEditor.<>o__219.<>p__26 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
						}));
					}
					if (target14(<>p__14, target15(<>p__15, UIMapEditor.<>o__219.<>p__26.Target(UIMapEditor.<>o__219.<>p__26, arg2, "TradeSkillType"), null)))
					{
						this.ResourceMachineTradeSkillTypeDropDownList.SetToIndex(1, true);
					}
				}
				if (this.ResourceMachineItemTypeDropDownList.items.Count < 2)
				{
					this.ResourceMachineItemTypeDropDownList.items.AddRange(Enum.GetNames(typeof(ItemType)).ToList<string>());
				}
				if (this.ResourceMachineEquipItemSlotDropDownList.items.Count < 2)
				{
					this.ResourceMachineEquipItemSlotDropDownList.items.AddRange(Enum.GetNames(typeof(EquipItemSlot)).ToList<string>());
				}
			}
		}
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x001416A4 File Offset: 0x0013F8A4
	private void BuildCurrentActionsPage()
	{
		if (!this.CurrentActionsScreenV2.activeSelf)
		{
			return;
		}
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object arg = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		if (UIMapEditor.<>o__220.<>p__0 == null)
		{
			UIMapEditor.<>o__220.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg2 = UIMapEditor.<>o__220.<>p__0.Target(UIMapEditor.<>o__220.<>p__0, arg, "actions");
		if (UIMapEditor.<>o__220.<>p__1 == null)
		{
			UIMapEditor.<>o__220.<>p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg3 = UIMapEditor.<>o__220.<>p__1.Target(UIMapEditor.<>o__220.<>p__1, arg, "ctaActions");
		if (UIMapEditor.<>o__220.<>p__2 == null)
		{
			UIMapEditor.<>o__220.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg4 = UIMapEditor.<>o__220.<>p__2.Target(UIMapEditor.<>o__220.<>p__2, arg, "exitCTActions");
		if (UIMapEditor.<>o__220.<>p__3 == null)
		{
			UIMapEditor.<>o__220.<>p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg5 = UIMapEditor.<>o__220.<>p__3.Target(UIMapEditor.<>o__220.<>p__3, arg, "exitActions");
		if (UIMapEditor.<>o__220.<>p__4 == null)
		{
			UIMapEditor.<>o__220.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg6 = UIMapEditor.<>o__220.<>p__4.Target(UIMapEditor.<>o__220.<>p__4, arg, "stayCTActions");
		if (UIMapEditor.<>o__220.<>p__5 == null)
		{
			UIMapEditor.<>o__220.<>p__5 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		object arg7 = UIMapEditor.<>o__220.<>p__5.Target(UIMapEditor.<>o__220.<>p__5, arg, "stayActions");
		int num = 0;
		foreach (GameObject gameObject in this.ExistingActionItems)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		this.ExistingActionItems.Clear();
		if (UIMapEditor.<>o__220.<>p__9 == null)
		{
			UIMapEditor.<>o__220.<>p__9 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		foreach (object obj in UIMapEditor.<>o__220.<>p__9.Target(UIMapEditor.<>o__220.<>p__9, arg2))
		{
			UIMapEditor.<>c__DisplayClass220_0 CS$<>8__locals1 = new UIMapEditor.<>c__DisplayClass220_0();
			num++;
			GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
			gameObject2.SetActive(true);
			UIMapEditorExistingActionItem component = gameObject2.GetComponent<UIMapEditorExistingActionItem>();
			component.index = num;
			UIMapEditor.<>c__DisplayClass220_0 CS$<>8__locals2 = CS$<>8__locals1;
			if (UIMapEditor.<>o__220.<>p__7 == null)
			{
				UIMapEditor.<>o__220.<>p__7 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target = UIMapEditor.<>o__220.<>p__7.Target;
			CallSite <>p__ = UIMapEditor.<>o__220.<>p__7;
			if (UIMapEditor.<>o__220.<>p__6 == null)
			{
				UIMapEditor.<>o__220.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			CS$<>8__locals2.actionType = target(<>p__, UIMapEditor.<>o__220.<>p__6.Target(UIMapEditor.<>o__220.<>p__6, obj, "$type"));
			component.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals1.actionType).Key;
			component.ActionClassName = CS$<>8__locals1.actionType;
			this.ExistingActionItems.Add(gameObject2);
			if (UIMapEditor.<>o__220.<>p__8 == null)
			{
				UIMapEditor.<>o__220.<>p__8 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__220.<>p__8.Target(UIMapEditor.<>o__220.<>p__8, this, obj, this.GetActionProperties(CS$<>8__locals1.actionType), CS$<>8__locals1.actionType, component.PropertyEditItems);
		}
		if (UIMapEditor.<>o__220.<>p__13 == null)
		{
			UIMapEditor.<>o__220.<>p__13 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
		}
		foreach (object obj2 in UIMapEditor.<>o__220.<>p__13.Target(UIMapEditor.<>o__220.<>p__13, arg3))
		{
			UIMapEditor.<>c__DisplayClass220_1 CS$<>8__locals3 = new UIMapEditor.<>c__DisplayClass220_1();
			num++;
			GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
			gameObject3.SetActive(true);
			UIMapEditorExistingActionItem component2 = gameObject3.GetComponent<UIMapEditorExistingActionItem>();
			component2.index = num;
			UIMapEditor.<>c__DisplayClass220_1 CS$<>8__locals4 = CS$<>8__locals3;
			if (UIMapEditor.<>o__220.<>p__11 == null)
			{
				UIMapEditor.<>o__220.<>p__11 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
			}
			Func<CallSite, object, string> target2 = UIMapEditor.<>o__220.<>p__11.Target;
			CallSite <>p__2 = UIMapEditor.<>o__220.<>p__11;
			if (UIMapEditor.<>o__220.<>p__10 == null)
			{
				UIMapEditor.<>o__220.<>p__10 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			CS$<>8__locals4.actionType = target2(<>p__2, UIMapEditor.<>o__220.<>p__10.Target(UIMapEditor.<>o__220.<>p__10, obj2, "$type"));
			component2.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals3.actionType).Key;
			component2.ActionClassName = CS$<>8__locals3.actionType;
			this.ExistingActionItems.Add(gameObject3);
			if (UIMapEditor.<>o__220.<>p__12 == null)
			{
				UIMapEditor.<>o__220.<>p__12 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			UIMapEditor.<>o__220.<>p__12.Target(UIMapEditor.<>o__220.<>p__12, this, obj2, this.GetActionProperties(CS$<>8__locals3.actionType), CS$<>8__locals3.actionType, component2.PropertyEditItems);
		}
		if (UIMapEditor.<>o__220.<>p__15 == null)
		{
			UIMapEditor.<>o__220.<>p__15 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target3 = UIMapEditor.<>o__220.<>p__15.Target;
		CallSite <>p__3 = UIMapEditor.<>o__220.<>p__15;
		if (UIMapEditor.<>o__220.<>p__14 == null)
		{
			UIMapEditor.<>o__220.<>p__14 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target3(<>p__3, UIMapEditor.<>o__220.<>p__14.Target(UIMapEditor.<>o__220.<>p__14, arg4, null)))
		{
			if (UIMapEditor.<>o__220.<>p__19 == null)
			{
				UIMapEditor.<>o__220.<>p__19 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj3 in UIMapEditor.<>o__220.<>p__19.Target(UIMapEditor.<>o__220.<>p__19, arg4))
			{
				UIMapEditor.<>c__DisplayClass220_2 CS$<>8__locals5 = new UIMapEditor.<>c__DisplayClass220_2();
				num++;
				GameObject gameObject4 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
				gameObject4.SetActive(true);
				UIMapEditorExistingActionItem component3 = gameObject4.GetComponent<UIMapEditorExistingActionItem>();
				component3.index = num;
				UIMapEditor.<>c__DisplayClass220_2 CS$<>8__locals6 = CS$<>8__locals5;
				if (UIMapEditor.<>o__220.<>p__17 == null)
				{
					UIMapEditor.<>o__220.<>p__17 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				Func<CallSite, object, string> target4 = UIMapEditor.<>o__220.<>p__17.Target;
				CallSite <>p__4 = UIMapEditor.<>o__220.<>p__17;
				if (UIMapEditor.<>o__220.<>p__16 == null)
				{
					UIMapEditor.<>o__220.<>p__16 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				CS$<>8__locals6.actionType = target4(<>p__4, UIMapEditor.<>o__220.<>p__16.Target(UIMapEditor.<>o__220.<>p__16, obj3, "$type"));
				component3.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals5.actionType).Key;
				component3.ActionClassName = CS$<>8__locals5.actionType;
				this.ExistingActionItems.Add(gameObject4);
				if (UIMapEditor.<>o__220.<>p__18 == null)
				{
					UIMapEditor.<>o__220.<>p__18 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				UIMapEditor.<>o__220.<>p__18.Target(UIMapEditor.<>o__220.<>p__18, this, obj3, this.GetActionProperties(CS$<>8__locals5.actionType), CS$<>8__locals5.actionType, component3.PropertyEditItems, "Exit");
			}
		}
		if (UIMapEditor.<>o__220.<>p__21 == null)
		{
			UIMapEditor.<>o__220.<>p__21 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target5 = UIMapEditor.<>o__220.<>p__21.Target;
		CallSite <>p__5 = UIMapEditor.<>o__220.<>p__21;
		if (UIMapEditor.<>o__220.<>p__20 == null)
		{
			UIMapEditor.<>o__220.<>p__20 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target5(<>p__5, UIMapEditor.<>o__220.<>p__20.Target(UIMapEditor.<>o__220.<>p__20, arg5, null)))
		{
			if (UIMapEditor.<>o__220.<>p__25 == null)
			{
				UIMapEditor.<>o__220.<>p__25 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj4 in UIMapEditor.<>o__220.<>p__25.Target(UIMapEditor.<>o__220.<>p__25, arg5))
			{
				UIMapEditor.<>c__DisplayClass220_3 CS$<>8__locals7 = new UIMapEditor.<>c__DisplayClass220_3();
				num++;
				GameObject gameObject5 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
				gameObject5.SetActive(true);
				UIMapEditorExistingActionItem component4 = gameObject5.GetComponent<UIMapEditorExistingActionItem>();
				component4.index = num;
				UIMapEditor.<>c__DisplayClass220_3 CS$<>8__locals8 = CS$<>8__locals7;
				if (UIMapEditor.<>o__220.<>p__23 == null)
				{
					UIMapEditor.<>o__220.<>p__23 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				Func<CallSite, object, string> target6 = UIMapEditor.<>o__220.<>p__23.Target;
				CallSite <>p__6 = UIMapEditor.<>o__220.<>p__23;
				if (UIMapEditor.<>o__220.<>p__22 == null)
				{
					UIMapEditor.<>o__220.<>p__22 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				CS$<>8__locals8.actionType = target6(<>p__6, UIMapEditor.<>o__220.<>p__22.Target(UIMapEditor.<>o__220.<>p__22, obj4, "$type"));
				component4.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals7.actionType).Key;
				component4.ActionClassName = CS$<>8__locals7.actionType;
				this.ExistingActionItems.Add(gameObject5);
				if (UIMapEditor.<>o__220.<>p__24 == null)
				{
					UIMapEditor.<>o__220.<>p__24 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				UIMapEditor.<>o__220.<>p__24.Target(UIMapEditor.<>o__220.<>p__24, this, obj4, this.GetActionProperties(CS$<>8__locals7.actionType), CS$<>8__locals7.actionType, component4.PropertyEditItems, "Exit");
			}
		}
		if (UIMapEditor.<>o__220.<>p__27 == null)
		{
			UIMapEditor.<>o__220.<>p__27 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target7 = UIMapEditor.<>o__220.<>p__27.Target;
		CallSite <>p__7 = UIMapEditor.<>o__220.<>p__27;
		if (UIMapEditor.<>o__220.<>p__26 == null)
		{
			UIMapEditor.<>o__220.<>p__26 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target7(<>p__7, UIMapEditor.<>o__220.<>p__26.Target(UIMapEditor.<>o__220.<>p__26, arg6, null)))
		{
			if (UIMapEditor.<>o__220.<>p__31 == null)
			{
				UIMapEditor.<>o__220.<>p__31 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj5 in UIMapEditor.<>o__220.<>p__31.Target(UIMapEditor.<>o__220.<>p__31, arg6))
			{
				UIMapEditor.<>c__DisplayClass220_4 CS$<>8__locals9 = new UIMapEditor.<>c__DisplayClass220_4();
				num++;
				GameObject gameObject6 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
				gameObject6.SetActive(true);
				UIMapEditorExistingActionItem component5 = gameObject6.GetComponent<UIMapEditorExistingActionItem>();
				component5.index = num;
				UIMapEditor.<>c__DisplayClass220_4 CS$<>8__locals10 = CS$<>8__locals9;
				if (UIMapEditor.<>o__220.<>p__29 == null)
				{
					UIMapEditor.<>o__220.<>p__29 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				Func<CallSite, object, string> target8 = UIMapEditor.<>o__220.<>p__29.Target;
				CallSite <>p__8 = UIMapEditor.<>o__220.<>p__29;
				if (UIMapEditor.<>o__220.<>p__28 == null)
				{
					UIMapEditor.<>o__220.<>p__28 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				CS$<>8__locals10.actionType = target8(<>p__8, UIMapEditor.<>o__220.<>p__28.Target(UIMapEditor.<>o__220.<>p__28, obj5, "$type"));
				component5.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals9.actionType).Key;
				component5.ActionClassName = CS$<>8__locals9.actionType;
				this.ExistingActionItems.Add(gameObject6);
				if (UIMapEditor.<>o__220.<>p__30 == null)
				{
					UIMapEditor.<>o__220.<>p__30 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				UIMapEditor.<>o__220.<>p__30.Target(UIMapEditor.<>o__220.<>p__30, this, obj5, this.GetActionProperties(CS$<>8__locals9.actionType), CS$<>8__locals9.actionType, component5.PropertyEditItems, "Stay");
			}
		}
		if (UIMapEditor.<>o__220.<>p__33 == null)
		{
			UIMapEditor.<>o__220.<>p__33 = CallSite<Func<CallSite, object, bool>>.Create(Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		Func<CallSite, object, bool> target9 = UIMapEditor.<>o__220.<>p__33.Target;
		CallSite <>p__9 = UIMapEditor.<>o__220.<>p__33;
		if (UIMapEditor.<>o__220.<>p__32 == null)
		{
			UIMapEditor.<>o__220.<>p__32 = CallSite<Func<CallSite, object, object, object>>.Create(Binder.BinaryOperation(CSharpBinderFlags.None, ExpressionType.NotEqual, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.Constant, null)
			}));
		}
		if (target9(<>p__9, UIMapEditor.<>o__220.<>p__32.Target(UIMapEditor.<>o__220.<>p__32, arg7, null)))
		{
			if (UIMapEditor.<>o__220.<>p__37 == null)
			{
				UIMapEditor.<>o__220.<>p__37 = CallSite<Func<CallSite, object, IEnumerable>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(IEnumerable), typeof(UIMapEditor)));
			}
			foreach (object obj6 in UIMapEditor.<>o__220.<>p__37.Target(UIMapEditor.<>o__220.<>p__37, arg7))
			{
				UIMapEditor.<>c__DisplayClass220_5 CS$<>8__locals11 = new UIMapEditor.<>c__DisplayClass220_5();
				num++;
				GameObject gameObject7 = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPrefab, this.ExistingActionsTableObject.transform);
				gameObject7.SetActive(true);
				UIMapEditorExistingActionItem component6 = gameObject7.GetComponent<UIMapEditorExistingActionItem>();
				component6.index = num;
				UIMapEditor.<>c__DisplayClass220_5 CS$<>8__locals12 = CS$<>8__locals11;
				if (UIMapEditor.<>o__220.<>p__35 == null)
				{
					UIMapEditor.<>o__220.<>p__35 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(UIMapEditor)));
				}
				Func<CallSite, object, string> target10 = UIMapEditor.<>o__220.<>p__35.Target;
				CallSite <>p__10 = UIMapEditor.<>o__220.<>p__35;
				if (UIMapEditor.<>o__220.<>p__34 == null)
				{
					UIMapEditor.<>o__220.<>p__34 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				CS$<>8__locals12.actionType = target10(<>p__10, UIMapEditor.<>o__220.<>p__34.Target(UIMapEditor.<>o__220.<>p__34, obj6, "$type"));
				component6.LabelTitle.text = this.ActionLabelAndClassnameDictionary.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == CS$<>8__locals11.actionType).Key;
				component6.ActionClassName = CS$<>8__locals11.actionType;
				this.ExistingActionItems.Add(gameObject7);
				if (UIMapEditor.<>o__220.<>p__36 == null)
				{
					UIMapEditor.<>o__220.<>p__36 = CallSite<Action<CallSite, UIMapEditor, object, Dictionary<string, int>, string, List<UINPCEditItem>, string>>.Create(Binder.InvokeMember(CSharpBinderFlags.InvokeSimpleName | CSharpBinderFlags.ResultDiscarded, "BuildInlinePropertyEditItemsForAction", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				UIMapEditor.<>o__220.<>p__36.Target(UIMapEditor.<>o__220.<>p__36, this, obj6, this.GetActionProperties(CS$<>8__locals11.actionType), CS$<>8__locals11.actionType, component6.PropertyEditItems, "Stay");
			}
		}
		this.CurrentActionCountLabel.text = num.ToString(CultureInfo.InvariantCulture) + " ACTION(S)";
		this.ExistingActionsTable.Reposition();
		this.ExistingActionsScrollView.UpdatePosition();
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x00142A0C File Offset: 0x00140C0C
	public void BuildInlinePropertyEditItemsForAction(JObject actionData, Dictionary<string, int> properties, string actionType, List<UINPCEditItem> propertyItemList, string pressureMachineCollisionMode = "Enter")
	{
		foreach (KeyValuePair<string, int> keyValuePair in properties)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ExistingActionPropertyItemPrefab);
			this.ExistingActionItems.Add(gameObject);
			gameObject.transform.SetParent(this.ExistingActionPropertyItemPrefab.transform.parent, false);
			gameObject.SetActive(true);
			UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
			propertyItemList.Add(component);
			List<string> list = new List<string>();
			object obj;
			if (actionData != null)
			{
				string key = keyValuePair.Key;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
				if (num <= 1702660964U)
				{
					if (num <= 628193866U)
					{
						if (num <= 369888997U)
						{
							if (num <= 54843856U)
							{
								if (num != 21137742U)
								{
									if (num != 54843856U)
									{
										goto IL_A74;
									}
									if (!(key == "cellID"))
									{
										goto IL_A74;
									}
								}
								else
								{
									if (!(key == "AutoEquip"))
									{
										goto IL_A74;
									}
									goto IL_833;
								}
							}
							else if (num != 208968104U)
							{
								if (num != 244030540U)
								{
									if (num != 369888997U)
									{
										goto IL_A74;
									}
									if (!(key == "SpawnID"))
									{
										goto IL_A74;
									}
								}
								else
								{
									if (!(key == "pathingActive"))
									{
										goto IL_A74;
									}
									goto IL_833;
								}
							}
							else if (!(key == "QuestID"))
							{
								goto IL_A74;
							}
						}
						else if (num <= 502047894U)
						{
							if (num != 382332869U)
							{
								if (num != 473276865U)
								{
									if (num != 502047894U)
									{
										goto IL_A74;
									}
									if (!(key == "State"))
									{
										goto IL_A74;
									}
								}
								else if (!(key == "teamID"))
								{
									goto IL_A74;
								}
							}
							else if (!(key == "spawnID"))
							{
								goto IL_A74;
							}
						}
						else if (num != 567390980U)
						{
							if (num != 568453490U)
							{
								if (num != 628193866U)
								{
									goto IL_A74;
								}
								if (!(key == "Reaction"))
								{
									goto IL_A74;
								}
								list = Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
								if (actionData[keyValuePair.Key] != null)
								{
									obj = list.IndexOf((string)actionData[keyValuePair.Key]);
									goto IL_C70;
								}
								obj = 0;
								goto IL_C70;
							}
							else if (!(key == "NPCSpawnID"))
							{
								goto IL_A74;
							}
						}
						else
						{
							if (!(key == "IsAOE"))
							{
								goto IL_A74;
							}
							goto IL_833;
						}
					}
					else if (num <= 1011053547U)
					{
						if (num <= 799079693U)
						{
							if (num != 656736995U)
							{
								if (num != 737620728U)
								{
									if (num != 799079693U)
									{
										goto IL_A74;
									}
									if (!(key == "duration"))
									{
										goto IL_A74;
									}
								}
								else if (!(key == "Quantity"))
								{
									goto IL_A74;
								}
							}
							else if (!(key == "QSIndex"))
							{
								goto IL_A74;
							}
						}
						else if (num != 882191164U)
						{
							if (num != 1006361435U)
							{
								if (num != 1011053547U)
								{
									goto IL_A74;
								}
								if (!(key == "SkipCompleteAction"))
								{
									goto IL_A74;
								}
								goto IL_833;
							}
							else if (!(key == "ItemID"))
							{
								goto IL_A74;
							}
						}
						else
						{
							if (!(key == "MaxDelay"))
							{
								goto IL_A74;
							}
							goto IL_7FF;
						}
					}
					else if (num <= 1458105184U)
					{
						if (num != 1110865427U)
						{
							if (num != 1113510858U)
							{
								if (num != 1458105184U)
								{
									goto IL_A74;
								}
								if (!(key == "ID"))
								{
									goto IL_A74;
								}
							}
							else if (!(key == "value"))
							{
								goto IL_A74;
							}
						}
						else
						{
							if (!(key == "MachineID"))
							{
								goto IL_A74;
							}
							if (actionData[keyValuePair.Key] != null)
							{
								obj = (string)actionData[keyValuePair.Key];
								obj = BaseMachine.GetMachineIDByID(int.Parse((string)obj)).ToString();
								goto IL_C70;
							}
							obj = "";
							goto IL_C70;
						}
					}
					else if (num != 1573582050U)
					{
						if (num != 1598238641U)
						{
							if (num != 1702660964U)
							{
								goto IL_A74;
							}
							if (!(key == "MapID"))
							{
								goto IL_A74;
							}
						}
						else
						{
							if (!(key == "ShowConfirmation"))
							{
								goto IL_A74;
							}
							goto IL_833;
						}
					}
					else if (!(key == "QSValue"))
					{
						goto IL_A74;
					}
				}
				else if (num <= 2920208772U)
				{
					if (num <= 2147953918U)
					{
						if (num <= 1848555054U)
						{
							if (num != 1746258028U)
							{
								if (num != 1848555054U)
								{
									goto IL_A74;
								}
								if (!(key == "ApopID"))
								{
									goto IL_A74;
								}
							}
							else if (!(key == "key"))
							{
								goto IL_A74;
							}
						}
						else if (num != 1889551756U)
						{
							if (num != 2007869216U)
							{
								if (num != 2147953918U)
								{
									goto IL_A74;
								}
								if (!(key == "adjustment"))
								{
									goto IL_A74;
								}
							}
							else
							{
								if (!(key == "TargetType"))
								{
									goto IL_A74;
								}
								list = Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
								if (actionData[keyValuePair.Key] != null)
								{
									obj = list.IndexOf((string)actionData[keyValuePair.Key]);
									goto IL_C70;
								}
								obj = 0;
								goto IL_C70;
							}
						}
						else if (!(key == "QOID"))
						{
							goto IL_A74;
						}
					}
					else if (num <= 2610554845U)
					{
						if (num != 2336781287U)
						{
							if (num != 2399851238U)
							{
								if (num != 2610554845U)
								{
									goto IL_A74;
								}
								if (!(key == "level"))
								{
									goto IL_A74;
								}
							}
							else
							{
								if (!(key == "SpellMode"))
								{
									goto IL_A74;
								}
								list = Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
								if (actionData[keyValuePair.Key] != null)
								{
									obj = list.IndexOf((string)actionData[keyValuePair.Key]);
									goto IL_C70;
								}
								obj = 0;
								goto IL_C70;
							}
						}
						else if (!(key == "SpellModeValue"))
						{
							goto IL_A74;
						}
					}
					else if (num != 2613923858U)
					{
						if (num != 2624240904U)
						{
							if (num != 2920208772U)
							{
								goto IL_A74;
							}
							if (!(key == "Message"))
							{
								goto IL_A74;
							}
						}
						else if (!(key == "questID"))
						{
							goto IL_A74;
						}
					}
					else
					{
						if (!(key == "PlayerOnly"))
						{
							goto IL_A74;
						}
						goto IL_833;
					}
				}
				else if (num <= 3488202279U)
				{
					if (num <= 3118478470U)
					{
						if (num != 2990601103U)
						{
							if (num != 3107948620U)
							{
								if (num != 3118478470U)
								{
									goto IL_A74;
								}
								if (!(key == "MinDelay"))
								{
									goto IL_A74;
								}
								goto IL_7FF;
							}
							else if (!(key == "SpellId"))
							{
								goto IL_A74;
							}
						}
						else if (!(key == "CastAsLevelMultiplier"))
						{
							goto IL_A74;
						}
					}
					else if (num != 3458358664U)
					{
						if (num != 3479389253U)
						{
							if (num != 3488202279U)
							{
								goto IL_A74;
							}
							if (!(key == "behavior"))
							{
								goto IL_A74;
							}
							list = Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
							if (actionData[keyValuePair.Key] != null)
							{
								obj = list.IndexOf((string)actionData[keyValuePair.Key]);
								goto IL_C70;
							}
							obj = 0;
							goto IL_C70;
						}
						else if (!(key == "BadgeID"))
						{
							goto IL_A74;
						}
					}
					else
					{
						if (!(key == "CollisionMode"))
						{
							goto IL_A74;
						}
						list = new List<string>
						{
							"Enter",
							"Exit",
							"Stay"
						};
						obj = list.IndexOf(pressureMachineCollisionMode);
						goto IL_C70;
					}
				}
				else if (num <= 3801697718U)
				{
					if (num != 3488371047U)
					{
						if (num != 3511155050U)
						{
							if (num != 3801697718U)
							{
								goto IL_A74;
							}
							if (!(key == "NotificationType"))
							{
								goto IL_A74;
							}
							list = new List<string>
							{
								"Standard",
								"Chat",
								"Both"
							};
							if (actionData[keyValuePair.Key] != null)
							{
								obj = list.IndexOf((string)actionData[keyValuePair.Key]);
								goto IL_C70;
							}
							obj = 0;
							goto IL_C70;
						}
						else
						{
							if (!(key == "Value"))
							{
								goto IL_A74;
							}
							goto IL_833;
						}
					}
					else
					{
						if (!(key == "lockState"))
						{
							goto IL_A74;
						}
						goto IL_833;
					}
				}
				else if (num != 3907642656U)
				{
					if (num != 3957334725U)
					{
						if (num != 4016925040U)
						{
							goto IL_A74;
						}
						if (!(key == "CellID"))
						{
							goto IL_A74;
						}
					}
					else
					{
						if (!(key == "allowRegeneration"))
						{
							goto IL_A74;
						}
						goto IL_833;
					}
				}
				else if (!(key == "warID"))
				{
					goto IL_A74;
				}
				if (actionData[keyValuePair.Key] != null)
				{
					obj = (string)actionData[keyValuePair.Key];
					goto IL_C70;
				}
				obj = "";
				goto IL_C70;
				IL_7FF:
				if (actionData[keyValuePair.Key] != null)
				{
					obj = (string)actionData[keyValuePair.Key];
					goto IL_C70;
				}
				obj = "0";
				goto IL_C70;
				IL_833:
				if (actionData[keyValuePair.Key] != null)
				{
					obj = bool.Parse((string)actionData[keyValuePair.Key]);
					goto IL_C70;
				}
				obj = false;
				goto IL_C70;
				IL_A74:
				if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					obj = "";
				}
				else if (keyValuePair.Value == 1)
				{
					obj = false;
				}
				else
				{
					list = new List<string>
					{
						"None"
					};
					obj = 0;
				}
			}
			else if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
			{
				obj = "";
			}
			else if (keyValuePair.Value == 1)
			{
				obj = false;
			}
			else
			{
				string key = keyValuePair.Key;
				if (!(key == "behavior"))
				{
					if (!(key == "Reaction"))
					{
						if (!(key == "NotificationType"))
						{
							if (!(key == "TargetType"))
							{
								if (!(key == "SpellMode"))
								{
									if (!(key == "CollisionMode"))
									{
										list = new List<string>
										{
											"=",
											">=",
											"<=",
											">",
											"<"
										};
									}
									else
									{
										list = new List<string>
										{
											"Enter",
											"Exit",
											"Stay"
										};
									}
								}
								else
								{
									list = Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
								}
							}
							else
							{
								list = Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
							}
						}
						else
						{
							list = new List<string>
							{
								"Standard",
								"Chat",
								"Both"
							};
						}
					}
					else
					{
						list = Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
					}
				}
				else
				{
					list = Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
				}
				obj = 0;
			}
			IL_C70:
			component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, obj, list);
		}
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x001436DC File Offset: 0x001418DC
	public void BuildPropertyListForAction(JObject jData, Dictionary<string, int> props)
	{
		foreach (KeyValuePair<string, int> keyValuePair in props)
		{
			GameObject gameObject = this.A_S_Pool.Get();
			gameObject.transform.SetParent(this.AddActionPropertyItemPrefab.transform.parent, false);
			gameObject.SetActive(true);
			UINPCEditItem component = gameObject.GetComponent<UINPCEditItem>();
			List<string> list = new List<string>();
			object value;
			if (jData != null)
			{
				string key = keyValuePair.Key;
				uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
				if (num <= 1598238641U)
				{
					if (num <= 628193866U)
					{
						if (num <= 369888997U)
						{
							if (num <= 54843856U)
							{
								if (num != 21137742U)
								{
									if (num != 54843856U)
									{
										goto IL_9E2;
									}
									if (!(key == "cellID"))
									{
										goto IL_9E2;
									}
								}
								else
								{
									if (!(key == "AutoEquip"))
									{
										goto IL_9E2;
									}
									goto IL_783;
								}
							}
							else if (num != 208968104U)
							{
								if (num != 244030540U)
								{
									if (num != 369888997U)
									{
										goto IL_9E2;
									}
									if (!(key == "SpawnID"))
									{
										goto IL_9E2;
									}
								}
								else
								{
									if (!(key == "pathingActive"))
									{
										goto IL_9E2;
									}
									goto IL_783;
								}
							}
							else if (!(key == "QuestID"))
							{
								goto IL_9E2;
							}
						}
						else if (num <= 502047894U)
						{
							if (num != 382332869U)
							{
								if (num != 473276865U)
								{
									if (num != 502047894U)
									{
										goto IL_9E2;
									}
									if (!(key == "State"))
									{
										goto IL_9E2;
									}
								}
								else if (!(key == "teamID"))
								{
									goto IL_9E2;
								}
							}
							else if (!(key == "spawnID"))
							{
								goto IL_9E2;
							}
						}
						else if (num != 567390980U)
						{
							if (num != 568453490U)
							{
								if (num != 628193866U)
								{
									goto IL_9E2;
								}
								if (!(key == "Reaction"))
								{
									goto IL_9E2;
								}
								list = Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
								if (jData[keyValuePair.Key] != null)
								{
									value = list.IndexOf((string)jData[keyValuePair.Key]);
									goto IL_BD8;
								}
								value = 0;
								goto IL_BD8;
							}
							else if (!(key == "NPCSpawnID"))
							{
								goto IL_9E2;
							}
						}
						else
						{
							if (!(key == "IsAOE"))
							{
								goto IL_9E2;
							}
							goto IL_783;
						}
					}
					else if (num <= 1006361435U)
					{
						if (num <= 737620728U)
						{
							if (num != 656736995U)
							{
								if (num != 737620728U)
								{
									goto IL_9E2;
								}
								if (!(key == "Quantity"))
								{
									goto IL_9E2;
								}
							}
							else if (!(key == "QSIndex"))
							{
								goto IL_9E2;
							}
						}
						else if (num != 799079693U)
						{
							if (num != 882191164U)
							{
								if (num != 1006361435U)
								{
									goto IL_9E2;
								}
								if (!(key == "ItemID"))
								{
									goto IL_9E2;
								}
							}
							else
							{
								if (!(key == "MaxDelay"))
								{
									goto IL_9E2;
								}
								goto IL_751;
							}
						}
						else if (!(key == "duration"))
						{
							goto IL_9E2;
						}
					}
					else if (num <= 1113510858U)
					{
						if (num != 1011053547U)
						{
							if (num != 1110865427U)
							{
								if (num != 1113510858U)
								{
									goto IL_9E2;
								}
								if (!(key == "value"))
								{
									goto IL_9E2;
								}
							}
							else if (!(key == "MachineID"))
							{
								goto IL_9E2;
							}
						}
						else
						{
							if (!(key == "SkipCompleteAction"))
							{
								goto IL_9E2;
							}
							goto IL_783;
						}
					}
					else if (num != 1458105184U)
					{
						if (num != 1573582050U)
						{
							if (num != 1598238641U)
							{
								goto IL_9E2;
							}
							if (!(key == "ShowConfirmation"))
							{
								goto IL_9E2;
							}
							goto IL_783;
						}
						else if (!(key == "QSValue"))
						{
							goto IL_9E2;
						}
					}
					else if (!(key == "ID"))
					{
						goto IL_9E2;
					}
				}
				else if (num <= 2624240904U)
				{
					if (num <= 2007869216U)
					{
						if (num <= 1746258028U)
						{
							if (num != 1702660964U)
							{
								if (num != 1746258028U)
								{
									goto IL_9E2;
								}
								if (!(key == "key"))
								{
									goto IL_9E2;
								}
							}
							else if (!(key == "MapID"))
							{
								goto IL_9E2;
							}
						}
						else if (num != 1848555054U)
						{
							if (num != 1889551756U)
							{
								if (num != 2007869216U)
								{
									goto IL_9E2;
								}
								if (!(key == "TargetType"))
								{
									goto IL_9E2;
								}
								list = Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
								if (jData[keyValuePair.Key] != null)
								{
									value = list.IndexOf((string)jData[keyValuePair.Key]);
									goto IL_BD8;
								}
								value = 0;
								goto IL_BD8;
							}
							else if (!(key == "QOID"))
							{
								goto IL_9E2;
							}
						}
						else if (!(key == "ApopID"))
						{
							goto IL_9E2;
						}
					}
					else if (num <= 2399851238U)
					{
						if (num != 2147953918U)
						{
							if (num != 2336781287U)
							{
								if (num != 2399851238U)
								{
									goto IL_9E2;
								}
								if (!(key == "SpellMode"))
								{
									goto IL_9E2;
								}
								list = Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
								if (jData[keyValuePair.Key] != null)
								{
									value = list.IndexOf((string)jData[keyValuePair.Key]);
									goto IL_BD8;
								}
								value = 0;
								goto IL_BD8;
							}
							else if (!(key == "SpellModeValue"))
							{
								goto IL_9E2;
							}
						}
						else if (!(key == "adjustment"))
						{
							goto IL_9E2;
						}
					}
					else if (num != 2610554845U)
					{
						if (num != 2613923858U)
						{
							if (num != 2624240904U)
							{
								goto IL_9E2;
							}
							if (!(key == "questID"))
							{
								goto IL_9E2;
							}
						}
						else
						{
							if (!(key == "PlayerOnly"))
							{
								goto IL_9E2;
							}
							goto IL_783;
						}
					}
					else if (!(key == "level"))
					{
						goto IL_9E2;
					}
				}
				else if (num <= 3458358664U)
				{
					if (num <= 2990601103U)
					{
						if (num != 2920208772U)
						{
							if (num != 2990601103U)
							{
								goto IL_9E2;
							}
							if (!(key == "CastAsLevelMultiplier"))
							{
								goto IL_9E2;
							}
						}
						else if (!(key == "Message"))
						{
							goto IL_9E2;
						}
					}
					else if (num != 3107948620U)
					{
						if (num != 3118478470U)
						{
							if (num != 3458358664U)
							{
								goto IL_9E2;
							}
							if (!(key == "CollisionMode"))
							{
								goto IL_9E2;
							}
							list = new List<string>
							{
								"Enter",
								"Exit",
								"Stay"
							};
							if (jData[keyValuePair.Key] != null)
							{
								value = list.IndexOf((string)jData[keyValuePair.Key]);
								goto IL_BD8;
							}
							value = 0;
							goto IL_BD8;
						}
						else
						{
							if (!(key == "MinDelay"))
							{
								goto IL_9E2;
							}
							goto IL_751;
						}
					}
					else if (!(key == "SpellId"))
					{
						goto IL_9E2;
					}
				}
				else if (num <= 3801697718U)
				{
					if (num != 3488202279U)
					{
						if (num != 3488371047U)
						{
							if (num != 3801697718U)
							{
								goto IL_9E2;
							}
							if (!(key == "NotificationType"))
							{
								goto IL_9E2;
							}
							list = new List<string>
							{
								"Standard",
								"Chat",
								"Both"
							};
							if (jData[keyValuePair.Key] != null)
							{
								value = list.IndexOf((string)jData[keyValuePair.Key]);
								goto IL_BD8;
							}
							value = 0;
							goto IL_BD8;
						}
						else
						{
							if (!(key == "lockState"))
							{
								goto IL_9E2;
							}
							goto IL_783;
						}
					}
					else
					{
						if (!(key == "behavior"))
						{
							goto IL_9E2;
						}
						list = Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
						if (jData[keyValuePair.Key] != null)
						{
							value = list.IndexOf((string)jData[keyValuePair.Key]);
							goto IL_BD8;
						}
						value = 0;
						goto IL_BD8;
					}
				}
				else if (num != 3907642656U)
				{
					if (num != 3957334725U)
					{
						if (num != 4016925040U)
						{
							goto IL_9E2;
						}
						if (!(key == "CellID"))
						{
							goto IL_9E2;
						}
					}
					else
					{
						if (!(key == "allowRegeneration"))
						{
							goto IL_9E2;
						}
						goto IL_783;
					}
				}
				else if (!(key == "warID"))
				{
					goto IL_9E2;
				}
				if (jData[keyValuePair.Key] != null)
				{
					value = (string)jData[keyValuePair.Key];
					goto IL_BD8;
				}
				value = "";
				goto IL_BD8;
				IL_751:
				if (jData[keyValuePair.Key] != null)
				{
					value = (string)jData[keyValuePair.Key];
					goto IL_BD8;
				}
				value = "0";
				goto IL_BD8;
				IL_783:
				if (jData[keyValuePair.Key] != null)
				{
					value = bool.Parse((string)jData[keyValuePair.Key]);
					goto IL_BD8;
				}
				value = false;
				goto IL_BD8;
				IL_9E2:
				if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
				{
					value = "";
				}
				else if (keyValuePair.Value == 1)
				{
					value = false;
				}
				else
				{
					list = new List<string>
					{
						"None"
					};
					value = 0;
				}
			}
			else if (keyValuePair.Value == 0 || keyValuePair.Value == 3)
			{
				value = "0";
			}
			else if (keyValuePair.Value == 1)
			{
				value = false;
			}
			else
			{
				string key = keyValuePair.Key;
				if (!(key == "behavior"))
				{
					if (!(key == "Reaction"))
					{
						if (!(key == "NotificationType"))
						{
							if (!(key == "TargetType"))
							{
								if (!(key == "SpellMode"))
								{
									if (!(key == "CollisionMode"))
									{
										list = new List<string>
										{
											"=",
											">=",
											"<=",
											">",
											"<"
										};
									}
									else
									{
										list = new List<string>
										{
											"Enter",
											"Exit",
											"Stay"
										};
									}
								}
								else
								{
									list = Enum.GetNames(typeof(MachineSpellMode)).ToList<string>();
								}
							}
							else
							{
								list = Enum.GetNames(typeof(CombatSolver.MachineTargetType)).ToList<string>();
							}
						}
						else
						{
							list = new List<string>
							{
								"Standard",
								"Chat",
								"Both"
							};
						}
					}
					else
					{
						list = Enum.GetNames(typeof(Entity.Reaction)).ToList<string>();
					}
				}
				else
				{
					list = Enum.GetNames(typeof(NPCMovementBehavior)).ToList<string>();
				}
				value = 0;
			}
			IL_BD8:
			component.ConfigurePropertyInputUI(keyValuePair.Key, keyValuePair.Value, value, list);
			this.AddActionPropertyEditItemList.Add(component);
		}
		this.AddActionButton.transform.SetAsLastSibling();
		this.A_S_Table.Reposition();
		this.AddActionPropertiesScrollView.ResetPosition();
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x00144344 File Offset: 0x00142544
	private Dictionary<string, int> GetActionProperties(string type)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
		Dictionary<string, int> dictionary;
		if (num <= 1693897584U)
		{
			if (num <= 940743260U)
			{
				if (num <= 357586156U)
				{
					if (num <= 50456113U)
					{
						if (num != 27633957U)
						{
							if (num == 50456113U)
							{
								if (type == "MANotifyCellCore")
								{
									dictionary = new Dictionary<string, int>
									{
										{
											"Message",
											3
										},
										{
											"NotificationType",
											2
										},
										{
											"MinDelay",
											0
										},
										{
											"MaxDelay",
											0
										},
										{
											"PlayerOnly",
											1
										}
									};
									goto IL_D2E;
								}
							}
						}
						else if (type == "MASetAreaFlagCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"key",
									0
								},
								{
									"value",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
					else if (num != 261539006U)
					{
						if (num == 357586156U)
						{
							if (type == "MASetNPCRegenerationCore")
							{
								dictionary = new Dictionary<string, int>
								{
									{
										"NPCSpawnID",
										0
									},
									{
										"allowRegeneration",
										1
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
								goto IL_D2E;
							}
						}
					}
					else if (type == "MASetNPCPathingCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"pathingActive",
								1
							},
							{
								"duration",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
						goto IL_D2E;
					}
				}
				else if (num <= 659803843U)
				{
					if (num != 581831193U)
					{
						if (num == 659803843U)
						{
							if (type == "MACompleteCellCore")
							{
								dictionary = new Dictionary<string, int>
								{
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
								goto IL_D2E;
							}
						}
					}
					else if (type == "MATransferMapCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"MapID",
								0
							},
							{
								"CellID",
								0
							},
							{
								"SpawnID",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
						goto IL_D2E;
					}
				}
				else if (num != 831154355U)
				{
					if (num == 940743260U)
					{
						if (type == "MASetAreaLockCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"lockState",
									1
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "CTAOpenApop")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"ApopID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num <= 1381992001U)
			{
				if (num <= 1304703332U)
				{
					if (num != 1072340017U)
					{
						if (num == 1304703332U)
						{
							if (type == "MASetNPCReactionCore")
							{
								dictionary = new Dictionary<string, int>
								{
									{
										"NPCSpawnID",
										0
									},
									{
										"Reaction",
										2
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
								goto IL_D2E;
							}
						}
					}
					else if (type == "MACastSpellCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"SpellId",
								0
							},
							{
								"SpellMode",
								2
							},
							{
								"SpellModeValue",
								0
							},
							{
								"CastAsLevelMultiplier",
								0
							},
							{
								"IsAOE",
								1
							},
							{
								"TargetType",
								2
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
						goto IL_D2E;
					}
				}
				else if (num != 1325377522U)
				{
					if (num == 1381992001U)
					{
						if (type == "MAEquipItemCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"ItemID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MAGiveItemCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"Quantity",
							0
						},
						{
							"AutoEquip",
							1
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num <= 1407028436U)
			{
				if (num != 1394645255U)
				{
					if (num == 1407028436U)
					{
						if (type == "CTATransferMap")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"MapID",
									0
								},
								{
									"CellID",
									0
								},
								{
									"SpawnID",
									0
								},
								{
									"ShowConfirmation",
									1
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "CTADialogue")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"ID",
							0
						},
						{
							"SkipCompleteAction",
							1
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num != 1576760225U)
			{
				if (num != 1604174671U)
				{
					if (num == 1693897584U)
					{
						if (type == "MANpcNotifyCellCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"NPCSpawnID",
									0
								},
								{
									"cellID",
									0
								},
								{
									"Message",
									3
								},
								{
									"NotificationType",
									2
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MARemoveItemCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"ItemID",
							0
						},
						{
							"Quantity",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (type == "MAAdjustScoreCore")
			{
				dictionary = new Dictionary<string, int>
				{
					{
						"teamID",
						0
					},
					{
						"adjustment",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
				goto IL_D2E;
			}
		}
		else if (num <= 3591593570U)
		{
			if (num <= 2108546190U)
			{
				if (num <= 2055097827U)
				{
					if (num != 2008159644U)
					{
						if (num == 2055097827U)
						{
							if (type == "MATeleportCore")
							{
								dictionary = new Dictionary<string, int>
								{
									{
										"NPCSpawnID",
										0
									},
									{
										"MinDelay",
										0
									},
									{
										"MaxDelay",
										0
									}
								};
								goto IL_D2E;
							}
						}
					}
					else if (type == "MASetMachineStateCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"MachineID",
								0
							},
							{
								"State",
								0
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
						goto IL_D2E;
					}
				}
				else if (num != 2067580689U)
				{
					if (num == 2108546190U)
					{
						if (type == "CTASetBadge")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"BadgeID",
									0
								},
								{
									"Value",
									1
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MATriggerMachineCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"MachineID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num <= 2519048449U)
			{
				if (num != 2182774231U)
				{
					if (num == 2519048449U)
					{
						if (type == "MACloseInstanceCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"MapID",
									0
								},
								{
									"CellID",
									0
								},
								{
									"SpawnID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MAExitInstanceCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num != 2722749809U)
			{
				if (num != 3413597917U)
				{
					if (num == 3591593570U)
					{
						if (type == "MASetNPCStateCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"NPCSpawnID",
									0
								},
								{
									"State",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MASetNPCLevelCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"NPCSpawnID",
							0
						},
						{
							"level",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (type == "MATransferTeamToMapCore")
			{
				dictionary = new Dictionary<string, int>
				{
					{
						"MapID",
						0
					},
					{
						"CellID",
						0
					},
					{
						"SpawnID",
						0
					},
					{
						"teamID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
				goto IL_D2E;
			}
		}
		else if (num <= 3765853321U)
		{
			if (num <= 3646000768U)
			{
				if (num != 3621156571U)
				{
					if (num == 3646000768U)
					{
						if (type == "MASetPlayerSpawnCore")
						{
							dictionary = new Dictionary<string, int>
							{
								{
									"spawnID",
									0
								},
								{
									"MinDelay",
									0
								},
								{
									"MaxDelay",
									0
								}
							};
							goto IL_D2E;
						}
					}
				}
				else if (type == "MATransferCellCore")
				{
					dictionary = new Dictionary<string, int>
					{
						{
							"CellID",
							0
						},
						{
							"SpawnID",
							0
						},
						{
							"MinDelay",
							0
						},
						{
							"MaxDelay",
							0
						}
					};
					goto IL_D2E;
				}
			}
			else if (num != 3698435404U)
			{
				if (num == 3765853321U)
				{
					if (type == "MAQuestStringSetCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"QSIndex",
								0
							},
							{
								"QSValue",
								0
							}
						};
						goto IL_D2E;
					}
				}
			}
			else if (type == "MAAdjustWarMeterCore")
			{
				dictionary = new Dictionary<string, int>
				{
					{
						"warID",
						0
					},
					{
						"adjustment",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
				goto IL_D2E;
			}
		}
		else if (num <= 3833550693U)
		{
			if (num != 3804777480U)
			{
				if (num == 3833550693U)
				{
					if (type == "MAAbandonQuestCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"questID",
								0
							}
						};
						goto IL_D2E;
					}
				}
			}
			else if (type == "MANotifyTeamCellCore")
			{
				dictionary = new Dictionary<string, int>
				{
					{
						"Message",
						0
					},
					{
						"NotificationType",
						2
					},
					{
						"teamID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
				goto IL_D2E;
			}
		}
		else if (num != 3937781081U)
		{
			if (num != 4077589264U)
			{
				if (num == 4174053304U)
				{
					if (type == "MASetNPCMovementBehaviorCore")
					{
						dictionary = new Dictionary<string, int>
						{
							{
								"NPCSpawnID",
								0
							},
							{
								"behavior",
								2
							},
							{
								"MinDelay",
								0
							},
							{
								"MaxDelay",
								0
							}
						};
						goto IL_D2E;
					}
				}
			}
			else if (type == "MASetPlayerTeamID")
			{
				dictionary = new Dictionary<string, int>
				{
					{
						"teamID",
						0
					},
					{
						"MinDelay",
						0
					},
					{
						"MaxDelay",
						0
					}
				};
				goto IL_D2E;
			}
		}
		else if (type == "MAQuestObjectiveCore")
		{
			dictionary = new Dictionary<string, int>
			{
				{
					"QuestID",
					0
				},
				{
					"QOID",
					0
				},
				{
					"MinDelay",
					0
				},
				{
					"MaxDelay",
					0
				}
			};
			goto IL_D2E;
		}
		dictionary = new Dictionary<string, int>();
		IL_D2E:
		if (this.MachineTypeDropDownList.value.Equals("Pressure Machine"))
		{
			dictionary.Add("CollisionMode", 2);
			dictionary.Add("StayPauseDuration", 0);
		}
		return dictionary;
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x001450AF File Offset: 0x001432AF
	public void RefreshActions()
	{
		this.BuildCurrentActionsPage();
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x001450B8 File Offset: 0x001432B8
	public void ShowAddNewActionPage()
	{
		this.CurrentActionsScreenV2.SetActive(false);
		this.AddActionsScreen.SetActive(true);
		this.EmptyAddActionPropertyList();
		List<string> list = new List<string>(this.ActionLabelAndClassnameDictionary.Keys);
		list.Sort();
		this.AddActionDropDownList.items = list;
		this.AddActionDropDownList.value = this.AddActionDropDownList.items[0];
	}

	// Token: 0x06002F7C RID: 12156 RVA: 0x00145124 File Offset: 0x00143324
	private void EmptyAddActionPropertyList()
	{
		foreach (UINPCEditItem uinpceditItem in this.AddActionPropertyEditItemList)
		{
			this.A_S_Pool.Release(uinpceditItem.gameObject);
		}
		this.AddActionPropertyEditItemList.Clear();
	}

	// Token: 0x06002F7D RID: 12157 RVA: 0x0014518C File Offset: 0x0014338C
	public void OnAddActionDropdownListItemSelected()
	{
		if (UIPopupList.current == null)
		{
			return;
		}
		this.EmptyAddActionPropertyList();
		if (!this.ActionLabelAndClassnameDictionary.ContainsKey(UIPopupList.current.value.Trim()))
		{
			Debug.LogError("ERROR: dictionary did not contain key: " + UIPopupList.current.value.Trim());
			return;
		}
		this.BuildPropertyListForAction(null, this.GetActionProperties(this.ActionLabelAndClassnameDictionary[UIPopupList.current.value.Trim()]));
	}

	// Token: 0x06002F7E RID: 12158 RVA: 0x00145210 File Offset: 0x00143410
	public void AddActionEntry()
	{
		if (this.selectedMapEntityItem == null)
		{
			return;
		}
		object obj = JsonConvert.DeserializeObject<object>(this.selectedMapEntityItem.entity.Data);
		string text = this.ActionLabelAndClassnameDictionary[this.AddActionDropDownList.value.Trim()];
		JObject jobject = new JObject(new JProperty("$type", text));
		foreach (UINPCEditItem uinpceditItem in this.AddActionPropertyEditItemList)
		{
			object content;
			switch (uinpceditItem.type)
			{
			case 0:
			case 3:
				content = uinpceditItem.GetTextValue();
				break;
			case 1:
				content = uinpceditItem.GetCheckValue();
				break;
			case 2:
				content = uinpceditItem.GetDropValue();
				break;
			default:
				content = "";
				break;
			}
			int machineID;
			if (uinpceditItem.name.text == "MachineID" && int.TryParse(uinpceditItem.GetTextValue(), out machineID))
			{
				content = BaseMachine.GetIDByMachineID(machineID).ToString();
			}
			jobject.Add(new JProperty(uinpceditItem.name.text, content));
		}
		if (text.Substring(0, 3).Equals("CTA", StringComparison.OrdinalIgnoreCase))
		{
			if (UIMapEditor.<>o__228.<>p__1 == null)
			{
				UIMapEditor.<>o__228.<>p__1 = CallSite<Action<CallSite, object, JObject>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Add", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Action<CallSite, object, JObject> target = UIMapEditor.<>o__228.<>p__1.Target;
			CallSite <>p__ = UIMapEditor.<>o__228.<>p__1;
			if (UIMapEditor.<>o__228.<>p__0 == null)
			{
				UIMapEditor.<>o__228.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target(<>p__, UIMapEditor.<>o__228.<>p__0.Target(UIMapEditor.<>o__228.<>p__0, obj, "ctaActions"), jobject);
		}
		else
		{
			if (UIMapEditor.<>o__228.<>p__3 == null)
			{
				UIMapEditor.<>o__228.<>p__3 = CallSite<Action<CallSite, object, JObject>>.Create(Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Add", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
				}));
			}
			Action<CallSite, object, JObject> target2 = UIMapEditor.<>o__228.<>p__3.Target;
			CallSite <>p__2 = UIMapEditor.<>o__228.<>p__3;
			if (UIMapEditor.<>o__228.<>p__2 == null)
			{
				UIMapEditor.<>o__228.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(UIMapEditor), new CSharpArgumentInfo[]
				{
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
					CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
				}));
			}
			target2(<>p__2, UIMapEditor.<>o__228.<>p__2.Target(UIMapEditor.<>o__228.<>p__2, obj, "actions"), jobject);
		}
		if (UIMapEditor.<>o__228.<>p__5 == null)
		{
			UIMapEditor.<>o__228.<>p__5 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.None, typeof(string), typeof(UIMapEditor)));
		}
		Func<CallSite, object, string> target3 = UIMapEditor.<>o__228.<>p__5.Target;
		CallSite <>p__3 = UIMapEditor.<>o__228.<>p__5;
		if (UIMapEditor.<>o__228.<>p__4 == null)
		{
			UIMapEditor.<>o__228.<>p__4 = CallSite<Func<CallSite, Type, object, object>>.Create(Binder.InvokeMember(CSharpBinderFlags.None, "SerializeObject", null, typeof(UIMapEditor), new CSharpArgumentInfo[]
			{
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.IsStaticType, null),
				CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
			}));
		}
		string data = target3(<>p__3, UIMapEditor.<>o__228.<>p__4.Target(UIMapEditor.<>o__228.<>p__4, typeof(JsonConvert), obj));
		AEC.getInstance().sendRequest(new RequestUpdateMapEntity(MapEntityTypes.Machine, data, this.selectedMapEntityItem.entity.ID, false, null));
		this.ShowActionsPage();
	}

	// Token: 0x06002F7F RID: 12159 RVA: 0x001455A4 File Offset: 0x001437A4
	public override void Close()
	{
		base.Close();
		this.EmptyList();
		Gizmo.Disable(this.gizmoTarget);
		AudioManager.PlaySfx("UI_Bag_Close");
	}

	// Token: 0x06002F80 RID: 12160 RVA: 0x001455C7 File Offset: 0x001437C7
	protected override void Destroy()
	{
		base.Destroy();
		this.EmptyList();
		Gizmo.Disable(this.gizmoTarget);
		UIMapEditor.Instance = null;
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x001455E6 File Offset: 0x001437E6
	protected override void Resume()
	{
		base.Resume();
		this.Refresh();
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x001455F4 File Offset: 0x001437F4
	public void ShowEditMachineAssetList()
	{
		if (this.EditMachineListFromLoad != null && this.EditMachineListFromLoad.Count > 0)
		{
			this.ShowDevStringListView(this.EditMachineListFromLoad.ToArray());
		}
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x00145620 File Offset: 0x00143820
	public void ShowSpawnIDSelectionList()
	{
		this.DevStringListView.gameObject.SetActive(true);
		List<string> list = new List<string>();
		List<ComSpawnMeta> list2 = Game.Instance.AreaData.spawnMetas;
		list2 = (from npc in list2
		orderby npc.SpawnID
		select npc).ToList<ComSpawnMeta>();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2[i].SpawnID.ToString() + " " + list2[i].Spawns[0].NameOverride);
		}
		string[] initialSelection = this.EditMachineSpawnIDsList.value.Split(',', StringSplitOptions.None);
		this.DevStringListView.Init(list.ToArray(), new Action<string>(this.HandleSpawnIDSelection), null, true, initialSelection);
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x001456FC File Offset: 0x001438FC
	public void HandleSpawnIDSelection(string selectedItems)
	{
		this.EditMachineSpawnIDsList.value = selectedItems;
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x0014570A File Offset: 0x0014390A
	public void HandleSpawnIDPress(string pressedItem)
	{
	}

	// Token: 0x06002F86 RID: 12166 RVA: 0x0014570C File Offset: 0x0014390C
	public void ShowSFXList()
	{
		this.DevStringListView.gameObject.SetActive(true);
		this.DevStringListView.Init((from track in AudioManager.gameSFXPlayer.MixerTracks
		select track.Name).ToArray<string>(), new Action<string>(this.HandleSFXSelection), new Action<string>(this.HandleSFXListPress), false, null);
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x00145784 File Offset: 0x00143984
	public void HandleSFXListPress(string pressedItem)
	{
		if (!string.IsNullOrEmpty(pressedItem))
		{
			AudioManager.gameSFXPlayer.Play(pressedItem, Camera.main.transform, SFXType.NotClassified, -1f, -1f, -1f, -1f, 0f);
		}
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x001457C9 File Offset: 0x001439C9
	public void RefreshEditMachineAssetList()
	{
		if (this.DevStringListView.isActiveAndEnabled && this.EditMachineListFromLoad != null && this.EditMachineListFromLoad.Count > 0)
		{
			this.ShowDevStringListView(this.EditMachineListFromLoad.ToArray());
		}
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x001457FF File Offset: 0x001439FF
	public void ShowDevStringListView(string[] list)
	{
		this.DevStringListView.gameObject.SetActive(true);
		this.DevStringListView.Init(list, new Action<string>(this.HandleEditMachineListSelectionFromPanel), null, false, null);
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x0014582D File Offset: 0x00143A2D
	public void HandleEditMachineListSelectionFromPanel(string selectedItem)
	{
		if (this.MEditor.activeSelf)
		{
			this.EditMachineAssetDropDownList.SetToIndex(this.EditMachineAssetDropDownList.items.IndexOf(selectedItem), true);
		}
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x00145859 File Offset: 0x00143A59
	public void HandleSFXSelection(string selectedItem)
	{
		if (this.MEditor.activeSelf)
		{
			this.EditMachineSFX.value = selectedItem;
		}
	}

	// Token: 0x04002D23 RID: 11555
	public static Dictionary<string, string> retainer = new Dictionary<string, string>();

	// Token: 0x04002D24 RID: 11556
	private Dictionary<string, string> ActionLabelAndClassnameDictionary = new Dictionary<string, string>();

	// Token: 0x04002D25 RID: 11557
	private Dictionary<string, string> RequirementLabelAndClassnameDictionary = new Dictionary<string, string>();

	// Token: 0x04002D26 RID: 11558
	public GameObject EntityTemplate;

	// Token: 0x04002D27 RID: 11559
	public UITable EntityTable;

	// Token: 0x04002D28 RID: 11560
	public GameObject entityListPrefab;

	// Token: 0x04002D29 RID: 11561
	private ObjectPool<GameObject> entityPool;

	// Token: 0x04002D2A RID: 11562
	private List<GameObject> entityCategories;

	// Token: 0x04002D2B RID: 11563
	public GameObject ScrollView;

	// Token: 0x04002D2C RID: 11564
	public UIInput SearchInput;

	// Token: 0x04002D2D RID: 11565
	private string searchText;

	// Token: 0x04002D2E RID: 11566
	private List<MapAsset> favoriteMapAssets = new List<MapAsset>();

	// Token: 0x04002D2F RID: 11567
	public GameObject TransferPadAdderWindow;

	// Token: 0x04002D30 RID: 11568
	public GameObject TPEditor;

	// Token: 0x04002D31 RID: 11569
	public GameObject PSEditor;

	// Token: 0x04002D32 RID: 11570
	public GameObject MachineAdderWindow;

	// Token: 0x04002D33 RID: 11571
	public GameObject MEditor;

	// Token: 0x04002D34 RID: 11572
	public GameObject DetailsTabHighlight;

	// Token: 0x04002D35 RID: 11573
	public GameObject RequirementsTabHighlight;

	// Token: 0x04002D36 RID: 11574
	public GameObject ActionsTabHighlight;

	// Token: 0x04002D37 RID: 11575
	public GameObject DetailsScreen;

	// Token: 0x04002D38 RID: 11576
	public UILabel MachineEditorTitle;

	// Token: 0x04002D39 RID: 11577
	public UIPopupList MachineTypeDropDownList;

	// Token: 0x04002D3A RID: 11578
	public UIInput assetSearchInput;

	// Token: 0x04002D3B RID: 11579
	private string assetSearchText;

	// Token: 0x04002D3C RID: 11580
	private List<string> EditMachineListFromLoad = new List<string>();

	// Token: 0x04002D3D RID: 11581
	public UIPopupList EditMachineAssetDropDownList;

	// Token: 0x04002D3E RID: 11582
	public UIPopupList EditMachineFavoriteAssetDropDownList;

	// Token: 0x04002D3F RID: 11583
	public UIPopupList ToggleModeDropDownList;

	// Token: 0x04002D40 RID: 11584
	public UIPopupList CollisionModeDropDownList;

	// Token: 0x04002D41 RID: 11585
	public UINPCEditItem MachineNameInput;

	// Token: 0x04002D42 RID: 11586
	public UINPCEditItem AssetBundleInput;

	// Token: 0x04002D43 RID: 11587
	private string EditMachineChosenAssetName;

	// Token: 0x04002D44 RID: 11588
	public UINPCEditItem RespawnTimeInput;

	// Token: 0x04002D45 RID: 11589
	public UINPCEditItem CombatBlockedInput;

	// Token: 0x04002D46 RID: 11590
	public UINPCEditItem ChangeStateInput;

	// Token: 0x04002D47 RID: 11591
	public UIInput EditMachineScaleX;

	// Token: 0x04002D48 RID: 11592
	public UIInput EditMachineScaleY;

	// Token: 0x04002D49 RID: 11593
	public UIInput EditMachineScaleZ;

	// Token: 0x04002D4A RID: 11594
	public UIInput EditMachinePosX;

	// Token: 0x04002D4B RID: 11595
	public UIInput EditMachinePosY;

	// Token: 0x04002D4C RID: 11596
	public UIInput EditMachinePosZ;

	// Token: 0x04002D4D RID: 11597
	public UIInput EditMachineRotY;

	// Token: 0x04002D4E RID: 11598
	public UIInput EditMachineDistance;

	// Token: 0x04002D4F RID: 11599
	public UIInput EditMachineAnimation;

	// Token: 0x04002D50 RID: 11600
	public UIInput EditMachineSFX;

	// Token: 0x04002D51 RID: 11601
	public UIInput EditMachineCastAnimation;

	// Token: 0x04002D52 RID: 11602
	public UIInput EditMachineCastMessage;

	// Token: 0x04002D53 RID: 11603
	public UIInput EditMachineCastTime;

	// Token: 0x04002D54 RID: 11604
	public UINPCEditItem EditMachineHideCastBarInput;

	// Token: 0x04002D55 RID: 11605
	public UIInput EditMachineDismountX;

	// Token: 0x04002D56 RID: 11606
	public UIInput EditMachineDismountY;

	// Token: 0x04002D57 RID: 11607
	public UIInput EditMachineDismountZ;

	// Token: 0x04002D58 RID: 11608
	public UIInput EditMachineDismountRotation;

	// Token: 0x04002D59 RID: 11609
	public UINPCEditItem EditMachineStateInput;

	// Token: 0x04002D5A RID: 11610
	public UINPCEditItem EditMachineIsClientTriggerable;

	// Token: 0x04002D5B RID: 11611
	public UIInput EditMachineSpawnIDsList;

	// Token: 0x04002D5C RID: 11612
	public GameObject ResourceMachinePropertiesWindow;

	// Token: 0x04002D5D RID: 11613
	public GameObject CurrentRequirementsScreenV2;

	// Token: 0x04002D5E RID: 11614
	public GameObject AddNewRequirementScreen;

	// Token: 0x04002D5F RID: 11615
	public GameObject CurrentActionsScreenV2;

	// Token: 0x04002D60 RID: 11616
	public GameObject AddActionsScreen;

	// Token: 0x04002D61 RID: 11617
	public GameObject ExistingRequirementPrefab;

	// Token: 0x04002D62 RID: 11618
	public GameObject ExistingRequirementPropertyItemPrefab;

	// Token: 0x04002D63 RID: 11619
	public GameObject ExistingRequirementsTableObject;

	// Token: 0x04002D64 RID: 11620
	public UITable ExistingRequirementsTable;

	// Token: 0x04002D65 RID: 11621
	public UIScrollView ExistingRequirementsScrollView;

	// Token: 0x04002D66 RID: 11622
	private List<GameObject> ExistingRequirementItems = new List<GameObject>();

	// Token: 0x04002D67 RID: 11623
	public UILabel CurrentRequirementCountLabel;

	// Token: 0x04002D68 RID: 11624
	public UIScrollView AddNewRequirementPropertyScrollView;

	// Token: 0x04002D69 RID: 11625
	public UIPopupList AddRequirementDropDownList;

	// Token: 0x04002D6A RID: 11626
	public GameObject AddRequirementPropertyItemPrefab;

	// Token: 0x04002D6B RID: 11627
	public UITable AddRequirementTable;

	// Token: 0x04002D6C RID: 11628
	private List<UINPCEditItem> AddRequirementPropertyEditItemList;

	// Token: 0x04002D6D RID: 11629
	private ObjectPool<GameObject> NewRequirementEditItemPool;

	// Token: 0x04002D6E RID: 11630
	public UIButton AddRequirementButton;

	// Token: 0x04002D6F RID: 11631
	public GameObject ExistingActionPrefab;

	// Token: 0x04002D70 RID: 11632
	public GameObject ExistingActionPropertyItemPrefab;

	// Token: 0x04002D71 RID: 11633
	public GameObject ExistingActionsTableObject;

	// Token: 0x04002D72 RID: 11634
	public UITable ExistingActionsTable;

	// Token: 0x04002D73 RID: 11635
	public UIScrollView ExistingActionsScrollView;

	// Token: 0x04002D74 RID: 11636
	private List<GameObject> ExistingActionItems = new List<GameObject>();

	// Token: 0x04002D75 RID: 11637
	public UILabel CurrentActionCountLabel;

	// Token: 0x04002D76 RID: 11638
	public UIScrollView AddActionPropertiesScrollView;

	// Token: 0x04002D77 RID: 11639
	public UIPopupList AddActionDropDownList;

	// Token: 0x04002D78 RID: 11640
	public GameObject AddActionPropertyItemPrefab;

	// Token: 0x04002D79 RID: 11641
	public UITable A_S_Table;

	// Token: 0x04002D7A RID: 11642
	private List<UINPCEditItem> AddActionPropertyEditItemList;

	// Token: 0x04002D7B RID: 11643
	private ObjectPool<GameObject> A_S_Pool;

	// Token: 0x04002D7C RID: 11644
	public UIButton AddActionButton;

	// Token: 0x04002D7D RID: 11645
	public UIToggle TPA_ShowConfirmation;

	// Token: 0x04002D7E RID: 11646
	public UIInput TPA_AssetBundle;

	// Token: 0x04002D7F RID: 11647
	public UIInput TPA_AssetName;

	// Token: 0x04002D80 RID: 11648
	public UIInput TPA_SpawnID;

	// Token: 0x04002D81 RID: 11649
	public UIInput TPA_AreaID;

	// Token: 0x04002D82 RID: 11650
	public UIInput TPA_CellID;

	// Token: 0x04002D83 RID: 11651
	public UIInput TPA_ScaleX;

	// Token: 0x04002D84 RID: 11652
	public UIInput TPA_ScaleY;

	// Token: 0x04002D85 RID: 11653
	public UIInput TPA_ScaleZ;

	// Token: 0x04002D86 RID: 11654
	public UIInput NewMachineNameInput;

	// Token: 0x04002D87 RID: 11655
	public UIInput NewMachineAssetBundleIdInput;

	// Token: 0x04002D88 RID: 11656
	private string NewMachineChosenAssetName;

	// Token: 0x04002D89 RID: 11657
	public UIPopupList NewMachineAssetDropDownList;

	// Token: 0x04002D8A RID: 11658
	public UIPopupList NewMachineFavoriteAssetDropDownList;

	// Token: 0x04002D8B RID: 11659
	public UIInput NewMachineScaleX;

	// Token: 0x04002D8C RID: 11660
	public UIInput NewMachineScaleY;

	// Token: 0x04002D8D RID: 11661
	public UIInput NewMachineScaleZ;

	// Token: 0x04002D8E RID: 11662
	public UIPopupList NewMachineTypeDropDownList;

	// Token: 0x04002D8F RID: 11663
	public UIToggle TPE_ShowConfirmation;

	// Token: 0x04002D90 RID: 11664
	public UIInput TPE_AssetBundle;

	// Token: 0x04002D91 RID: 11665
	public UIInput TPE_AssetName;

	// Token: 0x04002D92 RID: 11666
	public UIInput TPE_SpawnID;

	// Token: 0x04002D93 RID: 11667
	public UIInput TPE_AreaID;

	// Token: 0x04002D94 RID: 11668
	public UIInput TPE_CellID;

	// Token: 0x04002D95 RID: 11669
	public UIInput TPE_ScaleX;

	// Token: 0x04002D96 RID: 11670
	public UIInput TPE_ScaleY;

	// Token: 0x04002D97 RID: 11671
	public UIInput TPE_ScaleZ;

	// Token: 0x04002D98 RID: 11672
	public UIToggle TPE_KillAllMonsters;

	// Token: 0x04002D99 RID: 11673
	public UIPopupList ResourceMachineTradeSkillTypeDropDownList;

	// Token: 0x04002D9A RID: 11674
	public UIPopupList ResourceMachineItemTypeDropDownList;

	// Token: 0x04002D9B RID: 11675
	public UIPopupList ResourceMachineEquipItemSlotDropDownList;

	// Token: 0x04002D9C RID: 11676
	public UIInput ResourceMachinePowerInput;

	// Token: 0x04002D9D RID: 11677
	public UIInput ResourceMachineTradeSkillLevelInput;

	// Token: 0x04002D9E RID: 11678
	public UIInput ResourceMachineNodeIDInput;

	// Token: 0x04002D9F RID: 11679
	public UIToggle ResourceMachineRandomizeYToggle;

	// Token: 0x04002DA0 RID: 11680
	private UIMapEntityItem selectedMapEntityItem;

	// Token: 0x04002DA1 RID: 11681
	private int lastSelectedMapEntityID = -1;

	// Token: 0x04002DA2 RID: 11682
	public static int nextMachineId = 1;

	// Token: 0x04002DA3 RID: 11683
	private Transform gizmoTarget;

	// Token: 0x04002DA4 RID: 11684
	private static AssetLoader<GameObject> assetLoader = new AssetLoader<GameObject>();

	// Token: 0x04002DA5 RID: 11685
	public UIDevStringListView DevStringListView;

	// Token: 0x04002DA6 RID: 11686
	public static Dictionary<int, GameObject> go_dict = new Dictionary<int, GameObject>();

	// Token: 0x04002DA7 RID: 11687
	private string selectedExistingRequirementClassName = "";

	// Token: 0x04002DA8 RID: 11688
	private bool wasResponseUpdate;
}

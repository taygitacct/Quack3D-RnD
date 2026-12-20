using System;
using System.Globalization;

// Token: 0x020005EE RID: 1518
public static class MachineRefField
{
	// Token: 0x06002620 RID: 9760 RVA: 0x000DF900 File Offset: 0x000DDB00
	private static bool HasOrdinal(BaseMachine m)
	{
		return m != null && m.MachineID >= 0;
	}

	// Token: 0x06002621 RID: 9761 RVA: 0x000DF919 File Offset: 0x000DDB19
	private static bool IsMapRef(string s)
	{
		return s.StartsWith("map:", StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x06002622 RID: 9762 RVA: 0x000DF928 File Offset: 0x000DDB28
	public static string ToDisplay(int uniqueId)
	{
		BaseMachine machineByID = BaseMachine.GetMachineByID(uniqueId);
		if (MachineRefField.HasOrdinal(machineByID))
		{
			return machineByID.MachineID.ToString(CultureInfo.InvariantCulture);
		}
		return "map:" + uniqueId.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06002623 RID: 9763 RVA: 0x000DF96C File Offset: 0x000DDB6C
	public static string ToDisplay(string stored)
	{
		int uniqueId;
		string result;
		if (!int.TryParse(stored, NumberStyles.Integer, CultureInfo.InvariantCulture, out uniqueId))
		{
			result = stored;
			if (stored == null)
			{
				return "";
			}
		}
		else
		{
			result = MachineRefField.ToDisplay(uniqueId);
		}
		return result;
	}

	// Token: 0x06002624 RID: 9764 RVA: 0x000DF99C File Offset: 0x000DDB9C
	public static bool TryToUnique(string text, out int uniqueId)
	{
		uniqueId = -1;
		string text2 = (text ?? "").Trim();
		if (text2.Length == 0)
		{
			return false;
		}
		if (MachineRefField.IsMapRef(text2))
		{
			return int.TryParse(text2.Substring("map:".Length).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uniqueId);
		}
		int machineID;
		if (!int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out machineID))
		{
			return false;
		}
		uniqueId = BaseMachine.GetIDByMachineID(machineID);
		return uniqueId != -1;
	}

	// Token: 0x06002625 RID: 9765 RVA: 0x000DFA14 File Offset: 0x000DDC14
	public static string Describe(string text, out bool ok)
	{
		ok = false;
		string text2 = (text ?? "").Trim();
		if (text2.Length == 0)
		{
			return "no machine set";
		}
		int id;
		if (!MachineRefField.TryToUnique(text2, out id))
		{
			if (!MachineRefField.IsMapRef(text2))
			{
				return "no DB machine in this cell has display id " + text2;
			}
			return "'map:' must be followed by the machine's scene id";
		}
		else
		{
			ok = true;
			BaseMachine machineByID = BaseMachine.GetMachineByID(id);
			if (machineByID == null)
			{
				return "id " + id.ToString() + " is not loaded in this cell (saved as-is)";
			}
			if (MachineRefField.HasOrdinal(machineByID))
			{
				return "DB machine '" + machineByID.name + "' #" + machineByID.MachineID.ToString();
			}
			return string.Concat(new string[]
			{
				"map machine '",
				machineByID.name,
				"' (id ",
				id.ToString(),
				")"
			});
		}
	}

	// Token: 0x06002626 RID: 9766 RVA: 0x000DFAF0 File Offset: 0x000DDCF0
	public static void ShowBlocked(string text)
	{
		bool flag;
		string str = MachineRefField.Describe(text, out flag);
		MessageBox.Show("Error", "MachineID does not resolve to a machine: " + str + ".\n\nEnter a DB machine's display id (the number in the Machines list), or 'map:<id>' for a machine baked into the map scene.", "OK", delegate()
		{
		});
	}

	// Token: 0x0400240E RID: 9230
	public const string MapPrefix = "map:";
}

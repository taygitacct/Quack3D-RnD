using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020002F8 RID: 760
public class Entities
{
	// Token: 0x170002CC RID: 716
	// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0008DE18 File Offset: 0x0008C018
	public IEnumerable<Entity> AllEntities
	{
		get
		{
			return this.NpcList.Cast<Entity>().Union(this.PlayerList);
		}
	}

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0008DE30 File Offset: 0x0008C030
	// (set) Token: 0x060016D2 RID: 5842 RVA: 0x0008DE38 File Offset: 0x0008C038
	public Player me { get; private set; }

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x060016D3 RID: 5843 RVA: 0x0008DE44 File Offset: 0x0008C044
	// (remove) Token: 0x060016D4 RID: 5844 RVA: 0x0008DE7C File Offset: 0x0008C07C
	public event Action EntityListUpdated;

	// Token: 0x1400002E RID: 46
	// (add) Token: 0x060016D5 RID: 5845 RVA: 0x0008DEB4 File Offset: 0x0008C0B4
	// (remove) Token: 0x060016D6 RID: 5846 RVA: 0x0008DEEC File Offset: 0x0008C0EC
	public event Action<Player> MeInitialized;

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x060016D7 RID: 5847 RVA: 0x0008DF21 File Offset: 0x0008C121
	public static Entities Instance
	{
		get
		{
			Entities result;
			if ((result = Entities.instance) == null)
			{
				result = (Entities.instance = new Entities());
			}
			return result;
		}
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x0008DF37 File Offset: 0x0008C137
	protected void OnEntityListUpdated()
	{
		Action entityListUpdated = this.EntityListUpdated;
		if (entityListUpdated == null)
		{
			return;
		}
		entityListUpdated();
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x0008DF49 File Offset: 0x0008C149
	public void Clear()
	{
		this.ClearNpcs();
		this.ClearPlayers();
		this.me = null;
		this.OnEntityListUpdated();
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x0008DF64 File Offset: 0x0008C164
	private void ClearNpcs()
	{
		foreach (NPC npc in this.npcMap.Values)
		{
			npc.Dispose();
		}
		this.npcMap.Clear();
		this.NpcList.Clear();
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x0008DFD0 File Offset: 0x0008C1D0
	private void ClearPlayers()
	{
		foreach (Player player in this.playerMap.Values)
		{
			player.Dispose();
		}
		this.playerMap.Clear();
		this.PlayerList.Clear();
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x0008E03C File Offset: 0x0008C23C
	public void ClearEntitiesExceptMe()
	{
		this.ClearNpcs();
		foreach (Player player2 in from player in this.PlayerList
		where player != this.me
		select player)
		{
			player2.Dispose();
		}
		this.playerMap.Clear();
		this.PlayerList.Clear();
		if (this.me != null)
		{
			this.AddPlayer(this.me, false);
		}
		this.OnEntityListUpdated();
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x0008E0D0 File Offset: 0x0008C2D0
	public void FilterByCell(int cellID)
	{
		Dictionary<int, NPC> dictionary = new Dictionary<int, NPC>();
		foreach (KeyValuePair<int, NPC> keyValuePair in this.npcMap)
		{
			NPC value = keyValuePair.Value;
			if (value.cellID != cellID)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Entities.FilterByCell() trying to close ",
					value.name,
					", ",
					value.cellID.ToString(),
					"/",
					cellID.ToString()
				}));
				value.Dispose();
			}
			else
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value);
			}
		}
		this.npcMap = dictionary;
		this.NpcList = this.npcMap.Values.ToList<NPC>();
		Dictionary<int, Player> dictionary2 = new Dictionary<int, Player>();
		foreach (KeyValuePair<int, Player> keyValuePair2 in this.playerMap)
		{
			Player value2 = keyValuePair2.Value;
			if (value2.cellID != cellID)
			{
				Debug.Log(string.Concat(new string[]
				{
					"Entities.FilterByCell() trying to close ",
					value2.name,
					", ",
					value2.cellID.ToString(),
					"/",
					cellID.ToString()
				}));
				value2.Dispose();
			}
			else
			{
				dictionary2.Add(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
		this.playerMap = dictionary2;
		this.PlayerList = this.playerMap.Values.ToList<Player>();
		this.OnEntityListUpdated();
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x0008E2A8 File Offset: 0x0008C4A8
	public void AddNpc(NPC npc)
	{
		if (this.npcMap.ContainsKey(npc.ID))
		{
			this.npcMap[npc.ID] = npc;
			for (int i = 0; i < this.NpcList.Count; i++)
			{
				if (this.NpcList[i].ID == npc.ID)
				{
					this.NpcList[i] = npc;
				}
			}
		}
		else
		{
			this.npcMap.Add(npc.ID, npc);
			this.NpcList.Add(npc);
		}
		this.OnEntityListUpdated();
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x0008E33C File Offset: 0x0008C53C
	public void AddPlayer(Player player, bool isMe = false)
	{
		if (isMe)
		{
			this.me = player;
		}
		if (this.playerMap.ContainsKey(player.ID))
		{
			this.playerMap[player.ID] = player;
			for (int i = 0; i < this.PlayerList.Count; i++)
			{
				if (this.PlayerList[i].ID == player.ID)
				{
					this.PlayerList[i] = player;
				}
			}
			return;
		}
		this.playerMap.Add(player.ID, player);
		this.PlayerList.Add(player);
		this.OnEntityListUpdated();
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x0008E3D9 File Offset: 0x0008C5D9
	public NPC GetNpcById(int id)
	{
		if (this.npcMap.ContainsKey(id))
		{
			return this.npcMap[id];
		}
		return null;
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x0008E3F7 File Offset: 0x0008C5F7
	public List<NPC> GetActiveNPCs()
	{
		return this.NpcList;
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x0008E400 File Offset: 0x0008C600
	public NPC GetNpcBySpawnId(int spawnID)
	{
		return this.NpcList.FirstOrDefault((NPC npc) => npc.SpawnID == spawnID);
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x0008E431 File Offset: 0x0008C631
	public Player GetPlayerById(int id)
	{
		if (this.playerMap.ContainsKey(id))
		{
			return this.playerMap[id];
		}
		return null;
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x0008E450 File Offset: 0x0008C650
	public NPC GetNpcByName(string name)
	{
		return this.NpcList.FirstOrDefault((NPC npc) => npc.name == name);
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x0008E484 File Offset: 0x0008C684
	public Player GetPlayerByName(string name)
	{
		foreach (Player player in this.PlayerList)
		{
			if (player.name.ToUpperInvariant() == name.ToUpperInvariant())
			{
				return player;
			}
		}
		return null;
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x0008E4F0 File Offset: 0x0008C6F0
	public Entity GetEntityByID(int id)
	{
		NPC result;
		if (this.npcMap.TryGetValue(id, out result))
		{
			return result;
		}
		Player result2;
		if (this.playerMap.TryGetValue(id, out result2))
		{
			return result2;
		}
		return null;
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x0008E522 File Offset: 0x0008C722
	public Entity GetEntity(Entity.Type type, int id)
	{
		if (type == Entity.Type.NPC)
		{
			if (this.npcMap.ContainsKey(id))
			{
				return this.npcMap[id];
			}
		}
		else if (this.playerMap.ContainsKey(id))
		{
			return this.playerMap[id];
		}
		return null;
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x0008E560 File Offset: 0x0008C760
	public List<NPC> GetActiveNpcsByNpcId(int id)
	{
		return (from x in this.NpcList
		where x.NPCID == id && x.serverState != Entity.State.Dead
		select x).ToList<NPC>();
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x0008E598 File Offset: 0x0008C798
	public List<NPC> GetActiveNpcsByNpcIds(List<int> ids)
	{
		return (from x in this.NpcList
		where ids.Contains(x.NPCID) && x.serverState != Entity.State.Dead
		select x).ToList<NPC>();
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x0008E5D0 File Offset: 0x0008C7D0
	public List<Entity> GetEntities(List<int> IDs, List<Entity.Type> Types)
	{
		if (IDs == null || Types == null || IDs.Count != Types.Count)
		{
			return null;
		}
		List<Entity> list = new List<Entity>();
		for (int i = 0; i < IDs.Count; i++)
		{
			if (Types[i] == Entity.Type.NPC && this.npcMap.ContainsKey(IDs[i]))
			{
				list.Add(this.npcMap[IDs[i]]);
			}
			else if (Types[i] == Entity.Type.Player && this.playerMap.ContainsKey(IDs[i]))
			{
				list.Add(this.playerMap[IDs[i]]);
			}
		}
		return list;
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x0008E67C File Offset: 0x0008C87C
	public void RemoveNpcById(int id)
	{
		if (this.npcMap.ContainsKey(id))
		{
			this.npcMap[id].Dispose();
			this.NpcList.Remove(this.npcMap[id]);
			this.npcMap.Remove(id);
			this.OnEntityListUpdated();
		}
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x0008E6D4 File Offset: 0x0008C8D4
	public void RemovePlayerById(int id)
	{
		if (this.playerMap.ContainsKey(id))
		{
			SpectateController spectateController = SpectateController.Instance;
			if (spectateController != null)
			{
				spectateController.OnPlayerRemoving(this.playerMap[id]);
			}
			this.playerMap[id].Dispose();
			this.PlayerList.Remove(this.playerMap[id]);
			this.playerMap.Remove(id);
			this.OnEntityListUpdated();
		}
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x0008E748 File Offset: 0x0008C948
	public int GetPlayerCountByCellId(int cellID)
	{
		return this.PlayerList.Count((Player p) => p.cellID == cellID);
	}

	// Token: 0x04001185 RID: 4485
	private Dictionary<int, NPC> npcMap = new Dictionary<int, NPC>();

	// Token: 0x04001186 RID: 4486
	private Dictionary<int, Player> playerMap = new Dictionary<int, Player>();

	// Token: 0x04001187 RID: 4487
	public List<NPC> NpcList = new List<NPC>();

	// Token: 0x04001188 RID: 4488
	public List<Player> PlayerList = new List<Player>();

	// Token: 0x0400118C RID: 4492
	private static Entities instance;
}

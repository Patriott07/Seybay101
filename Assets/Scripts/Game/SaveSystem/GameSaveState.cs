using System;
using System.Collections.Generic;
using UnityEngine;
using Schema.data;

[System.Serializable]
public class SavedInventoryItem
{
    public string id;
    public string displayName;
    public int amount;
    public int effect;
    public int value;
}

[System.Serializable]
public class GameSaveState
{
    public int currentDay;          // Hari aktif (1 - 10)
    public int playerCash;       // Saldo uang saat ini
    public int purchasedTickets;    // Jumlah tiket evakuasi terbeli (0 - 4)
    public bool purhaceTicketForAldo;
    public bool purhaceTicketForNasya;
    public bool purhaceTicketForVirly;
    public bool purhaceTicketForKraisa;
    public int penalty;            // Total penalty money tersimpan
    public int trust;              // Trust remaining saat ini
    public System.Collections.Generic.List<SavedInventoryItem> inventory =
        new System.Collections.Generic.List<SavedInventoryItem>();
}

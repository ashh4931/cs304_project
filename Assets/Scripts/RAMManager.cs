using UnityEngine;
using TMPro;

public class RAMManager : MonoBehaviour
{
    public int[] RAM = new int[32];
    public TMP_Text[] cellTexts; // Assumes 32 TMP_Text components
    public UnityEngine.UI.Image[] cellBackgrounds;

    private Color ramEvenCell = new Color(0.10f, 0.10f, 0.22f, 1f);
    private Color ramOddCell  = new Color(0.12f, 0.12f, 0.26f, 1f);

    public void HighlightCell(int address, Color highlightColor)
    {
        ResetHighlight();
        if (address >= 0 && address < 32 && cellBackgrounds != null && cellBackgrounds[address] != null)
        {
            cellBackgrounds[address].color = highlightColor;
        }
    }

    public void ResetHighlight()
    {
        if (cellBackgrounds == null) return;
        for(int i=0; i<32; i++)
        {
            if (cellBackgrounds[i] != null)
                cellBackgrounds[i].color = i % 2 == 0 ? ramEvenCell : ramOddCell;
        }
    }

    public void SetValue(int address, int value)
    {
        if (address >= 0 && address < 32)
        {
            RAM[address] = value;
            UpdateUI(address);
        }
    }

    public int GetValue(int address)
    {
        if (address >= 0 && address < 32)
            return RAM[address];
        return 0;
    }

    public void UpdateUI(int address)
    {
        if (address >= 0 && address < 32 && cellTexts != null && cellTexts.Length > address)
        {
            // Format: [Address] Value (e.g. [00] 1010)
            cellTexts[address].text = $"<color=#888899>[{address:D2}]</color>  <color=#00FF88>{RAM[address]:D4}</color>";
        }
    }

    public void RefreshAll()
    {
        for (int i = 0; i < 32; i++)
        {
            UpdateUI(i);
        }
    }
}

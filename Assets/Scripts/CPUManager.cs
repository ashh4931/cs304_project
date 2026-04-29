using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class CPUManager : MonoBehaviour
{
    public int PC = 0;
    public int IR = 0;
    public int ACC = 0;

    public TMP_Text pcText;
    public TMP_Text irText;
    public TMP_Text accText;
    public TMP_Text statusText;

    public RAMManager ram;

    // Called when simulation ends. Parameter = result stored address (12).
    public Action<int> OnSimulationComplete;

    private bool isHalted = false;

    private Color fetchColor = new Color(0.0f, 0.8f, 1.0f, 0.7f);
    private Color decodeColor = new Color(1.0f, 0.8f, 0.0f, 0.7f);
    private Color executeColor = new Color(1.0f, 0.3f, 0.3f, 0.7f);

    private void SetStatus(string text, Color color)
    {
        if (statusText) 
        {
            statusText.text = text;
            statusText.color = color;
        }
    }

    public void StartSimulation()
    {
        StopAllCoroutines();
        PC = 0;
        IR = 0;
        ACC = 0;
        isHalted = false;
        if (pcText) pcText.text = $"PC: {PC:D2}";
        if (irText) irText.text = $"IR: {IR:D4}";
        if (accText) accText.text = $"ACC: {ACC:D4}";
        SetStatus("PROCESSING", Color.white);
        StartCoroutine(FetchExecuteCycle());
    }

    public void StopSimulation()
    {
        StopAllCoroutines();
        isHalted = true;
        PC = 0;
        IR = 0;
        ACC = 0;
        SetStatus("IDLE", Color.gray);
        if (ram != null) ram.ResetHighlight();
        UpdateUI();
    }

    IEnumerator FetchExecuteCycle()
    {
        while (!isHalted)
        {
            // 1. Fetch
            SetStatus("FETCHING", fetchColor);
            ram.HighlightCell(PC, fetchColor);
            IR = ram.GetValue(PC);
            UpdateUI();
            yield return new WaitForSeconds(1f);

            // 2. Decode
            int opcode = IR / 1000;
            int address = IR % 1000;
            SetStatus($"DECODING (Op: {opcode}, Addr: {address})", decodeColor);
            ram.ResetHighlight();
            yield return new WaitForSeconds(1f);

            // 3. Execute
            SetStatus("EXECUTING", executeColor);
            if (opcode >= 1 && opcode <= 4) ram.HighlightCell(address, executeColor);
            
            switch (opcode)
            {
                case 1: ACC = ram.GetValue(address); PC++; break;
                case 2: ACC += ram.GetValue(address); PC++; break;
                case 3: ram.SetValue(address, ACC); PC++; break;
                case 4: ACC -= ram.GetValue(address); PC++; break;
                case 0: isHalted = true; break;
                default: isHalted = true; break;
            }
            
            UpdateUI();
            yield return new WaitForSeconds(1f);
        }
        SetStatus("HALTED", Color.gray);
        ram.ResetHighlight();
        // Notify listeners (e.g. CalculatorUI) that we finished. Result is at address 12.
        OnSimulationComplete?.Invoke(12);
        Debug.Log("CPU: Simulation Finished / Halted.");
    }

    private void UpdateUI()
    {
        if (pcText) pcText.text = $"PC: {PC:D2}";
        if (irText) irText.text = $"IR: {IR:D4}";
        if (accText) accText.text = $"ACC: {ACC:D4}";
    }
}

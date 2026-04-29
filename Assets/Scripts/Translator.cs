using UnityEngine;
using TMPro;

public class Translator : MonoBehaviour
{
    public RAMManager ram;
    public CPUManager cpu;

    public void ProcessCalculation(int operand1, int operand2, char op)
    {
        // Reset RAM
        for (int i = 0; i < 32; i++) ram.SetValue(i, 0);

        // Data at address 10 and 11
        ram.SetValue(10, operand1);
        ram.SetValue(11, operand2);

        // Instructions starting at 0
        // 1xxx = LOAD, 2xxx = ADD, 3xxx = STORE, 0000 = HALT
        ram.SetValue(0, 1010); // LOAD 10

        if (op == '+')
        {
            ram.SetValue(1, 2011); // ADD 11
        }
        else if (op == '-')
        {
            ram.SetValue(1, 4011); // SUB 11
        }

        ram.SetValue(2, 3012); // STORE 12
        ram.SetValue(3, 0000); // HALT

        ram.RefreshAll();
        cpu.StartSimulation();
    }
}

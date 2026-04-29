using UnityEngine;
using TMPro;

public class CalculatorUI : MonoBehaviour
{
    public TMP_Text display;
    public Translator translator;

    private string expression = "";   // Full string shown on display e.g. "12+5"
    private string currentInput = ""; // Current number being typed
    private int firstValue = 0;
    private char currentOp = ' ';
    private bool operatorPressed = false;

    private void Start()
    {
        if (translator != null && translator.cpu != null)
            translator.cpu.OnSimulationComplete += ShowResult;
    }

    private void OnDestroy()
    {
        if (translator != null && translator.cpu != null)
            translator.cpu.OnSimulationComplete -= ShowResult;
    }

    private void ShowResult(int resultAddress)
    {
        if (translator != null && translator.ram != null)
        {
            int result = translator.ram.GetValue(resultAddress);
            expression = result.ToString();
            display.text = expression;
        }
    }

    public void OnNumberClick(int number)
    {
        currentInput += number.ToString();
        expression += number.ToString();
        display.text = expression;
    }

    public void OnOperatorClick(string op)
    {
        if (currentInput != "")
        {
            firstValue = int.Parse(currentInput);
            currentOp = op[0];
            currentInput = "";
            operatorPressed = true;
            // Display the operator character — map "−" back to "-" for logic but show nicely
            string displayOp = op == "-" ? "−" : op;
            expression += displayOp;
            display.text = expression;
        }
    }

    public void OnEqualsClick()
    {
        if (operatorPressed && currentInput != "")
        {
            int secondValue = int.Parse(currentInput);
            expression += "=";
            display.text = expression;
            translator.ProcessCalculation(firstValue, secondValue, currentOp);
            currentInput = "";
            operatorPressed = false;
        }
    }

    public void OnClearClick()
    {
        expression = "";
        currentInput = "";
        firstValue = 0;
        currentOp = ' ';
        operatorPressed = false;
        display.text = "0";

        if (translator != null)
        {
            if (translator.cpu != null) translator.cpu.StopSimulation();
            if (translator.ram != null)
            {
                for (int i = 0; i < 32; i++) translator.ram.SetValue(i, 0);
                translator.ram.RefreshAll();
            }
        }
    }
}


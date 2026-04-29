using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class UIBuilder : EditorWindow
{
    [MenuItem("Tools/Build Simulation UI")]
    public static void BuildUI()
    {
        var oldCanvas = GameObject.Find("MainCanvas");
        if (oldCanvas != null) DestroyImmediate(oldCanvas);

        var sm = GameObject.Find("SimulationManager");
        if (sm == null) { Debug.LogError("SimulationManager not found!"); return; }
        var ram    = sm.GetComponent<RAMManager>();
        var cpu    = sm.GetComponent<CPUManager>();
        var trans  = sm.GetComponent<Translator>();
        var calcUI = sm.GetComponent<CalculatorUI>();

        // Colors
        Color bgColor     = new Color(0.05f, 0.05f, 0.10f, 1f);
        Color panelColor  = new Color(0.08f, 0.08f, 0.18f, 1f);
        Color accentCyan  = new Color(0.0f,  0.9f,  0.9f,  1f);
        Color accentGreen = new Color(0.0f,  1.0f,  0.5f,  1f);
        Color accentYellow= new Color(1.0f,  0.85f, 0.0f,  1f);
        Color btnColor    = new Color(0.15f, 0.15f, 0.30f, 1f);
        Color btnSpecial  = new Color(0.35f, 0.10f, 0.55f, 1f);
        Color btnEquals   = new Color(0.10f, 0.50f, 0.20f, 1f);
        Color btnClear    = new Color(0.55f, 0.10f, 0.10f, 1f);
        Color ramEvenCell = new Color(0.10f, 0.10f, 0.22f, 1f);
        Color ramOddCell  = new Color(0.12f, 0.12f, 0.26f, 1f);
        Color cpuBoxColor = new Color(0.05f, 0.10f, 0.22f, 1f);
        Color dimText     = new Color(0.6f,  0.6f,  0.8f,  1f);

        // ====== CANVAS ======
        var canvasGO = new GameObject("MainCanvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = Camera.main;
        canvas.planeDistance = 1f;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGO.AddComponent<GraphicRaycaster>();
        // NOTE: Do NOT modify RectTransform for ScreenSpaceOverlay canvas.
        // Unity manages it automatically.

        // Background
        MakeImage(canvasGO, "Background", bgColor, true);

        // ====== HEADER ======
        var header = MakeImage(canvasGO, "Header", new Color(0.03f, 0.03f, 0.09f, 1f), false);
        var hRT = header.GetComponent<RectTransform>();
        hRT.anchorMin = new Vector2(0, 1); hRT.anchorMax = new Vector2(1, 1);
        hRT.pivot = new Vector2(0.5f, 1f);
        hRT.sizeDelta = new Vector2(0, 56);
        hRT.anchoredPosition = Vector2.zero;
        var hOutline = header.AddComponent<Outline>();
        hOutline.effectColor = accentCyan; hOutline.effectDistance = new Vector2(0, -2);
        var hTxt = MakeTMP(header, "HeaderText", "FETCH  -  EXECUTE  CYCLE  SIMULATOR", accentCyan, 26, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(hTxt.GetComponent<RectTransform>());

        // ====== MAIN LAYOUT ======
        var mainGO = new GameObject("MainLayout");
        mainGO.transform.SetParent(canvasGO.transform, false);
        var mainRT = mainGO.AddComponent<RectTransform>();
        mainRT.anchorMin = Vector2.zero; mainRT.anchorMax = Vector2.one;
        mainRT.sizeDelta = new Vector2(0, -56);
        mainRT.anchoredPosition = new Vector2(0, -28);
        var hlg = mainGO.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 8; hlg.padding = new RectOffset(12, 12, 10, 10);
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;
        hlg.childControlWidth = true; hlg.childControlHeight = true;

        // ====== LEFT PANEL - CALCULATOR ======
        var leftGO = MakeImage(mainGO, "LeftPanel", panelColor, false);
        leftGO.AddComponent<LayoutElement>().flexibleWidth = 1.1f;
        var leftVLG = leftGO.AddComponent<VerticalLayoutGroup>();
        leftVLG.spacing = 8; leftVLG.padding = new RectOffset(14, 14, 12, 12);
        leftVLG.childForceExpandWidth = true; leftVLG.childForceExpandHeight = false;
        leftVLG.childControlWidth = true; leftVLG.childControlHeight = true;

        // Calc Title
        var ctTxt = MakeTMP(leftGO, "CalcTitle", "HESAP MAKİNESİ", accentCyan, 17, TextAlignmentOptions.Center, FontStyles.Bold);
        ctTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 30;

        // Divider
        MakeDivider(leftGO, accentCyan, 2);

        // Display Box
        var dispGO = MakeImage(leftGO, "DisplayBg", new Color(0f, 0f, 0f, 0.85f), false);
        dispGO.AddComponent<LayoutElement>().preferredHeight = 72;
        var dispOutline = dispGO.AddComponent<Outline>();
        dispOutline.effectColor = accentGreen; dispOutline.effectDistance = new Vector2(2, 2);
        var dispTxt = MakeTMP(dispGO, "DisplayBox", "0", accentGreen, 34, TextAlignmentOptions.Right, FontStyles.Bold);
        var drt = dispTxt.GetComponent<RectTransform>();
        Stretch(drt); drt.offsetMin = new Vector2(12, 6); drt.offsetMax = new Vector2(-12, -6);

        // Buttons Grid
        var gridGO = new GameObject("ButtonsGrid");
        gridGO.transform.SetParent(leftGO.transform, false);
        gridGO.AddComponent<RectTransform>();
        gridGO.AddComponent<LayoutElement>().flexibleHeight = 1f;
        var glg = gridGO.AddComponent<GridLayoutGroup>();
        glg.cellSize = new Vector2(74, 68);
        glg.spacing = new Vector2(7, 7);
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;
        glg.childAlignment = TextAnchor.UpperCenter;
        var gcsf = gridGO.AddComponent<ContentSizeFitter>();
        gcsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Button[] numBtns = new Button[10];
        for (int i = 1; i <= 9; i++)
            numBtns[i] = MakeBtn(gridGO, "Button_" + i, i.ToString(), btnColor, Color.white, 22);
        numBtns[0] = MakeBtn(gridGO, "Button_0", "0", btnColor, Color.white, 22);
        var bPlus  = MakeBtn(gridGO, "Button_Plus",   "+", btnSpecial, Color.white, 26);
        var bMinus = MakeBtn(gridGO, "Button_Minus",  "−", btnSpecial, Color.white, 26);
        var bEq    = MakeBtn(gridGO, "Button_Equals", "=", btnEquals,  Color.white, 26);
        var bClr   = MakeBtn(gridGO, "Button_Clear",  "C", btnClear,   Color.white, 22);

        // Wire listeners
        for (int i = 0; i <= 9; i++)
        {
            int cap = i;
            UnityEditor.Events.UnityEventTools.AddIntPersistentListener(numBtns[i].onClick, calcUI.OnNumberClick, cap);
        }
        UnityEditor.Events.UnityEventTools.AddStringPersistentListener(bPlus.onClick,  calcUI.OnOperatorClick, "+");
        UnityEditor.Events.UnityEventTools.AddStringPersistentListener(bMinus.onClick, calcUI.OnOperatorClick, "-");
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(bEq.onClick,  calcUI.OnEqualsClick);
        UnityEditor.Events.UnityEventTools.AddVoidPersistentListener(bClr.onClick, calcUI.OnClearClick);
        calcUI.display = dispTxt;
        calcUI.translator = trans;

        // ====== RIGHT PANEL - CPU + RAM ======
        var rightGO = MakeImage(mainGO, "RightPanel", panelColor, false);
        rightGO.AddComponent<LayoutElement>().flexibleWidth = 2f;
        var rightVLG = rightGO.AddComponent<VerticalLayoutGroup>();
        rightVLG.spacing = 8; rightVLG.padding = new RectOffset(14, 14, 12, 12);
        rightVLG.childForceExpandWidth = true; rightVLG.childForceExpandHeight = false;
        rightVLG.childControlWidth = true; rightVLG.childControlHeight = true;

        // CPU Status
        var cpuStatus = MakeTMP(rightGO, "CPUStatus", "IDLE", Color.gray, 14, TextAlignmentOptions.Center, FontStyles.Bold);
        cpuStatus.gameObject.AddComponent<LayoutElement>().preferredHeight = 22;

        // ====== CPU CHIP - Green square with stacked register bars ======
        Color chipGreen = new Color(0.15f, 0.65f, 0.25f, 1f);
        Color barBg = new Color(0.95f, 0.95f, 0.90f, 1f);
        Color barBorder = new Color(0.05f, 0.05f, 0.05f, 1f);
        Color labelColor = new Color(0.0f, 0.0f, 0.0f, 1f);

        // Centering wrapper so chip stays square
        var cpuWrapper = new GameObject("CPUWrapper");
        cpuWrapper.transform.SetParent(rightGO.transform, false);
        cpuWrapper.AddComponent<RectTransform>();
        var wrapLE = cpuWrapper.AddComponent<LayoutElement>();
        wrapLE.preferredHeight = 220;
        var wrapHLG = cpuWrapper.AddComponent<HorizontalLayoutGroup>();
        wrapHLG.childAlignment = TextAnchor.MiddleCenter;
        wrapHLG.childForceExpandWidth = false; wrapHLG.childForceExpandHeight = false;
        wrapHLG.childControlWidth = false; wrapHLG.childControlHeight = false;

        // The green chip itself (fixed square)
        var cpuChip = MakeImage(cpuWrapper, "CPUChip", chipGreen, false);
        var chipRT = cpuChip.GetComponent<RectTransform>();
        chipRT.sizeDelta = new Vector2(220, 200);
        var chipOutline = cpuChip.AddComponent<Outline>();
        chipOutline.effectColor = new Color(0.05f, 0.4f, 0.12f, 1f); chipOutline.effectDistance = new Vector2(3, 3);

        var chipVLG = cpuChip.AddComponent<VerticalLayoutGroup>();
        chipVLG.padding = new RectOffset(16, 16, 20, 20);
        chipVLG.spacing = 12;
        chipVLG.childForceExpandWidth = true; chipVLG.childForceExpandHeight = false;
        chipVLG.childControlWidth = true; chipVLG.childControlHeight = true;

        // PC register bar
        var pcBar = MakeRegBar(cpuChip, "PC_Box", "PC", "00", barBg, barBorder, labelColor);
        // IR register bar
        var irBar = MakeRegBar(cpuChip, "IR_Box", "IR", "0000", barBg, barBorder, labelColor);
        // ACC register bar
        var accBar = MakeRegBar(cpuChip, "ACC_Box", "ACC", "0000", barBg, barBorder, labelColor);

        cpu.pcText  = pcBar.transform.Find("Bar/Value").GetComponent<TMP_Text>();
        cpu.irText  = irBar.transform.Find("Bar/Value").GetComponent<TMP_Text>();
        cpu.accText = accBar.transform.Find("Bar/Value").GetComponent<TMP_Text>();
        cpu.statusText = cpuStatus;
        cpu.ram = ram;

        // Spacer between CPU and RAM
        MakeDivider(rightGO, accentCyan, 1);

        // RAM Title
        var ramT = MakeTMP(rightGO, "RAMTitle", "RAM — 32 Hücre", accentCyan, 17, TextAlignmentOptions.Center, FontStyles.Bold);
        ramT.gameObject.AddComponent<LayoutElement>().preferredHeight = 28;

        // RAM Scroll
        var scrollGO = new GameObject("RAM_Scroll");
        scrollGO.transform.SetParent(rightGO.transform, false);
        scrollGO.AddComponent<RectTransform>();
        scrollGO.AddComponent<LayoutElement>().flexibleHeight = 1f;
        var scrollImg = scrollGO.AddComponent<Image>();
        scrollImg.color = new Color(0f, 0f, 0f, 0.25f);
        var scrollRect = scrollGO.AddComponent<ScrollRect>();

        var vpGO = new GameObject("Viewport");
        vpGO.transform.SetParent(scrollGO.transform, false);
        var vpRT = vpGO.AddComponent<RectTransform>();
        Stretch(vpRT);
        vpGO.AddComponent<Image>().color = Color.white; // Mask needs non-transparent image
        var mask = vpGO.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        var contentGO = new GameObject("Content");
        contentGO.transform.SetParent(vpGO.transform, false);
        var contentRT = contentGO.AddComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1); contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot = new Vector2(0.5f, 1f); contentRT.sizeDelta = Vector2.zero;
        var cVLG = contentGO.AddComponent<VerticalLayoutGroup>();
        cVLG.spacing = 2; cVLG.padding = new RectOffset(5, 5, 4, 4);
        cVLG.childForceExpandWidth = true; cVLG.childForceExpandHeight = false;
        cVLG.childControlWidth = true; cVLG.childControlHeight = true;
        contentGO.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.content = contentRT; scrollRect.viewport = vpRT;
        scrollRect.horizontal = false; scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;

        // Scrollbar
        var sbGO = new GameObject("Scrollbar");
        sbGO.transform.SetParent(scrollGO.transform, false);
        var sbRT = sbGO.AddComponent<RectTransform>();
        sbRT.anchorMin = new Vector2(1,0); sbRT.anchorMax = new Vector2(1,1);
        sbRT.pivot = new Vector2(1,0.5f); sbRT.sizeDelta = new Vector2(10,0);
        sbGO.AddComponent<Image>().color = new Color(0.15f,0.15f,0.15f,1f);
        var sb = sbGO.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        var handleGO = new GameObject("Handle");
        handleGO.transform.SetParent(sbGO.transform, false);
        var handleRT = handleGO.AddComponent<RectTransform>();
        handleRT.sizeDelta = Vector2.zero;
        var handleImg = handleGO.AddComponent<Image>();
        handleImg.color = accentCyan;
        sb.handleRect = handleRT; sb.targetGraphic = handleImg;
        scrollRect.verticalScrollbar = sb;
        scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        scrollRect.verticalScrollbarSpacing = -3;

        // RAM Cells
        TMP_Text[] cellTexts = new TMP_Text[32];
        Image[] cellBGs = new Image[32];
        for (int i = 0; i < 32; i++)
        {
            var cellColor = i % 2 == 0 ? ramEvenCell : ramOddCell;
            var cell = MakeImage(contentGO, "RAM_Cell_" + i.ToString("D2"), cellColor, false);
            cell.AddComponent<LayoutElement>().preferredHeight = 26;
            cellBGs[i] = cell.GetComponent<Image>();
            
            var cellHLG = cell.AddComponent<HorizontalLayoutGroup>();
            cellHLG.padding = new RectOffset(8, 8, 2, 2);
            cellHLG.childAlignment = TextAnchor.MiddleLeft;
            cellHLG.childForceExpandHeight = true;

            var cellTxt = MakeTMP(cell, "CellText", $"[{i:D2}] 0000", accentGreen, 13, TextAlignmentOptions.Left, FontStyles.Normal);
            cellTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            // Color the address part dimmer using rich text
            cellTxt.text = $"<color=#888899>[{i:D2}]</color>  <color=#00FF88>0000</color>";
            cellTxt.richText = true;
            cellTexts[i] = cellTxt;
        }

        ram.cellTexts = cellTexts;
        ram.cellBackgrounds = cellBGs;
        trans.ram = ram;
        trans.cpu = cpu;

        // Force layout rebuild so scroll rect content has correct height
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(contentRT);
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(scrollGO.GetComponent<RectTransform>());

        EditorUtility.SetDirty(sm);
        EditorUtility.SetDirty(canvasGO);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        Debug.Log("[UIBuilder] Simulation UI built and saved successfully!");
    }

    // === Helper Methods ===

    static GameObject MakeImage(GameObject parent, string name, Color color, bool stretch)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        if (stretch) Stretch(rt);
        go.AddComponent<Image>().color = color;
        return go;
    }

    static TMP_Text MakeTMP(GameObject parent, string name, string text, Color color, float fontSize,
        TextAlignmentOptions align, FontStyles style)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<RectTransform>();
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.color = color; tmp.fontSize = fontSize;
        tmp.alignment = align; tmp.fontStyle = style;
        tmp.richText = true;
        return tmp;
    }

    static Button MakeBtn(GameObject parent, string name, string label, Color bg, Color textCol, float fontSize)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<RectTransform>();
        var img = go.AddComponent<Image>();
        img.color = bg;
        var btn = go.AddComponent<Button>();
        Color highlightedC = bg * 1.5f; highlightedC.a = 1f;
        Color pressedC = bg * 0.6f; pressedC.a = 1f;
        var cb = btn.colors;
        cb.normalColor = bg;
        cb.highlightedColor = highlightedC;
        cb.pressedColor = pressedC;
        cb.selectedColor = bg;
        btn.colors = cb; btn.targetGraphic = img;
        var ol = go.AddComponent<Outline>();
        ol.effectColor = new Color(0.5f, 0.5f, 0.7f, 0.8f);
        ol.effectDistance = new Vector2(1.5f, 1.5f);
        var lbl = MakeTMP(go, "Label", label, textCol, fontSize, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(lbl.GetComponent<RectTransform>());
        return btn;
    }

    static GameObject MakeRegBox(GameObject parent, string name, string label, string value, Color accent, Color bg)
    {
        var go = MakeImage(parent, name, bg, false);
        var ol = go.AddComponent<Outline>();
        ol.effectColor = accent; ol.effectDistance = new Vector2(2, 2);
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(8, 8, 8, 8); vlg.spacing = 4;
        var lbl = MakeTMP(go, "Label", label, new Color(0.6f,0.6f,0.85f,1f), 13, TextAlignmentOptions.Center, FontStyles.Normal);
        lbl.gameObject.AddComponent<LayoutElement>().preferredHeight = 20;
        var val = MakeTMP(go, "Value", value, accent, 24, TextAlignmentOptions.Center, FontStyles.Bold);
        val.gameObject.AddComponent<LayoutElement>().preferredHeight = 35;
        return go;
    }

    static GameObject MakeCompactReg(GameObject parent, string name, string label, string value, Color accent, Color bg)
    {
        var go = MakeImage(parent, name, bg, false);
        var ol = go.AddComponent<Outline>();
        ol.effectColor = accent; ol.effectDistance = new Vector2(1, 1);
        var hlg = go.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childForceExpandWidth = true; hlg.childForceExpandHeight = true;
        hlg.padding = new RectOffset(6, 6, 4, 4); hlg.spacing = 4;
        var lbl = MakeTMP(go, "Label", label, new Color(0.6f, 0.6f, 0.85f, 1f), 11, TextAlignmentOptions.Left, FontStyles.Bold);
        lbl.gameObject.AddComponent<LayoutElement>().preferredWidth = 28;
        var val = MakeTMP(go, "Value", value, accent, 14, TextAlignmentOptions.Right, FontStyles.Bold);
        val.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        return go;
    }

    // Register bar: [Label] [======= Value =======]
    // Looks like a horizontal bar inside the green chip
    static GameObject MakeRegBar(GameObject parent, string name, string label, string value, Color barBg, Color border, Color labelColor)
    {
        var row = new GameObject(name);
        row.transform.SetParent(parent.transform, false);
        row.AddComponent<RectTransform>();
        row.AddComponent<LayoutElement>().preferredHeight = 36;
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 6;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;
        hlg.childControlWidth = true; hlg.childControlHeight = true;

        // Label (outside the bar, on the left)
        var lbl = MakeTMP(row, "Label", label, Color.white, 14, TextAlignmentOptions.Left, FontStyles.Bold);
        lbl.gameObject.AddComponent<LayoutElement>().preferredWidth = 36;

        // The bar itself
        var bar = MakeImage(row, "Bar", barBg, false);
        bar.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var barOutline = bar.AddComponent<Outline>();
        barOutline.effectColor = border; barOutline.effectDistance = new Vector2(2, 2);

        // Value text inside bar
        var val = MakeTMP(bar, "Value", value, labelColor, 14, TextAlignmentOptions.Center, FontStyles.Bold);
        Stretch(val.GetComponent<RectTransform>());

        return row;
    }

    static void MakeDivider(GameObject parent, Color color, float height)
    {
        var div = MakeImage(parent, "Divider", new Color(color.r, color.g, color.b, 0.3f), false);
        div.AddComponent<LayoutElement>().preferredHeight = height;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
    }
}

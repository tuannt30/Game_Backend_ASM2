using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// ponytail: dựng toàn bộ UGUI bằng code, khỏi prefab + kéo thả Editor
public class GameUI : MonoBehaviour
{
    Font font;
    GameObject authPanel, gamePanel;
    InputField usernameInput, passwordInput, createNameInput;
    Text authStatus, gameStatus, meText;
    Transform classRow, charList;
    int selectedClassId;

    readonly List<GameObject> charRows = new List<GameObject>();

    void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Build();
        ShowAuth();
    }

    // ---------- build ----------
    void Build()
    {
        if (Camera.main == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.13f, 0.17f);
            camGo.transform.position = new Vector3(0, 0, -10);
        }

        // ponytail: project bật Input System package -> dùng InputSystemUIInputModule, StandaloneInputModule sẽ throw
        if (FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        // ponytail: Match 0.5 = co giãn đều cả 2 chiều, không lẹm mép ở Free Aspect lẫn 16:9
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        authPanel = Panel(canvasGo.transform, "AuthPanel", new Color(0.10f, 0.11f, 0.15f, 1f));
        Stretch(authPanel.GetComponent<RectTransform>());

        usernameInput = MakeInput(authPanel.transform, "Username", "Tên đăng nhập", new Vector2(0, 180));
        passwordInput = MakeInput(authPanel.transform, "Password", "Mật khẩu", new Vector2(0, 90));
        passwordInput.contentType = InputField.ContentType.Password;
        passwordInput.ForceLabelUpdate();

        Btn(authPanel.transform, "Đăng nhập", new Vector2(-135, -30), () => DoLogin(usernameInput.text, passwordInput.text), 240, 66);
        Btn(authPanel.transform, "Đăng ký", new Vector2(135, -30), () => DoRegister(usernameInput.text, passwordInput.text), 240, 66);
        authStatus = Label(authPanel.transform, "", new Vector2(0, -150), 27, TextAnchor.MiddleCenter);

        var title = Label(authPanel.transform, "Chronicles of Valoria", new Vector2(0, 380), 54, TextAnchor.MiddleCenter);
        title.verticalOverflow = VerticalWrapMode.Overflow;
        title.rectTransform.sizeDelta = new Vector2(1200, 80);
        Label(authPanel.transform, "GAME NHẬP VAI RPG TRỰC TUYẾN", new Vector2(0, 322), 22, TextAnchor.MiddleCenter);
        var desc = Label(authPanel.transform,
            "Bước chân vào lục địa huyền bí, rèn giũa sức mạnh tối thượng và viết nên câu chuyện huyền thoại của riêng bạn.",
            new Vector2(0, 280), 19, TextAnchor.MiddleCenter);
        desc.horizontalOverflow = HorizontalWrapMode.Wrap;
        desc.verticalOverflow = VerticalWrapMode.Overflow;
        desc.rectTransform.sizeDelta = new Vector2(1100, 60);

        gamePanel = Panel(canvasGo.transform, "GamePanel", new Color(0.12f, 0.13f, 0.17f, 1f));
        Stretch(gamePanel.GetComponent<RectTransform>());
        gamePanel.SetActive(false);

        // ponytail: tiêu đề thương hiệu ở header GamePanel, meText xuống dưới để không đè nút Refresh/Đăng xuất
        var brand = Label(gamePanel.transform, "Chronicles of Valoria", Vector2.zero, 30, TextAnchor.MiddleLeft);
        TopLeft(brand.rectTransform, new Vector2(36, -22), new Vector2(700, 42));

        meText = Label(gamePanel.transform, "Chưa đăng nhập", Vector2.zero, 24, TextAnchor.MiddleLeft);
        TopLeft(meText.rectTransform, new Vector2(36, -64), new Vector2(1300, 40));

        var refreshBtn = Btn(gamePanel.transform, "Refresh", Vector2.zero, LoadGameData, 210, 60);
        TopRight(refreshBtn.GetComponent<RectTransform>(), new Vector2(-264, -24), new Vector2(210, 60));
        var logoutBtn = Btn(gamePanel.transform, "Đăng xuất", Vector2.zero, Logout, 210, 60);
        TopRight(logoutBtn.GetComponent<RectTransform>(), new Vector2(-36, -24), new Vector2(210, 60));

        var classLabel = Label(gamePanel.transform, "Chọn lớp:", Vector2.zero, 30, TextAnchor.MiddleLeft);
        TopLeft(classLabel.rectTransform, new Vector2(36, -126), new Vector2(600, 42));

        classRow = Panel(gamePanel.transform, "ClassRow", new Color(0, 0, 0, 0)).transform;
        TopLeft((RectTransform)classRow, new Vector2(36, -180), new Vector2(1320, 66));
        var chlg = classRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        chlg.spacing = 12;
        chlg.childAlignment = TextAnchor.MiddleLeft;
        chlg.childForceExpandWidth = false;
        chlg.childForceExpandHeight = false;
        chlg.childControlWidth = false;
        chlg.childControlHeight = false;

        var charLabel = Label(gamePanel.transform, "Nhân vật:", Vector2.zero, 30, TextAnchor.MiddleLeft);
        TopLeft(charLabel.rectTransform, new Vector2(36, -270), new Vector2(600, 42));

        var listBg = Panel(gamePanel.transform, "CharList", new Color(0, 0, 0, 0.25f));
        TopLeft((RectTransform)listBg.transform, new Vector2(36, -324), new Vector2(1848, 480));
        var vlg = listBg.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 9;
        vlg.padding = new RectOffset(15, 15, 15, 15);
        vlg.childForceExpandHeight = false;
        vlg.childControlHeight = false;
        vlg.childControlWidth = true;
        charList = listBg.transform;

        createNameInput = MakeInput(gamePanel.transform, "NewCharName", "Tên nhân vật mới", Vector2.zero, 480);
        TopLeft(createNameInput.GetComponent<RectTransform>(), new Vector2(36, -840), new Vector2(480, 66));
        var createBtn = Btn(gamePanel.transform, "Tạo nhân vật", Vector2.zero, CreateCharacter, 300, 66);
        TopLeft(createBtn.GetComponent<RectTransform>(), new Vector2(540, -840), new Vector2(300, 66));

        gameStatus = Label(gamePanel.transform, "", Vector2.zero, 27, TextAnchor.MiddleLeft);
        TopLeft(gameStatus.rectTransform, new Vector2(36, -930), new Vector2(1800, 48));
    }

    // ---------- ui primitives ----------
    GameObject Panel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    static void TopLeft(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void TopRight(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    Text Label(Transform parent, string text, Vector2 pos, int size, TextAnchor anchor)
    {
        var go = new GameObject("Label", typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.fontSize = size;
        t.color = Color.white;
        t.alignment = anchor;
        t.text = text;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        var rt = t.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(1200, 48);
        return t;
    }

    Button Btn(Transform parent, string text, Vector2 pos, Action onClick, float w = 240, float h = 66)
    {
        var go = new GameObject("Btn_" + text, typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.22f, 0.45f, 0.85f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(w, h);
        var label = Label(go.transform, text, Vector2.zero, 27, TextAnchor.MiddleCenter);
        label.rectTransform.sizeDelta = new Vector2(w, h);
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 14;
        label.resizeTextMaxSize = 27;
        var btn = go.GetComponent<Button>();
        btn.onClick.AddListener(() => onClick());
        return btn;
    }

    InputField MakeInput(Transform parent, string name, string placeholder, Vector2 pos, float w = 570)
    {
        var go = new GameObject(name, typeof(Image), typeof(InputField));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = new Color(0.20f, 0.21f, 0.26f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(w, 66);

        var textGo = new GameObject("Text", typeof(Text));
        textGo.transform.SetParent(go.transform, false);
        var t = textGo.GetComponent<Text>();
        t.font = font;
        t.fontSize = 27;
        t.color = Color.white;
        t.supportRichText = false;
        t.alignment = TextAnchor.MiddleLeft;
        var trt = t.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(15, 0);
        trt.offsetMax = new Vector2(-15, 0);

        var phGo = new GameObject("Placeholder", typeof(Text));
        phGo.transform.SetParent(go.transform, false);
        var ph = phGo.GetComponent<Text>();
        ph.font = font;
        ph.fontSize = 27;
        ph.color = new Color(1, 1, 1, 0.35f);
        ph.text = placeholder;
        ph.alignment = TextAnchor.MiddleLeft;
        var prt = ph.rectTransform;
        prt.anchorMin = Vector2.zero;
        prt.anchorMax = Vector2.one;
        prt.offsetMin = new Vector2(15, 0);
        prt.offsetMax = new Vector2(-15, 0);

        var input = go.GetComponent<InputField>();
        input.textComponent = t;
        input.placeholder = ph;
        return input;
    }

    void ShowAuth()
    {
        authPanel.SetActive(true);
        gamePanel.SetActive(false);
        authStatus.text = "";
    }

    // ---------- api actions ----------
    void DoLogin(string user, string pass)
    {
        authStatus.text = "Đang đăng nhập...";
        var json = UnityEngine.JsonUtility.ToJson(new LoginRequest { username = user, password = pass });
        ApiClient.Instance.Post("/api/auth/login", json, r =>
        {
            if (!r.ok) { authStatus.text = Fail(r); return; }
            var res = UnityEngine.JsonUtility.FromJson<LoginResponse>(r.body);
            ApiClient.Instance.token = res.token;
            authPanel.SetActive(false);
            gamePanel.SetActive(true);
            LoadGameData();
        });
    }

    void DoRegister(string user, string pass)
    {
        authStatus.text = "Đang đăng ký...";
        var json = UnityEngine.JsonUtility.ToJson(new RegisterRequest { username = user, password = pass });
        ApiClient.Instance.Post("/api/auth/register", json, r =>
        {
            authStatus.text = r.ok
                ? $"Đăng ký thành công ({r.status}). Hãy đăng nhập."
                : Fail(r);
        });
    }

    void Logout()
    {
        ApiClient.Instance.token = null;
        ClearRows();
        ShowAuth();
    }

    void LoadGameData()
    {
        gameStatus.text = "Đang tải...";
        ApiClient.Instance.Get("/api/accounts/me", r =>
        {
            if (r.ok)
            {
                var a = UnityEngine.JsonUtility.FromJson<AccountDto>(r.body);
                meText.text = $"ID {a.id} · {a.username} · {a.role} · {a.accountCode} · balance {a.balance}";
            }
            else meText.text = Fail(r);
        });
        LoadClasses();
        LoadCharacters();
    }

    void LoadClasses()
    {
        ApiClient.Instance.Get("/api/classes", r =>
        {
            ClearChildren(classRow);
            if (!r.ok) { gameStatus.text = Fail(r); return; }
            foreach (var c in Json.Array<ClassDto>(r.body))
            {
                var id = c.id;
                var label = $"{c.name} (HP{c.baseHp}/ATK{c.baseAttack}/DEF{c.baseDefense})";
                var btn = Btn(classRow, label, Vector2.zero, () => { selectedClassId = id; gameStatus.text = "Lớp chọn: " + label; }, 375, 60);
                var lrt = btn.GetComponent<RectTransform>();
                lrt.anchorMin = lrt.anchorMax = new Vector2(0, 0.5f);
                // ponytail: pivot x=0 -> layout group xếp từ mép trái, không thò ra ngoài màn hình
                lrt.pivot = new Vector2(0, 0.5f);
                lrt.sizeDelta = new Vector2(375, 60);
            }
        });
    }

    void LoadCharacters()
    {
        ApiClient.Instance.Get("/api/characters", r =>
        {
            ClearRows();
            if (!r.ok) { gameStatus.text = Fail(r); return; }
            var list = Json.Array<CharacterDto>(r.body);
            gameStatus.text = $"Có {list.Length} nhân vật";
            foreach (var c in list) AddRow(c);
        });
    }

    void AddRow(CharacterDto c)
    {
        var row = Panel(charList, "Row_" + c.id, new Color(1, 1, 1, 0.06f));
        var rt = row.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, 60);

        var lbl = Label(row.transform, $"#{c.id} {c.name} · {c.className} · Lv{c.level} · HP{c.hp}/ATK{c.attack}/DEF{c.defense}",
            Vector2.zero, 24, TextAnchor.MiddleLeft);
        var lrt = lbl.rectTransform;
        lrt.anchorMin = new Vector2(0, 0);
        lrt.anchorMax = new Vector2(1, 1);
        lrt.offsetMin = new Vector2(18, 0);
        lrt.offsetMax = new Vector2(-330, 0);

        var id = c.id;
        var lv = Btn(row.transform, "Lv+", new Vector2(0, 0), () => LevelUp(id), 135, 48);
        var lvrt = lv.GetComponent<RectTransform>();
        lvrt.anchorMin = lvrt.anchorMax = new Vector2(1, 0.5f);
        lvrt.anchoredPosition = new Vector2(-172, 0);

        var del = Btn(row.transform, "Xoá", new Vector2(0, 0), () => DeleteChar(id), 135, 48);
        var drt = del.GetComponent<RectTransform>();
        drt.anchorMin = drt.anchorMax = new Vector2(1, 0.5f);
        drt.anchoredPosition = new Vector2(-30, 0);

        charRows.Add(row);
    }

    void CreateCharacter()
    {
        if (selectedClassId == 0) { gameStatus.text = "Chọn lớp trước"; return; }
        var json = UnityEngine.JsonUtility.ToJson(new CreateCharacterRequest
        {
            name = createNameInput.text,
            classId = selectedClassId
        });
        ApiClient.Instance.Post("/api/characters", json, r =>
        {
            gameStatus.text = r.ok ? $"Tạo OK ({r.status}): {r.body}" : Fail(r);
            if (r.ok) { createNameInput.text = ""; LoadCharacters(); }
        });
    }

    void LevelUp(int id)
    {
        ApiClient.Instance.Post($"/api/characters/{id}/level-up", null, r =>
        {
            gameStatus.text = r.ok ? $"Lv+ OK: {r.body}" : Fail(r);
            if (r.ok) LoadCharacters();
        });
    }

    void DeleteChar(int id)
    {
        ApiClient.Instance.Delete($"/api/characters/{id}", r =>
        {
            gameStatus.text = r.ok ? $"Xoá OK ({r.status})" : Fail(r);
            if (r.ok) LoadCharacters();
        });
    }

    // ---------- helpers ----------
    static string Fail(ApiResult r)
    {
        string msg = null;
        try { msg = UnityEngine.JsonUtility.FromJson<ErrorDto>(r.body).message; } catch { }
        return $"Lỗi {r.status}: {(string.IsNullOrEmpty(msg) ? r.body : msg)}";
    }

    // ponytail: DestroyImmediate vì row mới được add ngay trong cùng frame (Destroy bị deferred gây cộng dồn)
    void ClearRows()
    {
        foreach (var go in charRows) if (go) DestroyImmediate(go);
        charRows.Clear();
    }

    static void ClearChildren(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) DestroyImmediate(t.GetChild(i).gameObject);
    }
}

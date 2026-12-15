using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// One Touch's world-space Quest menu. Original football broadcast-inspired layout,
/// with large controls and clear sections designed for headset readability.
/// </summary>
public class HalftimeMainMenu : MonoBehaviour
{
    static readonly Color Navy = new Color(0.018f, 0.035f, 0.065f);
    static readonly Color Panel = new Color(0.045f, 0.075f, 0.115f);
    static readonly Color PanelRaised = new Color(0.075f, 0.115f, 0.16f);
    static readonly Color Lime = new Color(0.72f, 0.94f, 0.25f);
    static readonly Color Muted = new Color(0.66f, 0.73f, 0.81f);
    static readonly Color White = new Color(0.96f, 0.98f, 1f);

    Canvas canvas;
    Text pageTitle;
    Text pageBody;
    Text status;
    GameObject contentPanel;
    GameObject lockerBadgePanel;
    GameObject multiplayerPanel;
    GameObject storePanel;
    GameObject ccPortalButton;
    Text badgePreview;
    string selectedBadge = "CC CREATOR";
    string currentPage = "PLAY";

    void Start() { Build(); }

    void Build()
    {
        var canvasObject = new GameObject("ONE TOUCH VR - Main Menu Canvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvasObject.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 18;
        canvasObject.AddComponent<GraphicRaycaster>();
        canvasObject.transform.position = new Vector3(0, 1.62f, -1.85f);
        canvasObject.transform.rotation = Quaternion.identity;
        canvasObject.transform.localScale = Vector3.one * 0.0024f;
        canvas.GetComponent<RectTransform>().sizeDelta = new Vector2(1600, 960);

        var root = PanelObject("Main Backplate", canvas.transform, Navy, new Vector2(1600,960), Vector2.zero);
        var header = PanelObject("Top Header", root.transform, Panel, new Vector2(1540,142), new Vector2(0,390));
        Label(header.transform, "ONE TOUCH", 64, Lime, new Vector2(-500,15), new Vector2(450,90), TextAnchor.MiddleLeft, FontStyle.Bold);
        Label(header.transform, "VR", 42, White, new Vector2(-245,15), new Vector2(100,80), TextAnchor.MiddleLeft, FontStyle.Bold);
        Label(header.transform, "YOUR CLUB. YOUR TOUCH. YOUR GAME.", 23, Muted, new Vector2(330,10), new Vector2(650,65), TextAnchor.MiddleRight, FontStyle.Bold);
        PanelObject("Header Accent", header.transform, Lime, new Vector2(8,92), new Vector2(-745,-12));

        var nav = PanelObject("Main Navigation", root.transform, Panel, new Vector2(330,710), new Vector2(-585,-48));
        Label(nav.transform, "MAIN MENU", 20, Muted, new Vector2(0,315), new Vector2(270,42), TextAnchor.MiddleLeft, FontStyle.Bold);
        string[] names = {"PLAY", "TRAINING", "CAREER", "CLUBS", "ONLINE", "LOCKER ROOM", "STORE", "CC BADGE", "SETTINGS"};
        for (int i=0;i<names.Length;i++)
        {
            string key = names[i];
            MakeButton(nav.transform, key, new Vector2(0, 260-i*70), new Vector2(285,60), () => ShowPage(key));
        }

        contentPanel = PanelObject("Main Content", root.transform, Panel, new Vector2(1120,710), new Vector2(185,-48));
        Label(contentPanel.transform, "MATCH CENTRE  /  ONE TOUCH VR", 21, Lime, new Vector2(-5,300), new Vector2(980,48), TextAnchor.MiddleLeft, FontStyle.Bold);
        pageTitle = Label(contentPanel.transform, "MATCH DAY", 66, White, new Vector2(-5,195), new Vector2(980,100), TextAnchor.MiddleLeft, FontStyle.Bold);
        pageBody = Label(contentPanel.transform, "Choose your mode and get ready to play.", 29, Muted, new Vector2(-5,95), new Vector2(970,105), TextAnchor.MiddleLeft, FontStyle.Normal);

        var feature = PanelObject("Featured Match Card", contentPanel.transform, PanelRaised, new Vector2(980,205), new Vector2(0,-90));
        Label(feature.transform, "STEP ONTO THE PITCH", 30, White, new Vector2(0,45), new Vector2(900,60), TextAnchor.MiddleCenter, FontStyle.Bold);
        Label(feature.transform, "Quick match or sharpen your skills in training.", 22, Muted, new Vector2(0,-12), new Vector2(900,42), TextAnchor.MiddleCenter, FontStyle.Normal);
        MakeButton(feature.transform, "KICK OFF", new Vector2(-225,-72), new Vector2(390,66), StartMatch);
        MakeButton(feature.transform, "TRAINING", new Vector2(225,-72), new Vector2(390,66), StartPractice);

        status = Label(contentPanel.transform, "QUEST EDITION  •  PRE-RELEASE BUILD", 20, Muted, new Vector2(0,-310), new Vector2(980,42), TextAnchor.MiddleCenter, FontStyle.Normal);
        ccPortalButton = MakeButton(contentPanel.transform, "OPEN CC CREATOR PORTAL", new Vector2(0,-190), new Vector2(620,76),
            () => Application.OpenURL("https://7zfvmnf42j-art.github.io/Half-time-vr/cc-apply/"));
        ccPortalButton.SetActive(false);

        BuildLockerBadges();
        var storeUI = contentPanel.AddComponent<LockerStore>();
        storePanel = storeUI.Build(contentPanel.transform, SetStatus);
        storePanel.SetActive(false);
        var multiplayerUI = contentPanel.AddComponent<MultiplayerMenu>();
        multiplayerPanel = multiplayerUI.Build(contentPanel.transform, SetStatus);
        multiplayerPanel.SetActive(false);

        var footer = PanelObject("Footer", root.transform, Navy, new Vector2(1540,46), new Vector2(0,-455));
        Label(footer.transform, "ONE TOUCH VR  /  MATCH CENTRE", 17, Muted, new Vector2(-520,0), new Vector2(650,38), TextAnchor.MiddleLeft, FontStyle.Normal);
        Label(footer.transform, "META QUEST EDITION", 17, Lime, new Vector2(520,0), new Vector2(450,38), TextAnchor.MiddleRight, FontStyle.Bold);

        if (FindObjectOfType<EventSystem>() == null) new GameObject("EventSystem", typeof(EventSystem));
        ShowPage("PLAY");
    }

    void StartMatch()
    {
        if (MatchRules.Instance != null) MatchRules.Instance.BeginMatch();
        EnterPitch("Match started. Trigger to shoot, A/X to pass, B/Y to lob near the ball.");
    }

    void StartPractice()
    {
        if (MatchRules.Instance != null) MatchRules.Instance.BeginPractice();
        EnterPitch("Practice started. Work on your shots and passing.");
    }

    void EnterPitch(string message)
    {
        if (canvas != null) canvas.gameObject.SetActive(false);
        SetStatus(message);
    }

    void ShowPage(string page)
    {
        currentPage = page;
        pageTitle.text = page == "PLAY" ? "MATCH DAY" : page;
        if (lockerBadgePanel != null) lockerBadgePanel.SetActive(page == "LOCKER ROOM");
        if (multiplayerPanel != null) multiplayerPanel.SetActive(page == "ONLINE");
        if (storePanel != null) storePanel.SetActive(page == "STORE");
        if (ccPortalButton != null) ccPortalButton.SetActive(page == "CC BADGE");

        switch (page)
        {
            case "PLAY": pageBody.text = "Choose a match and take to the pitch."; break;
            case "TRAINING": pageBody.text = "Build your touch, passing and shooting in the training ground."; break;
            case "CAREER": pageBody.text = "Build your player, develop your club and chase silverware."; break;
            case "CLUBS": pageBody.text = "Create your club identity and prepare your squad."; break;
            case "LOCKER ROOM": pageBody.text = "Customise your player, colours, boots and badges."; break;
            case "STORE": pageBody.text = "Preview your look before choosing your kit and accessories."; break;
            case "ONLINE": pageBody.text = "Find an open room, create a lobby or join with a room code."; break;
            case "CC BADGE": pageBody.text = "Official creator badges are for approved One Touch creators. Open the creator portal to apply; badge downloads will be enabled when approval verification is connected."; break;
            default: pageBody.text = "Adjust your game preferences and comfort settings."; break;
        }

        SetStatus(page + " selected");
    }

    void BuildLockerBadges()
    {
        lockerBadgePanel = PanelObject("Locker Badge Collection", contentPanel.transform, Navy,
            new Vector2(1030,470), new Vector2(0,-100));
        badgePreview = Label(lockerBadgePanel.transform, "", 34, Lime,
            new Vector2(0,160), new Vector2(900,70), TextAnchor.MiddleCenter, FontStyle.Bold);
        string[] badges = {"CC CREATOR", "PRO", "CAPTAIN", "LEGEND", "DEV TESTER"};
        for (int i=0;i<badges.Length;i++)
        {
            string badge = badges[i];
            int column = i % 3;
            int row = i / 3;
            Vector2 position = new Vector2(-310 + column*310, 55-row*112);
            MakeButton(lockerBadgePanel.transform, badge, position, new Vector2(275,78), () => SelectBadge(badge));
        }
        var ownerCard = PanelObject("Reserved Owner Badge", lockerBadgePanel.transform,
            PanelRaised, new Vector2(850,62), new Vector2(0,-190));
        Label(ownerCard.transform, "★  OWNER BADGE  ★   RESERVED FOR THE GAME OWNER",
            21, Lime, Vector2.zero, new Vector2(820,52), TextAnchor.MiddleCenter, FontStyle.Bold);
        SelectBadge(selectedBadge);
        lockerBadgePanel.SetActive(false);
    }

    void SelectBadge(string badge)
    {
        selectedBadge = badge;
        if (badgePreview != null) badgePreview.text = "★  " + badge + " BADGE  ★";
        SetStatus(badge + " badge preview selected");
    }

    void SetStatus(string message)
    {
        if (status != null) status.text = message;
    }

    GameObject PanelObject(string label, Transform parent, Color colour, Vector2 size, Vector2 position)
    {
        var go = new GameObject(label, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        go.GetComponent<Image>().color = colour;
        return go;
    }

    Text Label(Transform parent, string value, int size, Color colour, Vector2 position,
        Vector2 dimensions, TextAnchor alignment, FontStyle style)
    {
        var go = new GameObject("Text - " + value, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        var text = go.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = colour;
        text.alignment = alignment;
        text.fontStyle = style;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    GameObject MakeButton(Transform parent, string value, Vector2 position, Vector2 dimensions,
        UnityEngine.Events.UnityAction action)
    {
        var go = PanelObject("Button - " + value, parent, PanelRaised, dimensions, position);
        var button = go.AddComponent<Button>();
        var colours = button.colors;
        colours.normalColor = PanelRaised;
        colours.highlightedColor = new Color(0.17f,0.24f,0.29f);
        colours.pressedColor = Lime;
        colours.selectedColor = new Color(0.17f,0.24f,0.29f);
        button.colors = colours;
        button.onClick.AddListener(action);
        Label(go.transform, value, 25, White, Vector2.zero,
            dimensions - new Vector2(24,12), TextAnchor.MiddleCenter, FontStyle.Bold);
        return go;
    }
}
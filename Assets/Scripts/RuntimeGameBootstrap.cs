using UnityEngine;
using UnityEngine.UI;

public static class RuntimeGameBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void BuildGameIfNeeded()
    {
        if (Object.FindObjectOfType<BalloonController>() != null)
        {
            return;
        }

        Camera camera = CreateCamera();
        GameObject balloon = CreateBalloon();
        camera.gameObject.AddComponent<CameraFollow>().SetTarget(balloon.transform);

        GameObject bubblePrefab = CreateBubblePrefab();
        GameObject branchPrefab = CreateBranchPrefab();

        LevelSpawner spawner = new GameObject("Level Spawner").AddComponent<LevelSpawner>();
        spawner.Configure(balloon.GetComponent<BalloonController>(), bubblePrefab, branchPrefab);

        CreateClouds(balloon.transform);
        CreateGround();
        CreateHud(balloon.GetComponent<BalloonController>());
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 2f, -10f);

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5.3f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.52f, 0.78f, 0.95f);
        return camera;
    }

    private static GameObject CreateBalloon()
    {
        GameObject balloon = new GameObject("Player Balloon");
        balloon.tag = "Player";
        balloon.transform.position = Vector3.zero;

        SpriteRenderer renderer = balloon.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSprite(64, 76, (x, y, w, h) =>
        {
            float dx = (x - w * 0.5f) / (w * 0.45f);
            float dy = (y - h * 0.53f) / (h * 0.43f);
            float shell = dx * dx + dy * dy;
            if (shell <= 1f)
            {
                float shine = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(dx + 0.35f, dy - 0.35f), Vector2.zero) * 2.2f);
                return Color.Lerp(new Color(0.95f, 0.14f, 0.24f, 1f), new Color(1f, 0.72f, 0.76f, 1f), shine);
            }

            bool knot = Mathf.Abs(dx) < 0.2f && y < h * 0.13f;
            return knot ? new Color(0.75f, 0.05f, 0.12f, 1f) : Color.clear;
        });
        renderer.sortingOrder = 5;

        Rigidbody2D body = balloon.AddComponent<Rigidbody2D>();
        body.gravityScale = 0f;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        CircleCollider2D collider = balloon.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.48f;
        balloon.AddComponent<BalloonController>();
        return balloon;
    }

    private static GameObject CreateBubblePrefab()
    {
        GameObject bubble = new GameObject("Air Bubble Prefab");
        bubble.SetActive(false);
        SpriteRenderer renderer = bubble.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSprite(48, 48, (x, y, w, h) =>
        {
            float dx = (x - w * 0.5f) / (w * 0.43f);
            float dy = (y - h * 0.5f) / (h * 0.43f);
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d > 1f)
            {
                return Color.clear;
            }

            float rim = Mathf.SmoothStep(0.6f, 1f, d);
            return Color.Lerp(new Color(0.8f, 0.96f, 1f, 0.35f), new Color(1f, 1f, 1f, 0.88f), rim);
        });
        renderer.sortingOrder = 3;
        CircleCollider2D collider = bubble.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.4f;
        bubble.AddComponent<AirBubble>();
        bubble.AddComponent<ScrollingCleanup>();
        return bubble;
    }

    private static GameObject CreateBranchPrefab()
    {
        GameObject branch = new GameObject("Branch Prefab");
        branch.SetActive(false);
        SpriteRenderer renderer = branch.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSprite(96, 16, (x, y, w, h) =>
        {
            float center = h * 0.5f + Mathf.Sin(x * 0.18f) * 2f;
            float width = Mathf.Lerp(7f, 4f, x / (float)w);
            if (Mathf.Abs(y - center) < width)
            {
                return Color.Lerp(new Color(0.35f, 0.18f, 0.08f, 1f), new Color(0.55f, 0.32f, 0.13f, 1f), y / (float)h);
            }

            if (x > w * 0.72f && Mathf.Abs(y - (center + 5f)) < 2.4f)
            {
                return new Color(0.18f, 0.43f, 0.15f, 1f);
            }

            return Color.clear;
        });
        renderer.sortingOrder = 4;
        BoxCollider2D collider = branch.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1f, 0.45f);
        branch.AddComponent<BranchObstacle>();
        branch.AddComponent<ScrollingCleanup>();
        return branch;
    }

    private static void CreateHud(BalloonController balloon)
    {
        GameObject canvasObject = new GameObject("HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        Slider air = CreateSlider(canvasObject.transform);
        Text height = CreateText(canvasObject.transform, "Height 0 m", new Vector2(24f, -22f), TextAnchor.UpperLeft, 24);
        Text message = CreateText(canvasObject.transform, "", Vector2.zero, TextAnchor.MiddleCenter, 34);
        message.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        message.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        message.rectTransform.sizeDelta = new Vector2(760f, 220f);
        message.enabled = false;

        GameManager manager = new GameObject("Game Manager").AddComponent<GameManager>();
        manager.Configure(balloon, air, height, message);
    }

    private static Slider CreateSlider(Transform parent)
    {
        GameObject root = new GameObject("Air Meter");
        root.transform.SetParent(parent, false);
        RectTransform rect = root.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -58f);
        rect.sizeDelta = new Vector2(240f, 18f);

        Slider slider = root.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.42f;

        Image background = CreateUiImage(root.transform, "Background", new Color(0.12f, 0.22f, 0.28f, 0.55f));
        background.rectTransform.sizeDelta = rect.sizeDelta;
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(root.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(2f, 2f);
        fillAreaRect.offsetMax = new Vector2(-2f, -2f);

        Image fill = CreateUiImage(fillArea.transform, "Fill", new Color(0.95f, 0.25f, 0.3f, 0.95f));
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        slider.fillRect = fill.rectTransform;
        slider.targetGraphic = fill;
        return slider;
    }

    private static Image CreateUiImage(Transform parent, string name, Color color)
    {
        GameObject imageObject = new GameObject(name);
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = imageObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(Transform parent, string value, Vector2 offset, TextAnchor alignment, int size)
    {
        GameObject textObject = new GameObject(value);
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = offset;
        rect.sizeDelta = new Vector2(420f, 70f);

        Text text = textObject.AddComponent<Text>();
        text.text = value;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null)
        {
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private static void CreateClouds(Transform target)
    {
        for (int i = 0; i < 18; i++)
        {
            GameObject cloud = new GameObject("Cloud");
            cloud.transform.position = new Vector3(Random.Range(-8f, 8f), Random.Range(-3f, 32f), 1f);
            cloud.transform.localScale = Vector3.one * Random.Range(1.2f, 2.4f);
            SpriteRenderer renderer = cloud.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateSprite(96, 36, (x, y, w, h) =>
            {
                float a = Mathf.Max(
                    CircleAlpha(x, y, w * 0.28f, h * 0.55f, 22f),
                    CircleAlpha(x, y, w * 0.48f, h * 0.42f, 27f),
                    CircleAlpha(x, y, w * 0.67f, h * 0.58f, 20f));
                return new Color(1f, 1f, 1f, a * 0.52f);
            });
            renderer.sortingOrder = 0;
            cloud.AddComponent<WindDrift>();
            ScrollingCleanup cleanup = cloud.AddComponent<ScrollingCleanup>();
            cleanup.SetTarget(target);
        }
    }

    private static void CreateGround()
    {
        GameObject ground = new GameObject("Start Ground");
        ground.transform.position = new Vector3(0f, -1.45f, 0f);
        ground.transform.localScale = new Vector3(18f, 1f, 1f);
        SpriteRenderer renderer = ground.AddComponent<SpriteRenderer>();
        renderer.sprite = CreateSprite(32, 16, (x, y, w, h) => new Color(0.22f, 0.55f, 0.2f, 1f));
        renderer.sortingOrder = 1;
    }

    private static Sprite CreateSprite(int width, int height, System.Func<int, int, int, int, Color> pixel)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, pixel(x, y, width, height));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 64f);
    }

    private static float CircleAlpha(float x, float y, float cx, float cy, float radius)
    {
        return Mathf.Clamp01(1f - Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy)) / radius);
    }
}

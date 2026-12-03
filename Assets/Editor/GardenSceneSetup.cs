using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Editor Utility to automatically build the entire 3D Vegetable Garden Scene,
/// FPS Player Controller, Colliders, and UI Canvas in Unity.
/// Access via menu: Tools > Build Vegetable Garden Scene
/// </summary>
public class GardenSceneSetup : EditorWindow
{
    [MenuItem("Tools/Build Vegetable Garden Scene")]
    public static void GenerateScene()
    {
        // 1. Setup Main Camera & Directional Lighting
        SetupLightingAndCamera();

        // 2. Build Ground & Environment Surfaces
        GameObject environmentParent = new GameObject("--- ENVIRONMENT ---");
        CreateTerrain(environmentParent);
        CreateGardenPlot(environmentParent);

        // 3. Build House & Interior (With Solid Colliders)
        GameObject houseParent = new GameObject("--- HOUSE & INTERIOR ---");
        houseParent.transform.SetParent(environmentParent.transform);
        CreateHouse(houseParent);

        // 4. Build Garden Fence & Trees
        GameObject gardenParent = new GameObject("--- GARDEN & FENCE ---");
        gardenParent.transform.SetParent(environmentParent.transform);
        CreateFence(gardenParent);
        CreateTrees(gardenParent);

        // 5. Spawn Collectible Vegetables
        GameObject vegParent = new GameObject("--- VEGETABLES ---");
        SpawnVegetables(vegParent);

        // 6. Create FPS Player
        GameObject player = CreateFPSPlayer();

        // 7. Build UI Canvas (YouTube Tutorial Style)
        GameObject uiCanvas = CreateUICanvas();

        // 8. Create & Link GameManager
        CreateGameManager(player, uiCanvas, vegParent);

        Debug.Log(" Successfully built the Vegetable Garden Game Scene!");
        EditorUtility.DisplayDialog("Scene Setup Complete",
            "The 3D FPS Low-Poly Garden Scene, Colliders, UI, and Game Logic have been created!\n\nPress PLAY in Unity to test.", "OK");
    }

    private static void SetupLightingAndCamera()
    {
        // Directional Light
        Light sun = RenderSettings.sun;
        if (sun == null)
        {
            GameObject sunGo = new GameObject("Directional Light");
            sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
        }
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        sun.color = new Color(1.0f, 0.95f, 0.85f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;

        RenderSettings.ambientLight = new Color(0.4f, 0.45f, 0.5f);
    }

    private static void CreateTerrain(GameObject parent)
    {
        // Main Grass Ground
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Grass Ground";
        ground.transform.SetParent(parent.transform);
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(8f, 1f, 8f);

        Material grassMat = new Material(Shader.Find("Standard"));
        grassMat.color = new Color(0.35f, 0.65f, 0.28f);
        ground.GetComponent<Renderer>().material = grassMat;
    }

    private static void CreateGardenPlot(GameObject parent)
    {
        GameObject gardenSoil = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gardenSoil.name = "Garden Soil Plot";
        gardenSoil.transform.SetParent(parent.transform);
        gardenSoil.transform.position = new Vector3(6f, 0.05f, 0f);
        gardenSoil.transform.localScale = new Vector3(7f, 0.1f, 7f);

        Material soilMat = new Material(Shader.Find("Standard"));
        soilMat.color = new Color(0.36f, 0.24f, 0.15f);
        gardenSoil.GetComponent<Renderer>().material = soilMat;
    }

    private static void CreateHouse(GameObject parent)
    {
        Material wallMat = new Material(Shader.Find("Standard")) { color = new Color(0.72f, 0.52f, 0.35f) };
        Material roofMat = new Material(Shader.Find("Standard")) { color = new Color(0.55f, 0.2f, 0.15f) };
        Material tableMat = new Material(Shader.Find("Standard")) { color = new Color(0.45f, 0.3f, 0.18f) };

        // Back Wall
        CreateWall("Wall_Back", new Vector3(-5f, 2f, 4f), new Vector3(6f, 4f, 0.4f), wallMat, parent);
        // Left Wall
        CreateWall("Wall_Left", new Vector3(-8f, 2f, 0f), new Vector3(0.4f, 4f, 8.4f), wallMat, parent);
        // Right Wall
        CreateWall("Wall_Right", new Vector3(-2f, 2f, 0f), new Vector3(0.4f, 4f, 8.4f), wallMat, parent);
        // Front Wall - Left Side
        CreateWall("Wall_Front_Left", new Vector3(-6.8f, 2f, -4f), new Vector3(2.4f, 4f, 0.4f), wallMat, parent);
        // Front Wall - Right Side
        CreateWall("Wall_Front_Right", new Vector3(-3.2f, 2f, -4f), new Vector3(2.4f, 4f, 0.4f), wallMat, parent);
        // Door Lintel Wall Top
        CreateWall("Wall_Front_Top", new Vector3(-5f, 3.4f, -4f), new Vector3(1.2f, 1.2f, 0.4f), wallMat, parent);

        // Roof
        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "House Roof";
        roof.transform.SetParent(parent.transform);
        roof.transform.position = new Vector3(-5f, 4.3f, 0f);
        roof.transform.localScale = new Vector3(7f, 0.6f, 9f);
        roof.GetComponent<Renderer>().material = roofMat;

        // Interior Table
        GameObject table = GameObject.CreatePrimitive(PrimitiveType.Cube);
        table.name = "Interior Table";
        table.transform.SetParent(parent.transform);
        table.transform.position = new Vector3(-6.5f, 0.75f, 2f);
        table.transform.localScale = new Vector3(1.8f, 1.5f, 1.2f);
        table.GetComponent<Renderer>().material = tableMat;

        // Door Trigger Zone
        GameObject doorTrigger = new GameObject("House Exit Door Trigger");
        doorTrigger.transform.SetParent(parent.transform);
        doorTrigger.transform.position = new Vector3(-5f, 1.5f, -4f);
        BoxCollider doorCol = doorTrigger.AddComponent<BoxCollider>();
        doorCol.isTrigger = true;
        doorCol.size = new Vector3(1.6f, 3f, 1f);

        HouseDoor doorScript = doorTrigger.AddComponent<HouseDoor>();

        // Outside Spawn Target Point
        GameObject gardenSpawn = new GameObject("GardenSpawnPoint");
        gardenSpawn.transform.position = new Vector3(-5f, 1.6f, -6f);
        gardenSpawn.transform.SetParent(parent.transform);
        doorScript.gardenSpawnPoint = gardenSpawn.transform;
    }

    private static void CreateWall(string name, Vector3 pos, Vector3 scale, Material mat, GameObject parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.SetParent(parent.transform);
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().material = mat;
    }

    private static void CreateFence(GameObject parent)
    {
        Material fenceMat = new Material(Shader.Find("Standard")) { color = new Color(0.6f, 0.45f, 0.3f) };

        Vector3[] fencePositions = new Vector3[]
        {
            new Vector3(2.5f, 0.6f, 3.5f), new Vector3(6f, 0.6f, 3.5f), new Vector3(9.5f, 0.6f, 3.5f), // Top fence line
            new Vector3(9.5f, 0.6f, 0f),                                                            // Right side
            new Vector3(2.5f, 0.6f, -3.5f), new Vector3(9.5f, 0.6f, -3.5f)                         // Bottom fence line
        };

        Vector3[] fenceScales = new Vector3[]
        {
            new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f),
            new Vector3(0.2f, 1.2f, 7f),
            new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f)
        };

        for (int i = 0; i < fencePositions.Length; i++)
        {
            GameObject fenceSegment = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fenceSegment.name = $"Fence_Segment_{i + 1}";
            fenceSegment.transform.SetParent(parent.transform);
            fenceSegment.transform.position = fencePositions[i];
            fenceSegment.transform.localScale = fenceScales[i];
            fenceSegment.GetComponent<Renderer>().material = fenceMat;
        }
    }

    private static void CreateTrees(GameObject parent)
    {
        Material trunkMat = new Material(Shader.Find("Standard")) { color = new Color(0.4f, 0.25f, 0.15f) };
        Material foliageMat = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.5f, 0.2f) };

        Vector3[] treePositions = new Vector3[]
        {
            new Vector3(-12f, 0f, 6f), new Vector3(-11f, 0f, -8f),
            new Vector3(0f, 0f, 12f), new Vector3(14f, 0f, 8f),
            new Vector3(12f, 0f, -10f), new Vector3(-2f, 0f, -12f)
        };

        foreach (var pos in treePositions)
        {
            GameObject tree = new GameObject("Tree");
            tree.transform.SetParent(parent.transform);
            tree.transform.position = pos;

            // Trunk with Collider
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform);
            trunk.transform.localPosition = new Vector3(0f, 2f, 0f);
            trunk.transform.localScale = new Vector3(0.8f, 2f, 0.8f);
            trunk.GetComponent<Renderer>().material = trunkMat;

            // Foliage Cone/Sphere
            GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Leaves";
            leaves.transform.SetParent(tree.transform);
            leaves.transform.localPosition = new Vector3(0f, 4.5f, 0f);
            leaves.transform.localScale = new Vector3(3f, 3.5f, 3f);
            leaves.GetComponent<Renderer>().material = foliageMat;
        }
    }

    private static void SpawnVegetables(GameObject parent)
    {
        Material carrotMat = new Material(Shader.Find("Standard")) { color = new Color(1.0f, 0.5f, 0.0f) };
        Material cabbageMat = new Material(Shader.Find("Standard")) { color = new Color(0.3f, 0.8f, 0.3f) };

        Vector3[] spawnLocs = new Vector3[]
        {
            new Vector3(4.5f, 0.4f, 2.0f),
            new Vector3(7.0f, 0.4f, 1.5f),
            new Vector3(5.0f, 0.4f, -1.8f),
            new Vector3(7.5f, 0.4f, -1.0f),
            new Vector3(6.0f, 0.4f, 0.0f)
        };

        for (int i = 0; i < spawnLocs.Length; i++)
        {
            GameObject veg = GameObject.CreatePrimitive(i % 2 == 0 ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
            veg.name = $"Vegetable_{i + 1}";
            veg.transform.SetParent(parent.transform);
            veg.transform.position = spawnLocs[i];
            veg.transform.localScale = i % 2 == 0 ? new Vector3(0.4f, 0.5f, 0.4f) : new Vector3(0.6f, 0.6f, 0.6f);
            veg.GetComponent<Renderer>().material = i % 2 == 0 ? carrotMat : cabbageMat;

            // Trigger setup
            SphereCollider sc = veg.GetComponent<SphereCollider>();
            if (sc == null) sc = veg.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = 1.2f;

            // Tag & Collectible Component
            veg.tag = "Vegetable";
            veg.AddComponent<CollectibleVegetable>();
        }
    }

    private static GameObject CreateFPSPlayer()
    {
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "FPS Player";
        player.tag = "Player";
        player.transform.position = new Vector3(-5f, 1.6f, 0f); // Start inside house

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 2.0f;
        controller.radius = 0.5f;

        // Destroy default Capsule Collider as CharacterController handles collisions
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        // Main Camera
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            mainCam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        mainCam.transform.SetParent(player.transform);
        mainCam.transform.localPosition = new Vector3(0f, 0.8f, 0f); // Eye level
        mainCam.transform.localRotation = Quaternion.identity;

        return player;
    }

    private static GameObject CreateUICanvas()
    {
        GameObject canvasGo = new GameObject("HUD Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        // Top-Left Score Badge Panel
        GameObject scorePanel = new GameObject("ScorePanel");
        scorePanel.transform.SetParent(canvasGo.transform, false);
        RectTransform panelRect = scorePanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.anchoredPosition = new Vector2(20f, -20f);
        panelRect.sizeDelta = new Vector2(240f, 60f);

        Image panelImg = scorePanel.AddComponent<Image>();
        panelImg.color = new Color(0.1f, 0.15f, 0.2f, 0.85f);

        // Score Text (TextMeshPro)
        GameObject textGo = new GameObject("ScoreText");
        textGo.transform.SetParent(scorePanel.transform, false);
        RectTransform textRect = textGo.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmpText = textGo.AddComponent<TextMeshProUGUI>();
        tmpText.text = "Vegetables: 0 / 5";
        tmpText.fontSize = 22;
        tmpText.alignment = TextAlignmentOptions.Center;
        tmpText.color = Color.yellow;

        // Objective Start Screen Modal
        GameObject modal = new GameObject("ObjectiveModal");
        modal.transform.SetParent(canvasGo.transform, false);
        RectTransform modalRect = modal.AddComponent<RectTransform>();
        modalRect.anchorMin = new Vector2(0.2f, 0.2f);
        modalRect.anchorMax = new Vector2(0.8f, 0.8f);
        modalRect.sizeDelta = Vector2.zero;

        Image modalImg = modal.AddComponent<Image>();
        modalImg.color = new Color(0.05f, 0.08f, 0.12f, 0.95f);

        GameObject modalTextGo = new GameObject("ObjectiveText");
        modalTextGo.transform.SetParent(modal.transform, false);
        RectTransform mTextRect = modalTextGo.AddComponent<RectTransform>();
        mTextRect.anchorMin = new Vector2(0.1f, 0.3f);
        mTextRect.anchorMax = new Vector2(0.9f, 0.9f);
        mTextRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI mTmp = modalTextGo.AddComponent<TextMeshProUGUI>();
        mTmp.text = "<b>LUNCHTIME OBJECTIVE</b>\n\nStep outside your house into the garden plot and collect 5 vegetables for lunch!";
        mTmp.fontSize = 24;
        mTmp.alignment = TextAlignmentOptions.Center;
        mTmp.color = Color.white;

        return canvasGo;
    }

    private static void CreateGameManager(GameObject player, GameObject canvas, GameObject vegParent)
    {
        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();

        gm.totalVegetables = vegParent.transform.childCount;

        // Link UI references automatically
        Transform panel = canvas.transform.Find("ScorePanel");
        if (panel != null)
        {
            gm.scoreText = panel.GetComponentInChildren<TextMeshProUGUI>();
        }

        Transform modal = canvas.transform.Find("ObjectiveModal");
        if (modal != null)
        {
            gm.objectivePanel = modal.gameObject;
        }
    }
}
// Direct door script configuration
HouseDoor doorScript = doorTrigger.GetComponent<HouseDoor>();
if (doorScript == null) doorScript = doorTrigger.AddComponent<HouseDoor>();

// Outside Spawn Target Point
GameObject gardenSpawn = new GameObject("GardenSpawnPoint");
gardenSpawn.transform.position = new Vector3(-5f, 1.6f, -6f);
gardenSpawn.transform.SetParent(parent.transform);
doorScript.gardenSpawnPoint = gardenSpawn.transform;
    }

    private static void CreateWall(string name, Vector3 pos, Vector3 scale, Material mat, GameObject parent)
{
    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
    wall.name = name;
    wall.transform.SetParent(parent.transform);
    wall.transform.position = pos;
    wall.transform.localScale = scale;
    wall.GetComponent<Renderer>().material = mat;
}

private static void CreateFence(GameObject parent)
{
    Material fenceMat = new Material(Shader.Find("Standard")) { color = new Color(0.6f, 0.45f, 0.3f) };

    Vector3[] fencePositions = new Vector3[]
    {
            new Vector3(2.5f, 0.6f, 3.5f), new Vector3(6f, 0.6f, 3.5f), new Vector3(9.5f, 0.6f, 3.5f), // Top fence line
            new Vector3(9.5f, 0.6f, 0f),                                                            // Right side
            new Vector3(2.5f, 0.6f, -3.5f), new Vector3(9.5f, 0.6f, -3.5f)                         // Bottom fence line
    };

    Vector3[] fenceScales = new Vector3[]
    {
            new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f),
            new Vector3(0.2f, 1.2f, 7f),
            new Vector3(3.5f, 1.2f, 0.2f), new Vector3(3.5f, 1.2f, 0.2f)
    };

    for (int i = 0; i < fencePositions.Length; i++)
    {
        GameObject fenceSegment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fenceSegment.name = $"Fence_Segment_{i + 1}";
        fenceSegment.transform.SetParent(parent.transform);
        fenceSegment.transform.position = fencePositions[i];
        fenceSegment.transform.localScale = fenceScales[i];
        fenceSegment.GetComponent<Renderer>().material = fenceMat;
    }
}

private static void CreateTrees(GameObject parent)
{
    Material trunkMat = new Material(Shader.Find("Standard")) { color = new Color(0.4f, 0.25f, 0.15f) };
    Material foliageMat = new Material(Shader.Find("Standard")) { color = new Color(0.2f, 0.5f, 0.2f) };

    Vector3[] treePositions = new Vector3[]
    {
            new Vector3(-12f, 0f, 6f), new Vector3(-11f, 0f, -8f),
            new Vector3(0f, 0f, 12f), new Vector3(14f, 0f, 8f),
            new Vector3(12f, 0f, -10f), new Vector3(-2f, 0f, -12f)
    };

    foreach (var pos in treePositions)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.SetParent(parent.transform);
        tree.transform.position = pos;

        // Trunk with Collider
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = new Vector3(0f, 2f, 0f);
        trunk.transform.localScale = new Vector3(0.8f, 2f, 0.8f);
        trunk.GetComponent<Renderer>().material = trunkMat;

        // Foliage Cone/Sphere
        GameObject leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaves.name = "Leaves";
        leaves.transform.SetParent(tree.transform);
        leaves.transform.localPosition = new Vector3(0f, 4.5f, 0f);
        leaves.transform.localScale = new Vector3(3f, 3.5f, 3f);
        leaves.GetComponent<Renderer>().material = foliageMat;
    }
}

private static void SpawnVegetables(GameObject parent)
{
    Material carrotMat = new Material(Shader.Find("Standard")) { color = new Color(1.0f, 0.5f, 0.0f) };
    Material cabbageMat = new Material(Shader.Find("Standard")) { color = new Color(0.3f, 0.8f, 0.3f) };

    Vector3[] spawnLocs = new Vector3[]
    {
            new Vector3(4.5f, 0.4f, 2.0f),
            new Vector3(7.0f, 0.4f, 1.5f),
            new Vector3(5.0f, 0.4f, -1.8f),
            new Vector3(7.5f, 0.4f, -1.0f),
            new Vector3(6.0f, 0.4f, 0.0f)
    };

    for (int i = 0; i < spawnLocs.Length; i++)
    {
        GameObject veg = GameObject.CreatePrimitive(i % 2 == 0 ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
        veg.name = $"Vegetable_{i + 1}";
        veg.transform.SetParent(parent.transform);
        veg.transform.position = spawnLocs[i];
        veg.transform.localScale = i % 2 == 0 ? new Vector3(0.4f, 0.5f, 0.4f) : new Vector3(0.6f, 0.6f, 0.6f);
        veg.GetComponent<Renderer>().material = i % 2 == 0 ? carrotMat : cabbageMat;

        // Trigger setup
        SphereCollider sc = veg.GetComponent<SphereCollider>();
        if (sc == null) sc = veg.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 1.2f;

        // Tag & Collectible Component
        veg.tag = "Vegetable";
        if (veg.GetComponent<CollectibleVegetable>() == null)
            veg.AddComponent<CollectibleVegetable>();
    }
}

private static GameObject CreateFPSPlayer()
{
    GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
    player.name = "FPS Player";
    player.tag = "Player";
    player.transform.position = new Vector3(-5f, 1.6f, 0f); // Start inside house

    CharacterController controller = player.GetComponent<CharacterController>();
    if (controller == null) controller = player.AddComponent<CharacterController>();
    controller.height = 2.0f;
    controller.radius = 0.5f;

    // Destroy default Capsule Collider as CharacterController handles collisions
    CapsuleCollider cc = player.GetComponent<CapsuleCollider>();
    if (cc != null) Object.DestroyImmediate(cc);

    // Main Camera
    Camera mainCam = Camera.main;
    if (mainCam == null)
    {
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        mainCam = camGo.AddComponent<Camera>();
        camGo.AddComponent<AudioListener>();
    }
    mainCam.transform.SetParent(player.transform);
    mainCam.transform.localPosition = new Vector3(0f, 0.8f, 0f); // Eye level
    mainCam.transform.localRotation = Quaternion.identity;

    return player;
}

private static GameObject CreateUICanvas()
{
    GameObject canvasGo = new GameObject("HUD Canvas");
    Canvas canvas = canvasGo.AddComponent<Canvas>();
    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
    canvasGo.AddComponent<CanvasScaler>();
    canvasGo.AddComponent<GraphicRaycaster>();

    // Top-Left Score Badge Panel
    GameObject scorePanel = new GameObject("ScorePanel");
    scorePanel.transform.SetParent(canvasGo.transform, false);
    RectTransform panelRect = scorePanel.AddComponent<RectTransform>();
    panelRect.anchorMin = new Vector2(0f, 1f);
    panelRect.anchorMax = new Vector2(0f, 1f);
    panelRect.pivot = new Vector2(0f, 1f);
    panelRect.anchoredPosition = new Vector2(20f, -20f);
    panelRect.sizeDelta = new Vector2(240f, 60f);

    Image panelImg = scorePanel.AddComponent<Image>();
    panelImg.color = new Color(0.1f, 0.15f, 0.2f, 0.85f);

    // Score Text (TextMeshPro)
    GameObject textGo = new GameObject("ScoreText");
    textGo.transform.SetParent(scorePanel.transform, false);
    RectTransform textRect = textGo.AddComponent<RectTransform>();
    textRect.anchorMin = Vector2.zero;
    textRect.anchorMax = Vector2.one;
    textRect.sizeDelta = Vector2.zero;

    TextMeshProUGUI tmpText = textGo.AddComponent<TextMeshProUGUI>();
    tmpText.text = "Vegetables: 0 / 5";
    tmpText.fontSize = 22;
    tmpText.alignment = TextAlignmentOptions.Center;
    tmpText.color = Color.yellow;

    // Objective Start Screen Modal
    GameObject modal = new GameObject("ObjectiveModal");
    modal.transform.SetParent(canvasGo.transform, false);
    RectTransform modalRect = modal.AddComponent<RectTransform>();
    modalRect.anchorMin = new Vector2(0.2f, 0.2f);
    modalRect.anchorMax = new Vector2(0.8f, 0.8f);
    modalRect.sizeDelta = Vector2.zero;

    Image modalImg = modal.AddComponent<Image>();
    modalImg.color = new Color(0.05f, 0.08f, 0.12f, 0.95f);

    GameObject modalTextGo = new GameObject("ObjectiveText");
    modalTextGo.transform.SetParent(modal.transform, false);
    RectTransform mTextRect = modalTextGo.AddComponent<RectTransform>();
    mTextRect.anchorMin = new Vector2(0.1f, 0.3f);
    mTextRect.anchorMax = new Vector2(0.9f, 0.9f);
    mTextRect.sizeDelta = Vector2.zero;

    TextMeshProUGUI mTmp = modalTextGo.AddComponent<TextMeshProUGUI>();
    mTmp.text = "<b>LUNCHTIME OBJECTIVE</b>\n\nStep outside your house into the garden plot and collect 5 vegetables for lunch!";
    mTmp.fontSize = 24;
    mTmp.alignment = TextAlignmentOptions.Center;
    mTmp.color = Color.white;

    return canvasGo;
}

private static void CreateGameManager(GameObject player, GameObject canvas, GameObject vegParent)
{
    GameObject gmGo = new GameObject("GameManager");
    GameManager gm = gmGo.AddComponent<GameManager>();

    gm.totalVegetables = vegParent.transform.childCount;

    // Link UI references automatically
    Transform panel = canvas.transform.Find("ScorePanel");
    if (panel != null)
    {
        gm.scoreText = panel.GetComponentInChildren<TextMeshProUGUI>();
    }

    Transform modal = canvas.transform.Find("ObjectiveModal");
    if (modal != null)
    {
        gm.objectivePanel = modal.gameObject;
    }
}
}

// Below are fallback script definitions so GardenSceneSetup compiles cleanly even if standalone script files are not yet created in Assets/Scripts/
#if UNITY_EDITOR
public class HouseDoor : MonoBehaviour
{
    public Transform gardenSpawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && gardenSpawnPoint != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.CloseObjectivePanel();
            other.transform.position = gardenSpawnPoint.position;
        }
    }
}

public class CollectibleVegetable : MonoBehaviour
{
    [SerializeField] private int pointValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null) GameManager.Instance.AddVegetable(pointValue);
            Destroy(gameObject);
        }
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public GameObject objectivePanel;
    public TextMeshProUGUI scoreText;
    public Image itemIcon;

    [Header("Game Progression")]
    public int totalVegetables = 5;
    private int collectedCount = 0;
    private bool gameCompleted = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (objectivePanel != null)
            objectivePanel.SetActive(true);

        UpdateScoreUI();
    }

    public void CloseObjectivePanel()
    {
        if (objectivePanel != null)
            objectivePanel.SetActive(false);
    }

    public void AddVegetable(int amount = 1)
    {
        collectedCount += amount;
        UpdateScoreUI();

        if (collectedCount >= totalVegetables && !gameCompleted)
        {
            gameCompleted = true;
            if (scoreText != null) scoreText.text = $"Goal Met! ({collectedCount}/{totalVegetables})";
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Vegetables: {collectedCount} / {totalVegetables}";
        }
    }
}
#endif
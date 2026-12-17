using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using TMPro;
using System.Linq;

public static class FaltasSceneSetup
{
    private const string ScenePath = "Assets/Faltas_VR.unity";
    private const string CardboardScenePath = "Assets/Samples/Google Cardboard XR Plugin for Unity/1.36.0/Hello Cardboard/Scenes/VrMode.unity";
    private const string MaterialFolder = "Assets/Materials";

    [MenuItem("Tools/Faltas VR/Replace Goal With Football Goal")]
    public static void ReplaceGoalWithFootballGoal()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de substituir o gol.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var goal = FindRoot(scene, "Gol");
        var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/FootballGoal/source/footbal_goal.fbx");
        if (goal == null || model == null)
            throw new System.Exception("Gol ou footbal_goal.fbx não encontrado.");

        Transform trigger = goal.transform.Find("GolTrigger");
        if (trigger == null)
            throw new System.Exception("GolTrigger não encontrado; o modelo não será trocado.");

        var visualAnterior = new System.Collections.Generic.List<GameObject>();
        foreach (Transform child in goal.transform)
            if (child != trigger)
                visualAnterior.Add(child.gameObject);
        for (int i = 0; i < visualAnterior.Count; i++)
            visualAnterior[i].SetActive(false);

        var visualAntigo = goal.GetComponent<GolVisual>();
        if (visualAntigo != null)
            Object.DestroyImmediate(visualAntigo);

        var visual = PrefabUtility.InstantiatePrefab(model, scene) as GameObject;
        if (visual == null)
            throw new System.Exception("Não foi possível instanciar footbal_goal.fbx.");

        visual.name = "Gol Football Goal";
        visual.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        visual.transform.localScale = Vector3.one;
        var renderers = visual.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            throw new System.Exception("O FBX não contém renderizadores.");

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        if (bounds.size.x <= 0.001f || bounds.size.y <= 0.001f)
            throw new System.Exception("As dimensões do gol importado são inválidas.");

        float escala = Mathf.Min(7.32f / bounds.size.x, 2.44f / bounds.size.y);
        if (bounds.size.z > 0.001f)
            escala = Mathf.Min(escala, 2.8f / bounds.size.z);

        visual.transform.SetParent(goal.transform, false);
        visual.transform.localScale = Vector3.one * escala;
        visual.transform.localPosition = new Vector3(
            -bounds.center.x * escala,
            -bounds.min.y * escala,
            -bounds.center.z * escala);

        trigger.SetAsLastSibling();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"Faltas_VR: gol substituído por footbal_goal.fbx. Dimensões importadas: {bounds.size}; escala aplicada: {escala:0.###}.");
    }

    [MenuItem("Tools/Faltas VR/Replace Field With Tinker OBJ")]
    public static void ReplaceFieldWithTinkerObj()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de substituir o campo.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var field = FindRoot(scene, "Campo");
        var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/TinkerCampo.obj");
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Campo_Verde.mat");
        if (field == null || model == null || material == null)
            throw new System.Exception("Campo, modelo TinkerCampo.obj ou material Campo_Verde não encontrado.");

        var modelFilter = model.GetComponentInChildren<MeshFilter>();
        var fieldFilter = field.GetComponent<MeshFilter>();
        var fieldRenderer = field.GetComponent<MeshRenderer>();
        var fieldCollider = field.GetComponent<BoxCollider>();
        if (modelFilter == null || modelFilter.sharedMesh == null || fieldFilter == null || fieldRenderer == null || fieldCollider == null)
            throw new System.Exception("A malha ou os componentes do campo não estão configurados.");

        fieldFilter.sharedMesh = modelFilter.sharedMesh;
        fieldRenderer.sharedMaterial = material;
        fieldRenderer.enabled = true;
        field.transform.SetPositionAndRotation(new Vector3(0f, -0.1f, -7.71f), Quaternion.identity);
        field.transform.localScale = new Vector3(40f, 0.2f, 60f);
        fieldCollider.center = Vector3.zero;
        fieldCollider.size = Vector3.one;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Faltas_VR: malha do campo substituída pelo modelo TinkerCampo.obj.");
    }

    [MenuItem("Tools/Faltas VR/Replace Field With Fabulous Esboo-Migelo STL")]
    public static void ReplaceFieldWithFabulousEsbooMigeloStl()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de substituir o campo.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var field = FindRoot(scene, "Campo");
        var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Fabulous Esboo-Migelo.obj");
        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder + "/Campo_Verde.mat");
        if (field == null || model == null || material == null)
            throw new System.Exception("Campo, modelo Fabulous Esboo-Migelo.obj ou material Campo_Verde não encontrado.");

        var modelFilter = model.GetComponentInChildren<MeshFilter>();
        var fieldFilter = field.GetComponent<MeshFilter>();
        var fieldRenderer = field.GetComponent<MeshRenderer>();
        var fieldCollider = field.GetComponent<BoxCollider>();
        if (modelFilter == null || modelFilter.sharedMesh == null || fieldFilter == null || fieldRenderer == null || fieldCollider == null)
            throw new System.Exception("A malha ou os componentes do campo não estão configurados.");

        fieldFilter.sharedMesh = modelFilter.sharedMesh;
        fieldRenderer.sharedMaterial = material;
        fieldRenderer.enabled = true;
        field.transform.SetPositionAndRotation(new Vector3(0f, -0.1f, -7.71f), Quaternion.identity);
        field.transform.localScale = new Vector3(40f, 0.2f, 60f);
        fieldCollider.center = Vector3.zero;
        fieldCollider.size = Vector3.one;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Faltas_VR: malha do campo substituída por Fabulous Esboo-Migelo.stl (convertida para OBJ); material e collider preservados.");
    }

    [MenuItem("Tools/Faltas VR/Build Scene Part 4")]
    public static void Build()
    {
        EnsureFolder(MaterialFolder);
        var green = Material("Campo_Verde", new Color(0.12f, 0.42f, 0.12f));
        var white = Material("Bola_Branca", Color.white);
        var barrierMat = Material("Barreira", new Color(0.8f, 0.18f, 0.12f));
        var keeperMat = Material("Goleiro", new Color(0.1f, 0.28f, 0.85f));
        var goalMat = Material("Gol_Branco", new Color(0.9f, 0.9f, 0.9f));

        var target = SceneManager.GetActiveScene();
        if (target.path != ScenePath) throw new System.Exception("Abra a cena Assets/Faltas_VR.unity antes de montar a parte 4.");

        if (FindRoot(target, "Player") == null)
        {
            var cardboard = EditorSceneManager.OpenScene(CardboardScenePath, OpenSceneMode.Additive);
            var samplePlayer = FindRoot(cardboard, "Player");
            if (samplePlayer == null) throw new System.Exception("Player não encontrado na cena VrMode do Hello Cardboard.");
            var player = Object.Instantiate(samplePlayer);
            player.name = "Player";
            SceneManager.MoveGameObjectToScene(player, target);
            player.transform.SetPositionAndRotation(new Vector3(0, 1.6f, 0), Quaternion.identity);
            EditorSceneManager.CloseScene(cardboard, true);
        }

        var lightObject = GetOrCreateRoot(target, "Directional Light");
        var light = lightObject.GetComponent<Light>() ?? lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);

        var field = GetOrCreatePrimitive(target, "Campo", PrimitiveType.Cube);
        field.transform.SetPositionAndRotation(new Vector3(0, -0.1f, -7.71f), Quaternion.identity);
        field.transform.localScale = new Vector3(40, 0.2f, 60);
        if (field.GetComponent<Renderer>().sharedMaterial == null) field.GetComponent<Renderer>().sharedMaterial = green;

        var ball = GetOrCreatePrimitive(target, "Bola", PrimitiveType.Sphere);
        ball.transform.position = new Vector3(0, 0.15f, 0);
        ball.transform.localScale = Vector3.one * 0.3f;
        ball.GetComponent<Renderer>().sharedMaterial = white;
        var ballBody = ball.GetComponent<Rigidbody>() ?? ball.AddComponent<Rigidbody>();
        ballBody.mass = 0.43f;
        ballBody.useGravity = true;
        ballBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var barrier = GetOrCreateRoot(target, "Barreira");
        barrier.transform.position = new Vector3(0, 0, 9.15f);
        foreach (var x in new[] { -1.2f, -0.6f, 0f, 0.6f, 1.2f })
        {
            var name = "Jogador_" + x.ToString("0.0").Replace('-', 'm').Replace('.', '_');
            var capsule = GetOrCreatePrimitive(barrier.transform, name, PrimitiveType.Capsule);
            capsule.transform.SetParent(barrier.transform, false);
            capsule.transform.localPosition = new Vector3(x, 0.8f, 0);
            capsule.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f);
            capsule.tag = "Barreira";
            capsule.GetComponent<Renderer>().sharedMaterial = barrierMat;
        }

        var goal = GetOrCreateRoot(target, "Gol");
        goal.transform.position = new Vector3(0, 0, 20);
        MakeCube("TraveEsq", goal.transform, new Vector3(-3.66f, 1.22f, 0), new Vector3(0.12f, 2.44f, 0.12f), goalMat);
        MakeCube("TraveDir", goal.transform, new Vector3(3.66f, 1.22f, 0), new Vector3(0.12f, 2.44f, 0.12f), goalMat);
        MakeCube("Travessao", goal.transform, new Vector3(0, 2.44f, 0), new Vector3(7.44f, 0.12f, 0.12f), goalMat);
        MakeCube("RedeFundo", goal.transform, new Vector3(0, 1.22f, 2), new Vector3(7.44f, 2.44f, 0.05f), goalMat);
        var trigger = FindChild(goal.transform, "GolTrigger") ?? new GameObject("GolTrigger");
        trigger.transform.SetParent(goal.transform, false);
        trigger.transform.localPosition = new Vector3(0, 1.22f, 0.9f);
        var triggerCollider = trigger.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        trigger.tag = "Gol";

        var keeper = GetOrCreatePrimitive(target, "Goleiro", PrimitiveType.Capsule);
        keeper.transform.position = new Vector3(0, 0.95f, 19.6f);
        keeper.transform.localScale = new Vector3(0.7f, 0.95f, 0.7f);
        keeper.tag = "Goleiro";
        keeper.GetComponent<Renderer>().sharedMaterial = keeperMat;
        var keeperBody = keeper.GetComponent<Rigidbody>() ?? keeper.AddComponent<Rigidbody>();
        keeperBody.isKinematic = true;
        keeperBody.useGravity = false;

        var manager = GetOrCreateRoot(target, "GameManager");
        manager.transform.position = Vector3.zero;

        EditorSceneManager.MarkSceneDirty(target);
        EditorSceneManager.SaveScene(target);
        AssetDatabase.SaveAssets();
        Debug.Log("Faltas_VR: cenário da parte 4 criado e salvo.");
    }

    [MenuItem("Tools/Faltas VR/Build Power-Ups Part 6")]
    public static void BuildPowerUpsPart6()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de montar a parte 6.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        EnsureAssetFolder("Assets/Prefabs");
        EnsureFolder(MaterialFolder);
        int interactiveLayer = LayerMask.NameToLayer("Interactive");
        if (interactiveLayer < 0) throw new System.Exception("A Layer Interactive precisa existir antes da parte 6.");

        var particlePrefab = CreateCollectionParticlePrefab();
        CreatePowerUpPrefab("PowerUp_Forte", TipoPowerUp.ChuteForte, new Color(1f, 0.82f, 0.05f), particlePrefab);
        CreatePowerUpPrefab("PowerUp_Efeito", TipoPowerUp.Efeito, new Color(0.08f, 0.42f, 1f), particlePrefab);
        CreatePowerUpPrefab("PowerUp_Lento", TipoPowerUp.GoleiroLento, new Color(0.12f, 0.9f, 0.18f), particlePrefab);

        var points = GetOrCreateRoot(scene, "PontosPowerUp");
        points.transform.position = Vector3.zero;
        CreatePowerUpPoint(points.transform, "Ponto_Esq", new Vector3(-2.6f, 1.8f, -0.5f));
        CreatePowerUpPoint(points.transform, "Ponto_Dir", new Vector3(2.6f, 1.8f, -0.5f));
        CreatePowerUpPoint(points.transform, "Ponto_Cima", new Vector3(0, 3.4f, 0));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Faltas_VR: VFX, prefabs de power-up e pontos da parte 6 criados.");
    }

    [MenuItem("Tools/Faltas VR/Build VR HUD Part 7")]
    public static void BuildHudPart7()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de montar a parte 7.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        const string fontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
        if (font == null) throw new System.Exception("Importe os TMP Essentials antes de montar o HUD da parte 7.");

        var player = FindRoot(scene, "Player");
        var camera = player != null ? FindRecursive(player.transform, "Main Camera") : null;
        if (camera == null) throw new System.Exception("Main Camera não encontrada como filha de Player.");

        CreateHudText(camera, "Placar", new Vector3(0, 1f, 3f), 3f, font, string.Empty);
        CreateHudText(camera, "Mensagem", new Vector3(0, 0.2f, 3f), 5f, font, string.Empty);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Faltas_VR: Placar e Mensagem 3D criados como filhos da Main Camera para a parte 7.");
    }

    [MenuItem("Tools/Faltas VR/Wire GameManager Part 8")]
    public static void WireGameManagerPart8()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de configurar a parte 8.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var ball = FindRoot(scene, "Bola");
        var keeper = FindRoot(scene, "Goleiro");
        var barrierRoot = FindRoot(scene, "Barreira");
        var goal = FindRoot(scene, "Gol");
        var manager = FindRoot(scene, "GameManager");
        var player = FindRoot(scene, "Player");
        var field = FindRoot(scene, "Campo");
        var camera = player != null ? FindRecursive(player.transform, "Main Camera") : null;
        var scoreboard = camera != null ? FindChild(camera, "Placar") : null;
        var message = camera != null ? FindChild(camera, "Mensagem") : null;
        var pointsRoot = FindRoot(scene, "PontosPowerUp");
        int interactiveLayer = LayerMask.NameToLayer("Interactive");

        if (ball == null || keeper == null || barrierRoot == null || goal == null || manager == null || player == null || field == null || camera == null || scoreboard == null || message == null || pointsRoot == null)
            throw new System.Exception("Falta algum objeto necessário da cena para configurar o GameManager da parte 8.");
        if (interactiveLayer < 0) throw new System.Exception("A Layer Interactive precisa existir antes da parte 8.");

        RemoverMalhasVisuaisAntigas(barrierRoot.transform);
        RemoverMalhasVisuaisAntigas(keeper.transform);

        var ballLogic = ball.GetComponent<VRBola>() ?? ball.AddComponent<VRBola>();
        var accuracyIndicator = ball.GetComponent<IndicadorPrecisaoVR>() ?? ball.AddComponent<IndicadorPrecisaoVR>();
        var soccerBallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Soccer Ball/Prefabs/Soccer Ball.prefab");
        if (soccerBallPrefab != null)
        {
            ball.GetComponent<MeshFilter>().sharedMesh = soccerBallPrefab.GetComponent<MeshFilter>().sharedMesh;
            ball.GetComponent<MeshRenderer>().sharedMaterials = soccerBallPrefab.GetComponent<MeshRenderer>().sharedMaterials;
            var ballCollider = ball.GetComponent<SphereCollider>();
            if (ballCollider != null) ballCollider.radius = 0.11f;
            ball.transform.localScale = Vector3.one;
        }
        var keeperLogic = keeper.GetComponent<VRGoleiro>() ?? keeper.AddComponent<VRGoleiro>();
        var gaze = camera.GetComponent<VRGazeInteractor>() ?? camera.gameObject.AddComponent<VRGazeInteractor>();
        var strengthBar = camera.GetComponent<BarraForcaVR>() ?? camera.gameObject.AddComponent<BarraForcaVR>();
        var startMenu = camera.GetComponent<MenuInicialVR>() ?? camera.gameObject.AddComponent<MenuInicialVR>();
        var gazeProperties = new SerializedObject(gaze);
        gazeProperties.FindProperty("maxDistance").floatValue = 30f;
        gazeProperties.FindProperty("interactiveLayers").intValue = 1 << interactiveLayer;
        gazeProperties.ApplyModifiedPropertiesWithoutUndo();

        var forceProperties = new SerializedObject(strengthBar);
        forceProperties.FindProperty("velocidadeOscilacao").floatValue = 2f;
        forceProperties.ApplyModifiedPropertiesWithoutUndo();

        var accuracyProperties = new SerializedObject(accuracyIndicator);
        accuracyProperties.FindProperty("velocidadeOscilacao").floatValue = 2.4f;
        accuracyProperties.ApplyModifiedPropertiesWithoutUndo();

        var powerUps = new[]
        {
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_Forte.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_Efeito.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_Lento.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_GolDuplo.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_BarreiraSome.prefab"),
            AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PowerUp_MiraAssistida.prefab")
        };
        var pointTransforms = new[]
        {
            FindChild(pointsRoot.transform, "Ponto_Esq"),
            FindChild(pointsRoot.transform, "Ponto_Dir"),
            FindChild(pointsRoot.transform, "Ponto_Cima")
        };
        if (powerUps.Any(prefab => prefab == null) || pointTransforms.Any(point => point == null))
            throw new System.Exception("Os três prefabs e os três pontos da parte 6 precisam existir.");

        var gameLogic = manager.GetComponent<FaltaManager>() ?? manager.AddComponent<FaltaManager>();
        var properties = new SerializedObject(gameLogic);
        properties.FindProperty("bola").objectReferenceValue = ballLogic;
        properties.FindProperty("goleiro").objectReferenceValue = keeperLogic;
        properties.FindProperty("gol").objectReferenceValue = goal.transform;
        properties.FindProperty("barraForca").objectReferenceValue = strengthBar;
        properties.FindProperty("indicadorPrecisao").objectReferenceValue = accuracyIndicator;
        properties.FindProperty("menuInicial").objectReferenceValue = startMenu;
        properties.FindProperty("personagemPersonalizadoPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Lightning Poly/Football Essentials 3D/Prefabs/Character.prefab");
        properties.FindProperty("jogador").objectReferenceValue = player.transform;
        properties.FindProperty("limitesCampo").objectReferenceValue = field.GetComponent<Renderer>();
        properties.FindProperty("cameraVR").objectReferenceValue = camera;
        properties.FindProperty("placarTexto").objectReferenceValue = scoreboard.GetComponent<TextMeshPro>();
        properties.FindProperty("mensagemTexto").objectReferenceValue = message.GetComponent<TextMeshPro>();
        properties.FindProperty("barreira").objectReferenceValue = barrierRoot;
        properties.FindProperty("multiplicadorForte").floatValue = 3f;
        properties.FindProperty("velocidadeBase").floatValue = 24f;
        properties.FindProperty("margemAlturaAcimaGolChuteForte").floatValue = 6f;
        properties.FindProperty("distanciaMinimaBatedorGol").floatValue = 17f;
        properties.FindProperty("distanciaMaximaBatedorGol").floatValue = 23f;
        properties.FindProperty("distanciaJogadorBola").floatValue = 3f;
        properties.FindProperty("margemLimiteCampo").floatValue = 0.75f;
        properties.FindProperty("desvioMaximoHorizontalPrecisao").floatValue = 2f;
        properties.FindProperty("desvioAdicionalChuteForte").floatValue = 1f;
        properties.FindProperty("chancePuloDaForcaNoChute").floatValue = 0.2f;

        var prefabArray = properties.FindProperty("powerUpPrefabs");
        prefabArray.arraySize = powerUps.Length;
        for (int i = 0; i < powerUps.Length; i++) prefabArray.GetArrayElementAtIndex(i).objectReferenceValue = powerUps[i];

        var pointArray = properties.FindProperty("pontosPowerUp");
        pointArray.arraySize = pointTransforms.Length;
        for (int i = 0; i < pointTransforms.Length; i++) pointArray.GetArrayElementAtIndex(i).objectReferenceValue = pointTransforms[i];

        properties.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Faltas_VR: GameManager, referências e interações VR configurados conforme a parte 8.");
    }

    [MenuItem("Tools/Faltas VR/Build Evolution Part 11")]
    public static void BuildEvolutionPart11()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de montar a parte 11.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        EnsureAssetFolder("Assets/Prefabs");
        EnsureFolder(MaterialFolder);
        CreatePowerUpPrefab("PowerUp_GolDuplo", TipoPowerUp.GolDuplo, new Color(1f, 0.5f, 0.05f), AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX_Coleta.prefab"));
        CreatePowerUpPrefab("PowerUp_BarreiraSome", TipoPowerUp.BarreiraSome, new Color(0.75f, 0.2f, 1f), AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX_Coleta.prefab"));
        CreatePowerUpPrefab("PowerUp_MiraAssistida", TipoPowerUp.MiraAssistida, new Color(0.1f, 0.9f, 0.9f), AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/VFX_Coleta.prefab"));

        var player = FindRoot(scene, "Player");
        var ball = FindRoot(scene, "Bola");
        var barrier = FindRoot(scene, "Barreira");
        var goal = FindRoot(scene, "Gol");
        var keeper = FindRoot(scene, "Goleiro");
        if (player == null || ball == null || barrier == null || goal == null || keeper == null)
            throw new System.Exception("A cena precisa conter Player, Bola, Barreira, Gol e Goleiro antes da parte 11.");

        foreach (Transform capsule in barrier.transform)
            capsule.gameObject.tag = "Barreira";
        var goalTrigger = FindChild(goal.transform, "GolTrigger");
        if (goalTrigger == null) throw new System.Exception("GolTrigger não encontrado dentro de Gol.");
        goalTrigger.gameObject.tag = "Gol";
        var triggerCollider = goalTrigger.GetComponent<BoxCollider>() ?? goalTrigger.gameObject.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(7.2f, 2.3f, 1.4f);
        keeper.tag = "Goleiro";
        var keeperBody = keeper.GetComponent<Rigidbody>();
        if (keeperBody == null) throw new System.Exception("Goleiro está sem Rigidbody.");
        keeperBody.isKinematic = true;
        keeperBody.useGravity = false;

        player.transform.position = new Vector3(0f, 1.6f, -3f);
        var barrierMotion = barrier.GetComponent<BarreiraMovel>() ?? barrier.AddComponent<BarreiraMovel>();
        var barrierMotionProperties = new SerializedObject(barrierMotion);
        barrierMotionProperties.FindProperty("bola").objectReferenceValue = ball.GetComponent<Rigidbody>();
        barrierMotionProperties.FindProperty("gol").objectReferenceValue = goal.transform;
        barrierMotionProperties.FindProperty("distanciaDaBola").floatValue = 9.15f;
        barrierMotionProperties.FindProperty("amplitude").floatValue = 0.75f;
        barrierMotionProperties.FindProperty("velocidade").floatValue = 0.7f;
        barrierMotionProperties.FindProperty("chancePulo").floatValue = 0.35f;
        barrierMotionProperties.FindProperty("alturaPulo").floatValue = 1.1f;
        barrierMotionProperties.FindProperty("duracaoPulo").floatValue = 0.5f;
        barrierMotionProperties.FindProperty("distanciaDeteccaoPulo").floatValue = 2.5f;
        barrierMotionProperties.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        WireGameManagerPart8();
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Faltas_VR: cobranças em posições aleatórias, power-ups de evolução, goleiro com mergulho e barreira móvel configurados para a parte 11.");
    }

    [MenuItem("Tools/Faltas VR/Resolve Common Problems Part 10")]
    public static void ResolveCommonProblemsPart10()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            if (scene.isDirty) throw new System.Exception("Salve a cena atual antes de corrigir os problemas comuns da parte 10.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        var ball = FindRoot(scene, "Bola");
        var barrier = FindRoot(scene, "Barreira");
        var goal = FindRoot(scene, "Gol");
        var keeper = FindRoot(scene, "Goleiro");
        var player = FindRoot(scene, "Player");
        if (ball == null || barrier == null || goal == null || keeper == null || player == null)
            throw new System.Exception("A cena precisa conter Bola, Barreira, Gol, Goleiro e Player.");

        if (ball.GetComponent<Rigidbody>() == null)
            throw new System.Exception("A Bola está sem Rigidbody; confira a configuração da parte 4 antes de continuar.");

        foreach (Transform capsule in barrier.transform)
            capsule.gameObject.tag = "Barreira";

        var trigger = FindChild(goal.transform, "GolTrigger");
        if (trigger == null) throw new System.Exception("GolTrigger não encontrado dentro de Gol.");
        trigger.gameObject.tag = "Gol";
        var triggerCollider = trigger.GetComponent<BoxCollider>();
        if (triggerCollider == null) triggerCollider = trigger.gameObject.AddComponent<BoxCollider>();
        triggerCollider.isTrigger = true;
        triggerCollider.size = new Vector3(7.2f, 2.3f, 1.4f);

        keeper.tag = "Goleiro";
        var keeperBody = keeper.GetComponent<Rigidbody>();
        if (keeperBody == null) throw new System.Exception("Goleiro está sem Rigidbody; confira a configuração da parte 4.");
        keeperBody.isKinematic = true;
        keeperBody.useGravity = false;
        if (keeper.GetComponent<VRGoleiro>() == null) keeper.AddComponent<VRGoleiro>();

        // A posição do Player fica 1,6 m acima do chão, como no guia da parte 4.
        player.transform.position = new Vector3(0f, 1.6f, -3f);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        WireGameManagerPart8();
        Debug.Log("Parte 10: Tags, GolTrigger, Rigidbody do goleiro e referências do jogo conferidos.");
    }

    [MenuItem("Tools/Faltas VR/Configure Android Build Part 9")]
    public static void ConfigureAndroidBuildPart9()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.optimizedFramePacing = false;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.forceInternetPermission = true;
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;

        Debug.Log("Faltas_VR: Scene List e opções Android da parte 9 configuradas para Faltas_VR.");
    }

    private static void CreateHudText(Transform camera, string name, Vector3 localPosition, float size, TMP_FontAsset font, string content)
    {
        var child = FindChild(camera, name);
        if (child == null)
        {
            child = new GameObject(name);
            child.transform.SetParent(camera, false);
        }

        child.transform.localPosition = localPosition;
        child.transform.localRotation = Quaternion.identity;
        child.transform.localScale = Vector3.one;
        var text = child.GetComponent<TextMeshPro>() ?? child.AddComponent<TextMeshPro>();
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.text = content;
    }

    private static GameObject CreateCollectionParticlePrefab()
    {
        const string path = "Assets/Prefabs/VFX_Coleta.prefab";
        var temp = new GameObject("VFX_Coleta");
        var system = temp.AddComponent<ParticleSystem>();
        var main = system.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = 0.6f;
        main.startSpeed = 3f;
        main.startSize = 0.15f;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = system.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });

        var prefab = PrefabUtility.SaveAsPrefabAsset(temp, path);
        Object.DestroyImmediate(temp);
        return prefab;
    }

    private static void CreatePowerUpPrefab(string name, TipoPowerUp type, Color color, GameObject particlePrefab)
    {
        var material = Material("Material_" + name, color);
        var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = name;
        orb.layer = LayerMask.NameToLayer("Interactive");
        orb.transform.localScale = Vector3.one * 0.5f;

        var collider = orb.GetComponent<SphereCollider>();
        collider.isTrigger = true;
        collider.radius = 1.2f;
        orb.GetComponent<Renderer>().sharedMaterial = material;

        var powerUp = orb.AddComponent<PowerUp>();
        powerUp.tipo = type;
        powerUp.particulas = particlePrefab;

        PrefabUtility.SaveAsPrefabAsset(orb, "Assets/Prefabs/" + name + ".prefab");
        Object.DestroyImmediate(orb);
    }

    private static void CreatePowerUpPoint(Transform parent, string name, Vector3 position)
    {
        var point = FindChild(parent, name);
        if (point == null)
        {
            point = new GameObject(name);
            point.transform.SetParent(parent, false);
        }
        point.transform.localPosition = position;
        point.transform.localRotation = Quaternion.identity;
        point.transform.localScale = Vector3.one;
    }

    private static void RemoverMalhasVisuaisAntigas(Transform raiz)
    {
        Renderer[] renderers = raiz.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].enabled = false;

        MeshFilter[] malhas = raiz.GetComponentsInChildren<MeshFilter>(true);
        for (int i = 0; i < malhas.Length; i++)
            malhas[i].sharedMesh = null;
    }

    private static void EnsureAssetFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", "Prefabs");
    }

    private static GameObject FindRoot(Scene scene, string name)
    {
        foreach (var root in scene.GetRootGameObjects()) if (root.name == name) return root;
        return null;
    }

    private static GameObject FindChild(Transform parent, string name)
    {
        foreach (Transform child in parent) if (child.name == name) return child.gameObject;
        return null;
    }

    private static GameObject GetOrCreateRoot(Scene scene, string name)
    {
        var existing = FindRoot(scene, name);
        if (existing != null) return existing;
        var created = new GameObject(name);
        SceneManager.MoveGameObjectToScene(created, scene);
        return created;
    }

    private static GameObject GetOrCreatePrimitive(Scene scene, string name, PrimitiveType type)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            Transform found = root.name == name ? root.transform : FindRecursive(root.transform, name);
            if (found != null) return found.gameObject;
        }
        var created = GameObject.CreatePrimitive(type);
        created.name = name;
        SceneManager.MoveGameObjectToScene(created, scene);
        return created;
    }

    private static GameObject GetOrCreatePrimitive(Transform parent, string name, PrimitiveType type)
    {
        var existing = FindChild(parent, name);
        if (existing != null) return existing;

        var created = GameObject.CreatePrimitive(type);
        created.name = name;
        created.transform.SetParent(parent, false);
        return created;
    }

    private static Transform FindRecursive(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            var nested = FindRecursive(child, name);
            if (nested != null) return nested;
        }
        return null;
    }

    private static void MakeCube(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var cube = FindChild(parent, name);
        if (cube == null) cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.SetParent(parent, false);
        cube.transform.localPosition = position;
        cube.transform.localScale = scale;
        cube.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Material Material(string name, Color color)
    {
        var path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder("Assets", "Materials");
    }
}


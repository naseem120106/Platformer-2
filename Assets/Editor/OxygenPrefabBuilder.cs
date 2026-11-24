using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Editor tool (menu: Tools > Oxygen > Create Oxygen Prefabs). Builds the three oxygen prefabs and the bubble
// material in one click, so nobody has to assemble them by hand. Prefabs that already exist are left alone,
// delete one first if you want it rebuilt from scratch.
public static class OxygenPrefabBuilder
{
    private const string PrefabFolder = "Assets/Prefabs";
    private const string BubbleMaterialPath = "Assets/materials/AirBubble.mat";

    [MenuItem("Tools/Oxygen/Create Oxygen Prefabs")]
    public static void Build()
    {
        Material bubbleMaterial = GetOrCreateBubbleMaterial();

        CreateIfMissing("AirBubble", () => BuildAirBubble(bubbleMaterial));
        CreateIfMissing("OxygenZone", BuildOxygenZone);
        CreateIfMissing("BubbleStream", BuildBubbleStream);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateIfMissing(string name, System.Func<GameObject> build)
    {
        string path = PrefabFolder + "/" + name + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
        {
            Debug.Log("Oxygen prefab " + name + " already exists, leaving it as it is.");
            return;
        }

        GameObject instance = build();
        PrefabUtility.SaveAsPrefabAsset(instance, path);
        Object.DestroyImmediate(instance);
        Debug.Log("Created " + path);
    }

    // translucent light blue (built-in render pipeline, Standard shader set to the Transparent mode)
    private static Material GetOrCreateBubbleMaterial()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(BubbleMaterialPath);
        if (material != null) return material;

        material = new Material(Shader.Find("Standard"));
        material.SetFloat("_Mode", 3f);
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = (int)RenderQueue.Transparent;
        material.color = new Color(0.65f, 0.92f, 1f, 0.45f);
        material.SetFloat("_Glossiness", 0.9f);
        AssetDatabase.CreateAsset(material, BubbleMaterialPath);
        return material;
    }

    // a sphere with a slightly bigger trigger so it is easy to swim into
    private static GameObject BuildAirBubble(Material material)
    {
        GameObject bubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bubble.name = "AirBubble";
        Object.DestroyImmediate(bubble.GetComponent<SphereCollider>());
        bubble.transform.localScale = Vector3.one * 0.7f;
        bubble.GetComponent<MeshRenderer>().sharedMaterial = material;

        SphereCollider trigger = bubble.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 1.3f;

        bubble.AddComponent<AirBubble>();
        return bubble;
    }

    // an empty trigger box, resize it (box size or object scale) to cover the broken-tank area of level 2
    private static GameObject BuildOxygenZone()
    {
        GameObject zone = new GameObject("OxygenZone");
        BoxCollider box = zone.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(30f, 15f, 30f);
        box.center = new Vector3(0f, 7.5f, 0f);

        zone.AddComponent<OxygenZone>();
        return zone;
    }

    // a trigger column plus a particle system of rising bubbles
    private static GameObject BuildBubbleStream()
    {
        GameObject stream = new GameObject("BubbleStream");
        BoxCollider box = stream.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(3f, 10f, 3f);
        box.center = new Vector3(0f, 5f, 0f);
        stream.AddComponent<BubbleStream>();

        GameObject particles = new GameObject("Bubbles");
        particles.transform.SetParent(stream.transform, false);
        particles.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f); // emit upwards
        ParticleSystem system = particles.AddComponent<ParticleSystem>();

        ParticleSystem.MainModule main = system.main;
        main.loop = true;
        main.startLifetime = 4f;
        main.startSpeed = 2.5f;                  // 4s x 2.5 = about the 10 unit height of the trigger
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
        main.startColor = new Color(0.7f, 0.95f, 1f, 0.7f);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 200;

        ParticleSystem.EmissionModule emission = system.emission;
        emission.rateOverTime = 25f;

        ParticleSystem.ShapeModule shape = system.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 0f;
        shape.radius = 1f;

        ParticleSystem.NoiseModule noise = system.noise;
        noise.enabled = true;
        noise.strength = 0.3f;                   // a little wobble so it looks like water

        ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
        fade.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.8f, 0.15f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;

        ParticleSystemRenderer particleRenderer = particles.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");

        return stream;
    }
}

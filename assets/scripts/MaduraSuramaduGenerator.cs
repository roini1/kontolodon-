using UnityEngine;

public class MaduraSuramaduGenerator : MonoBehaviour
{
    [Header("Konfigurasi Lintasan Suramadu")]
    public int roadSegments = 60;
    public float segmentLength = 25f;
    public float roadWidth = 18f;
    public Material asphaltMaterial;
    public Material neonCyanMaterial;
    public Material neonMagentaMaterial;

    [Header("Auto Spawn Player")]
    public bool spawnPlayerCar = true;

    private Transform trackParent;

    void Start()
    {
        SetupNightAtmosphere();
        BuildSuramaduBridge();
        if (spawnPlayerCar) SpawnPlayer();
    }

    private void SetupNightAtmosphere()
    {
        // Suasana malam khas NFS Underground
        Camera.main.backgroundColor = new Color(0.03f, 0.04f, 0.09f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.04f, 0.05f, 0.12f);
        RenderSettings.fogDensity = 0.0045f;
        RenderSettings.ambientLight = new Color(0.12f, 0.14f, 0.25f);
    }

    private void BuildSuramaduBridge()
    {
        trackParent = new GameObject("Suramadu_Track").transform;

        Material roadMat = asphaltMaterial != null ? asphaltMaterial : CreateSimpleMaterial(new Color(0.09f, 0.09f, 0.11f), false);
        Material railMat = CreateSimpleMaterial(new Color(0.25f, 0.25f, 0.3f), false);
        Material cyanMat = neonCyanMaterial != null ? neonCyanMaterial : CreateSimpleMaterial(Color.cyan, true);
        Material magentaMat = neonMagentaMaterial != null ? neonMagentaMaterial : CreateSimpleMaterial(Color.magenta, true);

        for (int i = 0; i < roadSegments; i++)
        {
            float zPos = i * segmentLength;

            // 1. Aspal Jalan
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = $"Road_{i}";
            road.transform.SetParent(trackParent);
            road.transform.position = new Vector3(0, 0, zPos);
            road.transform.localScale = new Vector3(roadWidth, 0.5f, segmentLength + 0.1f);
            road.GetComponent<Renderer>().material = roadMat;

            // 2. Pembatas Kiri & Kanan
            CreateBarrier(new Vector3(-roadWidth / 2f - 0.4f, 0.6f, zPos), segmentLength, railMat);
            CreateBarrier(new Vector3(roadWidth / 2f + 0.4f, 0.6f, zPos), segmentLength, railMat);

            // 3. Garis Marka Tengah Neon
            if (i % 2 == 0)
            {
                GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stripe.transform.SetParent(trackParent);
                stripe.transform.position = new Vector3(0, 0.27f, zPos);
                stripe.transform.localScale = new Vector3(0.35f, 0.05f, segmentLength * 0.55f);
                stripe.GetComponent<Renderer>().material = cyanMat;
                Destroy(stripe.GetComponent<Collider>());
            }

            // 4. Lampu Jalan & Pylon Ikonik Jembatan Suramadu setiap 4 segmen
            if (i % 4 == 0)
            {
                CreateStreetLight(new Vector3(-roadWidth / 2f - 0.5f, 0, zPos), cyanMat);
                CreateStreetLight(new Vector3(roadWidth / 2f + 0.5f, 0, zPos), magentaMat);
            }

            if (i == roadSegments / 3 || i == (roadSegments * 2) / 3)
            {
                CreateSuramaduPylon(zPos, railMat, cyanMat);
            }
        }
    }

    private void CreateBarrier(Vector3 pos, float length, Material mat)
    {
        GameObject barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barrier.transform.SetParent(trackParent);
        barrier.transform.position = pos;
        barrier.transform.localScale = new Vector3(0.8f, 1.2f, length);
        barrier.GetComponent<Renderer>().material = mat;
    }

    private void CreateStreetLight(Vector3 basePos, Material glowMat)
    {
        GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.transform.SetParent(trackParent);
        pole.transform.position = basePos + new Vector3(0, 4.5f, 0);
        pole.transform.localScale = new Vector3(0.25f, 4.5f, 0.25f);
        Destroy(pole.GetComponent<Collider>());

        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bulb.transform.SetParent(trackParent);
        bulb.transform.position = basePos + new Vector3(0, 9f, 0);
        bulb.transform.localScale = new Vector3(1.8f, 0.25f, 0.6f);
        bulb.GetComponent<Renderer>().material = glowMat;
        Destroy(bulb.GetComponent<Collider>());

        GameObject lightObj = new GameObject("NeonLight");
        lightObj.transform.SetParent(trackParent);
        lightObj.transform.position = basePos + new Vector3(0, 8.2f, 0);
        Light pointLight = lightObj.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.color = glowMat.color;
        pointLight.range = 24f;
        pointLight.intensity = 2.2f;
    }

    private void CreateSuramaduPylon(float zPos, Material concreteMat, Material glowMat)
    {
        // Dua tiang utama jembatan gantung
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject tower = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tower.transform.SetParent(trackParent);
            tower.transform.position = new Vector3(side * (roadWidth / 2f + 2.5f), 22f, zPos);
            tower.transform.localScale = new Vector3(2.8f, 46f, 3.2f);
            tower.GetComponent<Renderer>().material = concreteMat;
            Destroy(tower.GetComponent<Collider>());
        }

        // Palang atas jembatan dengan aksen neon
        GameObject crossBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crossBar.transform.SetParent(trackParent);
        crossBar.transform.position = new Vector3(0, 38f, zPos);
        crossBar.transform.localScale = new Vector3(roadWidth + 8f, 2.2f, 2.2f);
        crossBar.GetComponent<Renderer>().material = glowMat;
        Destroy(crossBar.GetComponent<Collider>());
    }

    private void SpawnPlayer()
    {
        GameObject car = new GameObject("PlayerCar_MSR");
        car.transform.position = new Vector3(0, 1.2f, 10f);

        // Bodi mobil
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.transform.SetParent(car.transform);
        body.transform.localPosition = Vector3.zero;
        body.transform.localScale = new Vector3(2.1f, 0.9f, 4.4f);
        body.GetComponent<Renderer>().material = CreateSimpleMaterial(Color.red, false);

        // Kabin atas
        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.transform.SetParent(car.transform);
        cabin.transform.localPosition = new Vector3(0, 0.65f, -0.25f);
        cabin.transform.localScale = new Vector3(1.8f, 0.6f, 2.2f);
        cabin.GetComponent<Renderer>().material = CreateSimpleMaterial(Color.black, false);
        Destroy(cabin.GetComponent<Collider>());

        // Lampu neon kolong mobil (Underglow)
        GameObject neonObj = new GameObject("UnderglowNeon");
        neonObj.transform.SetParent(car.transform);
        neonObj.transform.localPosition = new Vector3(0, -0.35f, 0);
        Light neonLight = neonObj.AddComponent<Light>();
        neonLight.type = LightType.Point;
        neonLight.color = Color.cyan;
        neonLight.range = 7f;
        neonLight.intensity = 3.5f;

        // Tambahkan komponen fisik & kontrol
        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.linearDamping = 0.2f;
        rb.angularDamping = 2.5f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        ArcadeCarController controller = car.AddComponent<ArcadeCarController>();
        CarCustomization custom = car.AddComponent<CarCustomization>();
        custom.carBodyRenderer = body.GetComponent<Renderer>();
        custom.underglowNeon = neonLight;
        custom.carController = controller;

        // Kamera mengikuti mobil dari belakang
        if (Camera.main != null)
        {
            Camera.main.transform.SetParent(car.transform);
            Camera.main.transform.localPosition = new Vector3(0, 3.6f, -8.5f);
            Camera.main.transform.localRotation = Quaternion.Euler(14f, 0f, 0f);
        }
    }

    private Material CreateSimpleMaterial(Color color, bool emissive)
    {
        Shader shader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit");
        Material mat = new Material(shader);
        mat.color = color;
        if (emissive && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 2.5f);
        }
        return mat;
    }
}

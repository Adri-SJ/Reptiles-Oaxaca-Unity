
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class MuseoGenerator : MonoBehaviour
{
    [Header("Modelos de los reptiles")]
    public GameObject iguana;
    public GameObject tortuga;
    public GameObject cocodrilo;

    private Transform museo;

    private Material madera;
    private Material piedra;
    private Material verde;
    private Material arena;
    private Material agua;
    private Material oscuro;
    private Material dorado;

    private Color crema = new Color(0.96f, 0.91f, 0.80f);

    [ContextMenu("Generar Museo")]
    public void GenerarMuseo()
    {
        Transform anterior = transform.Find("MuseoGenerado");

        if (anterior != null)
            DestroyImmediate(anterior.gameObject);

        museo = new GameObject("MuseoGenerado").transform;
        museo.SetParent(transform, false);

        CrearMateriales();
        CrearSala();
        CrearIluminacion();
        CrearExhibiciones();
        CrearControles();

#if UNITY_EDITOR
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif

        Debug.Log("Museo De la Selva al Mar generado.");
    }

    // =========================================
    // MATERIALES
    // =========================================

    Material CrearMaterial(string nombre, Color color)
    {
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Lit"
        );

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);

        material.name = nombre;
        material.color = color;

        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.15f);

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            string carpeta = "Assets/Materials";

            if (!AssetDatabase.IsValidFolder(carpeta))
                AssetDatabase.CreateFolder("Assets", "Materials");

            string ruta = carpeta + "/Museo_" + nombre + ".mat";

            Material existente =
                AssetDatabase.LoadAssetAtPath<Material>(ruta);

            if (existente != null)
            {
                DestroyImmediate(material);
                return existente;
            }

            AssetDatabase.CreateAsset(material, ruta);
        }
#endif

        return material;
    }

    void CrearMateriales()
    {
        madera = CrearMaterial(
            "Madera",
            new Color(0.42f, 0.29f, 0.17f)
        );

        piedra = CrearMaterial(
            "Piedra",
            new Color(0.32f, 0.36f, 0.33f)
        );

        verde = CrearMaterial(
            "Vegetacion",
            new Color(0.20f, 0.46f, 0.22f)
        );

        arena = CrearMaterial(
            "Arena",
            new Color(0.78f, 0.65f, 0.40f)
        );

        agua = CrearMaterial(
            "Agua",
            new Color(0.08f, 0.43f, 0.59f)
        );

        oscuro = CrearMaterial(
            "Fondo",
            new Color(0.05f, 0.17f, 0.16f)
        );

        dorado = CrearMaterial(
            "Dorado",
            new Color(0.81f, 0.65f, 0.35f)
        );
    }

    // =========================================
    // FUNCIONES DE GEOMETRÍA
    // =========================================

    GameObject CrearForma(
        PrimitiveType tipo,
        string nombre,
        Vector3 posicion,
        Vector3 escala,
        Material material,
        Transform padre
    )
    {
        GameObject objeto =
            GameObject.CreatePrimitive(tipo);

        objeto.name = nombre;

        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = escala;

        objeto.GetComponent<Renderer>().sharedMaterial =
            material;

        return objeto;
    }

    GameObject Cubo(
        string nombre,
        Vector3 posicion,
        Vector3 escala,
        Material material,
        Transform padre
    )
    {
        return CrearForma(
            PrimitiveType.Cube,
            nombre,
            posicion,
            escala,
            material,
            padre
        );
    }

    // =========================================
    // TEXTOS 3D
    // =========================================

    TextMesh Texto(
        string nombre,
        string contenido,
        Vector3 posicion,
        float tamano,
        Transform padre
    )
    {
        GameObject objeto = new GameObject(nombre);

        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = posicion;

        // Orientar el texto hacia el visitante.
        objeto.transform.localRotation = Quaternion.identity;

        TextMesh texto = objeto.AddComponent<TextMesh>();

        texto.text = contenido;
        texto.fontSize = 80;
        texto.characterSize = tamano;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;
        texto.color = crema;
        texto.fontStyle = FontStyle.Bold;

        return texto;
    }

    void Panel(
        string nombre,
        string contenido,
        Vector3 posicion,
        Vector3 dimensiones,
        float tamanoTexto,
        Transform padre
    )
    {
        GameObject panel = Cubo(
            nombre,
            posicion,
            dimensiones,
            oscuro,
            padre
        );

        Texto(
            nombre + "_Texto",
            contenido,
            posicion + new Vector3(
                0, 0, -dimensiones.z / 2f - 0.012f
            ),
            tamanoTexto,
            padre
        );
    }

    // =========================================
    // SALA PRINCIPAL
    // =========================================

    void CrearSala()
    {
        Transform sala = new GameObject("Sala").transform;

        sala.SetParent(museo, false);

        Material pared = CrearMaterial(
            "Pared",
            new Color(0.20f, 0.32f, 0.27f)
        );

        Cubo(
            "Piso",
            new Vector3(0, -0.12f, 3),
            new Vector3(10, 0.24f, 9),
            madera,
            sala
        );

        Cubo(
            "ParedFrontal",
            new Vector3(0, 2.3f, 7.5f),
            new Vector3(10, 4.6f, 0.2f),
            pared,
            sala
        );

        Cubo(
            "ParedIzquierda",
            new Vector3(-5, 2.3f, 3),
            new Vector3(0.2f, 4.6f, 9),
            pared,
            sala
        );

        Cubo(
            "ParedDerecha",
            new Vector3(5, 2.3f, 3),
            new Vector3(0.2f, 4.6f, 9),
            pared,
            sala
        );

        Cubo(
            "ParedPosterior",
            new Vector3(0, 2.3f, -1.5f),
            new Vector3(10, 4.6f, 0.2f),
            pared,
            sala
        );

        Cubo(
            "Techo",
            new Vector3(0, 4.6f, 3),
            new Vector3(10, 0.15f, 9),
            oscuro,
            sala
        );

        // Listones decorativos de madera.

        for (int i = 0; i < 25; i++)
        {
            Cubo(
                "Liston_" + i,
                new Vector3(
                    -4.8f + i * 0.4f,
                    2.3f,
                    7.32f
                ),
                new Vector3(0.09f, 4.6f, 0.1f),
                madera,
                sala
            );
        }

        // Vigas del techo.

        for (int i = 0; i < 4; i++)
        {
            Cubo(
                "Viga_" + i,
                new Vector3(
                    0, 4.43f, i * 2f
                ),
                new Vector3(9.8f, 0.22f, 0.2f),
                madera,
                sala
            );
        }

        Panel(
            "Titulo",
            "REPTILES DE OAXACA\nDe la selva al mar",
            new Vector3(0, 3.95f, 7.15f),
            new Vector3(7.5f, 0.85f, 0.12f),
            0.038f,
            sala
        );

        Panel(
            "Progreso",
            "0 / 3 ESPECIES EXPLORADAS",
            new Vector3(0, 3.10f, 7.1f),
            new Vector3(4, 0.48f, 0.12f),
            0.026f,
            sala
        );
    }

    // =========================================
    // ILUMINACIÓN
    // =========================================

    void CrearIluminacion()
    {
        Transform luces =
            new GameObject("IluminacionMuseo").transform;

        luces.SetParent(museo, false);

        float[] posiciones = { -2.7f, 0, 2.7f };

        foreach (float x in posiciones)
        {
            GameObject objeto = new GameObject("Foco");

            objeto.transform.SetParent(luces, false);

            objeto.transform.localPosition =
                new Vector3(x, 4.1f, 4.4f);

            objeto.transform.localRotation =
                Quaternion.Euler(90, 0, 0);

            Light luz = objeto.AddComponent<Light>();

            luz.type = LightType.Spot;
            luz.color = new Color(1f, 0.91f, 0.78f);
            luz.intensity = 3f;
            luz.range = 8f;
            luz.spotAngle = 80f;
            luz.shadows = LightShadows.None;

            Cubo(
                "Lampara",
                new Vector3(x, 4.35f, 4.4f),
                new Vector3(1.2f, 0.15f, 0.55f),
                dorado,
                luces
            );
        }
    }

    // =========================================
    // EXHIBICIONES
    // =========================================

    void CrearExhibiciones()
    {
        CrearExhibicion(
            "Iguana",
            "IGUANA VERDE",
            "Iguana iguana",
            "SELVA TROPICAL - HUATULCO",
            -2.7f,
            iguana,
            verde,
            0
        );

        CrearExhibicion(
            "Tortuga",
            "TORTUGA GOLFINA",
            "Lepidochelys olivacea",
            "OCÉANO PACÍFICO - LA ESCOBILLA",
            0,
            tortuga,
            agua,
            1
        );

        CrearExhibicion(
            "Cocodrilo",
            "COCODRILO AMERICANO",
            "Crocodylus acutus",
            "MANGLARES - CHACAHUA",
            2.7f,
            cocodrilo,
            arena,
            2
        );
    }

    void CrearExhibicion(
        string id,
        string nombre,
        string cientifico,
        string habitat,
        float x,
        GameObject modelo,
        Material superficie,
        int tipo
    )
    {
        Transform grupo =
            new GameObject("Exhibicion_" + id).transform;

        grupo.SetParent(museo, false);

        grupo.localPosition =
            new Vector3(x, 0, 4.5f);

        Cubo(
            "BasePiedra",
            new Vector3(0, 0.1f, 0),
            new Vector3(2.45f, 0.2f, 2),
            piedra,
            grupo
        );

        Cubo(
            "Pedestal",
            new Vector3(0, 0.5f, 0),
            new Vector3(2.3f, 0.65f, 1.85f),
            madera,
            grupo
        );

        Cubo(
            "Superficie",
            new Vector3(0, 0.9f, 0),
            new Vector3(2.45f, 0.15f, 2),
            superficie,
            grupo
        );

        Cubo(
            "Indicador",
            new Vector3(0, 0.81f, -0.96f),
            new Vector3(2.05f, 0.055f, 0.04f),
            piedra,
            grupo
        );

        // Decoración frontal del pedestal.

        for (int i = 0; i < 11; i++)
        {
            Cubo(
                "Madera_" + i,
                new Vector3(
                    -1f + i * 0.2f,
                    0.5f,
                    -0.94f
                ),
                new Vector3(0.035f, 0.62f, 0.04f),
                dorado,
                grupo
            );
        }

        Panel(
            "NombreEspecie",
            nombre + "\n" + cientifico,
            new Vector3(0, 2.15f, 0.8f),
            new Vector3(2.4f, 0.6f, 0.08f),
            0.022f,
            grupo
        );

        Panel(
            "Habitat",
            habitat,
            new Vector3(0, 0.5f, -0.99f),
            new Vector3(2.1f, 0.30f, 0.05f),
            0.016f,
            grupo
        );

        // Modelo importado desde Blender.

        if (modelo != null)
        {
            GameObject animal = Instantiate(
                modelo,
                grupo
            );

            animal.name = "Reptil";

            animal.transform.localPosition =
                Vector3.zero;

            animal.transform.localRotation =
                Quaternion.Euler(-90, 30, 0);

            AjustarModelo(animal, grupo);
        }
        else
        {
            Debug.LogWarning(
                "Falta asignar el modelo: " + nombre
            );
        }

        CrearHabitat(grupo, tipo);

        // Área que utilizaremos para seleccionar el animal.

        GameObject objetivo =
            new GameObject("Seleccion");

        objetivo.transform.SetParent(grupo, false);

        objetivo.transform.localPosition =
            new Vector3(0, 1.35f, 0);

        BoxCollider collider =
            objetivo.AddComponent<BoxCollider>();

        collider.size =
            new Vector3(2.4f, 0.85f, 1.9f);
    }

    // =========================================
    // AJUSTAR TAMAÑO DE LOS MODELOS
    // =========================================

    void AjustarModelo(
        GameObject animal,
        Transform padre
    )
    {
        Renderer[] renderers =
            animal.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return;

        Bounds limites = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
            limites.Encapsulate(renderer.bounds);

        float dimension = Mathf.Max(
            limites.size.x,
            limites.size.y,
            limites.size.z
        );

        if (dimension < 0.0001f)
            return;

        animal.transform.localScale *=
            1.8f / dimension;

        limites = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
            limites.Encapsulate(renderer.bounds);

        Vector3 destino = padre.TransformPoint(
            new Vector3(0, 0.99f, -0.15f)
        );

        Vector3 referencia = new Vector3(
            limites.center.x,
            limites.min.y,
            limites.center.z
        );

        animal.transform.position +=
            destino - referencia;
    }

    // =========================================
    // DECORACIÓN NATURAL
    // =========================================

    void CrearHabitat(Transform grupo, int tipo)
    {
        // Piedras decorativas.

        for (int i = 0; i < 6; i++)
        {
            float x = -0.95f + i * 0.36f;

            GameObject roca = CrearForma(
                PrimitiveType.Sphere,
                "Roca_" + i,
                new Vector3(x, 1.02f, 0.72f),
                new Vector3(0.23f, 0.16f, 0.22f),
                piedra,
                grupo
            );

            roca.transform.localRotation =
                Quaternion.Euler(20, i * 35, 10);
        }

        // Selva tropical de la iguana.

        if (tipo == 0)
        {
            CrearPalmera(
                new Vector3(-0.9f, 0.97f, 0.65f),
                0.85f,
                grupo
            );

            CrearPalmera(
                new Vector3(0.85f, 0.97f, 0.7f),
                0.70f,
                grupo
            );

            GameObject rama = CrearForma(
                PrimitiveType.Cylinder,
                "Rama",
                new Vector3(0, 1.05f, 0.6f),
                new Vector3(0.12f, 0.75f, 0.12f),
                madera,
                grupo
            );

            rama.transform.localRotation =
                Quaternion.Euler(0, 0, 90);
        }

        // Ambiente marino de la tortuga.

        if (tipo == 1)
        {
            Material coral = CrearMaterial(
                "Coral",
                new Color(0.8f, 0.33f, 0.23f)
            );

            Cubo(
                "FondoMarino",
                new Vector3(0, 1.0f, 0.70f),
                new Vector3(2.15f, 0.06f, 0.40f),
                arena,
                grupo
            );

            for (int i = 0; i < 5; i++)
            {
                CrearForma(
                    PrimitiveType.Cylinder,
                    "Coral_" + i,
                    new Vector3(
                        -0.8f + i * 0.4f,
                        1.15f,
                        0.7f
                    ),
                    new Vector3(
                        0.08f,
                        0.18f + i % 2 * 0.07f,
                        0.08f
                    ),
                    coral,
                    grupo
                );
            }
        }

        // Manglares del cocodrilo.

        if (tipo == 2)
        {
            Cubo(
                "Estanque",
                new Vector3(0, 0.99f, 0.35f),
                new Vector3(2.05f, 0.035f, 0.65f),
                agua,
                grupo
            );

            CrearPalmera(
                new Vector3(-0.9f, 0.97f, 0.7f),
                0.72f,
                grupo
            );

            for (int i = 0; i < 5; i++)
            {
                GameObject raiz = CrearForma(
                    PrimitiveType.Cylinder,
                    "Raiz_" + i,
                    new Vector3(
                        0.75f,
                        1.14f,
                        0.35f + i * 0.12f
                    ),
                    new Vector3(0.055f, 0.23f, 0.055f),
                    madera,
                    grupo
                );

                raiz.transform.localRotation =
                    Quaternion.Euler(
                        20,
                        i * 30,
                        -35
                    );
            }
        }
    }

    void CrearPalmera(
        Vector3 posicion,
        float altura,
        Transform padre
    )
    {
        Transform planta =
            new GameObject("PlantaTropical").transform;

        planta.SetParent(padre, false);
        planta.localPosition = posicion;

        CrearForma(
            PrimitiveType.Cylinder,
            "Tronco",
            new Vector3(0, altura / 2f, 0),
            new Vector3(0.08f, altura / 2f, 0.08f),
            madera,
            planta
        );

        for (int i = 0; i < 7; i++)
        {
            float angulo = i * Mathf.PI * 2f / 7f;

            GameObject hoja = CrearForma(
                PrimitiveType.Sphere,
                "Hoja_" + i,
                new Vector3(
                    Mathf.Cos(angulo) * 0.21f,
                    altura,
                    Mathf.Sin(angulo) * 0.21f
                ),
                new Vector3(0.55f, 0.045f, 0.15f),
                verde,
                planta
            );

            hoja.transform.localRotation =
                Quaternion.Euler(
                    0,
                    -angulo * Mathf.Rad2Deg,
                    -15
                );
        }
    }

    // =========================================
    // CONTROLES DEL VISITANTE
    // =========================================

    
void CrearControles()
{
    Transform controles =
        new GameObject("Controles").transform;

    controles.SetParent(museo, false);

    Cubo(
        "Consola",
        new Vector3(0, 0.25f, 2.1f),
        new Vector3(3.6f, 0.5f, 0.5f),
        madera,
        controles
    );

    Cubo(
        "SuperficieConsola",
        new Vector3(0, 0.53f, 2.1f),
        new Vector3(3.7f, 0.08f, 0.6f),
        dorado,
        controles
    );

    Panel(
        "BotonIniciar",
        "INICIAR",
        new Vector3(-1.2f, 0.72f, 1.85f),
        new Vector3(1.05f, 0.28f, 0.08f),
        0.013f,
        controles
    );

    Panel(
        "BotonReiniciar",
        "REINICIAR",
        new Vector3(0, 0.72f, 1.85f),
        new Vector3(1.05f, 0.28f, 0.08f),
        0.013f,
        controles
    );

    Panel(
        "BotonAudio",
        "SILENCIAR",
        new Vector3(1.2f, 0.72f, 1.85f),
        new Vector3(1.05f, 0.28f, 0.08f),
        0.013f,
        controles
    );
}

}


using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MuseoController : MonoBehaviour
{
    [Header("Audio ambiental")]
    public AudioClip ambiente;

    [Header("Narraciones")]
    public AudioClip audioIguana;
    public AudioClip audioTortuga;
    public AudioClip audioCocodrilo;
    public AudioClip audioFinal;

    [Header("Volumen")]
    [Range(0, 1)]
    public float volumenAmbiente = 0.18f;

    [Range(0, 1)]
    public float volumenNarracion = 0.85f;

    private Transform museo;
    private TextMesh progreso;
    private TextMesh textoAudio;
    private TextMesh textoInicio;

    private GameObject ficha;
    private TextMesh fichaTitulo;
    private TextMesh fichaCientifico;
    private TextMesh fichaDescripcion;

    private AudioSource fuenteAmbiente;
    private AudioSource fuenteNarracion;
    private AudioSource fuenteFinal;

    private AudioSource[] fuentesEspaciales;

    private Coroutine rutinaNarracion;

    private readonly HashSet<int> visitados =
        new HashSet<int>();

    private Renderer[] indicadores = new Renderer[3];

    private Color[] coloresOriginales = new Color[3];

    private bool iniciado = false;
    private bool silenciado = false;
    private bool finalReproducido = false;

    private int seleccionado = -1;

    private readonly string[] nombres =
    {
        "IGUANA VERDE",
        "TORTUGA GOLFINA",
        "COCODRILO AMERICANO"
    };

    private readonly string[] cientificos =
    {
        "Iguana iguana",
        "Lepidochelys olivacea",
        "Crocodylus acutus"
    };

    private readonly string[] descripciones =
    {
        "Habita las selvas tropicales de Huatulco.\n" +
        "Se alimenta de hojas, flores y frutos.\n" +
        "Es una excelente trepadora y nadadora.\n\n" +
        "Proteger las selvas ayuda a conservarla.",

        "Habita las aguas del océano Pacífico.\n" +
        "Anida en playas como La Escobilla.\n" +
        "Es conocida por sus arribadas masivas.\n\n" +
        "Mantener limpio el mar ayuda a protegerla.",

        "Habita los manglares y lagunas costeras.\n" +
        "Está presente en las lagunas de Chacahua.\n" +
        "Es un importante depredador acuático.\n\n" +
        "Respétalo y mantén una distancia segura."
    };

    private readonly Color[] coloresVisitados =
    {
        new Color(0.55f, 0.95f, 0.35f),
        new Color(0.25f, 0.85f, 1f),
        new Color(1f, 0.78f, 0.35f)
    };


    // =========================================
    // INICIALIZACIÓN
    // =========================================

    void Start()
    {
        museo = transform.Find("MuseoGenerado");

        if (museo == null)
        {
            Debug.LogError(
                "No se encontró MuseoGenerado. " +
                "Coloca MuseoController junto a MuseoGenerator."
            );

            enabled = false;
            return;
        }

        progreso = BuscarTexto("Progreso_Texto");

        textoAudio = BuscarTexto("BotonAudio_Texto");

        textoInicio = BuscarTexto("BotonIniciar_Texto");

        ConfigurarAudio();
        ConfigurarExhibiciones();
        ConfigurarBotones();
        CrearFicha();

        ActualizarProgreso();

        Debug.Log("Controlador del museo inicializado.");
    }


    // =========================================
    // BUSCAR OBJETOS GENERADOS
    // =========================================

    Transform Buscar(string nombre)
    {
        Transform[] objetos =
            museo.GetComponentsInChildren<Transform>(true);

        foreach (Transform objeto in objetos)
        {
            if (objeto.name == nombre)
                return objeto;
        }

        Debug.LogWarning(
            "No se encontró el objeto: " + nombre
        );

        return null;
    }

    TextMesh BuscarTexto(string nombre)
    {
        Transform objeto = Buscar(nombre);

        return objeto != null
            ? objeto.GetComponent<TextMesh>()
            : null;
    }


    // =========================================
    // CONFIGURACIÓN DE AUDIO
    // =========================================

    void ConfigurarAudio()
    {
        fuenteAmbiente = gameObject.AddComponent<AudioSource>();

        fuenteAmbiente.clip = ambiente;
        fuenteAmbiente.loop = true;
        fuenteAmbiente.playOnAwake = false;
        fuenteAmbiente.spatialBlend = 0;
        fuenteAmbiente.volume = volumenAmbiente;

        fuenteNarracion = gameObject.AddComponent<AudioSource>();

        fuenteNarracion.loop = false;
        fuenteNarracion.playOnAwake = false;
        fuenteNarracion.spatialBlend = 0;
        fuenteNarracion.volume = volumenNarracion;

        fuenteFinal = gameObject.AddComponent<AudioSource>();

        fuenteFinal.clip = audioFinal;
        fuenteFinal.loop = false;
        fuenteFinal.playOnAwake = false;
        fuenteFinal.spatialBlend = 0;
        fuenteFinal.volume = volumenNarracion;

        fuentesEspaciales = new AudioSource[3];
    }


    // =========================================
    // INTERACCIONES XR
    // =========================================

    void HacerInteractivo(
        GameObject objeto,
        Action accion
    )
    {
        Collider collider = objeto.GetComponent<Collider>();

        if (collider == null)
            collider = objeto.AddComponent<BoxCollider>();

        XRSimpleInteractable interactable =
            objeto.GetComponent<XRSimpleInteractable>();

        if (interactable == null)
        {
            interactable =
                objeto.AddComponent<XRSimpleInteractable>();
        }

        interactable.colliders.Clear();
        interactable.colliders.Add(collider);

        interactable.selectEntered.AddListener(
            args => accion.Invoke()
        );
    }


    // =========================================
    // CONFIGURAR EXHIBICIONES
    // =========================================

    void ConfigurarExhibiciones()
    {
        string[] grupos =
        {
            "Exhibicion_Iguana",
            "Exhibicion_Tortuga",
            "Exhibicion_Cocodrilo"
        };

        for (int i = 0; i < grupos.Length; i++)
        {
            int indice = i;

            Transform grupo = Buscar(grupos[i]);

            if (grupo == null)
                continue;

            Transform seleccion = grupo.Find("Seleccion");

            if (seleccion != null)
            {
                HacerInteractivo(
                    seleccion.gameObject,
                    () => Seleccionar(indice)
                );
            }

            Transform nombre = grupo.Find("NombreEspecie");

            if (nombre != null)
            {
                HacerInteractivo(
                    nombre.gameObject,
                    () => Seleccionar(indice)
                );
            }

            Transform habitat = grupo.Find("Habitat");

            if (habitat != null)
            {
                HacerInteractivo(
                    habitat.gameObject,
                    () => Seleccionar(indice)
                );
            }

            Transform indicador = grupo.Find("Indicador");

            if (indicador != null)
            {
                indicadores[i] =
                    indicador.GetComponent<Renderer>();

                coloresOriginales[i] =
                    indicadores[i].material.color;
            }

            // Fuente de audio espacial por exhibición.

            GameObject objetoAudio =
                new GameObject("AudioEspacial");

            objetoAudio.transform.SetParent(grupo, false);

            objetoAudio.transform.localPosition =
                new Vector3(0, 1.3f, 0);

            AudioSource fuente =
                objetoAudio.AddComponent<AudioSource>();

            fuente.playOnAwake = false;
            fuente.loop = false;

            fuente.spatialBlend = 1;

            fuente.minDistance = 2;
            fuente.maxDistance = 20;

            fuente.rolloffMode =
                AudioRolloffMode.Logarithmic;

            fuente.volume = 0.25f;

            fuentesEspaciales[i] = fuente;
        }
    }


    // =========================================
    // CONFIGURAR BOTONES
    // =========================================

    void ConfigurarBotones()
    {
        Transform inicio = Buscar("BotonIniciar");

        Transform reinicio = Buscar("BotonReiniciar");

        Transform audio = Buscar("BotonAudio");

        if (inicio != null)
        {
            HacerInteractivo(
                inicio.gameObject,
                IniciarExperiencia
            );
        }

        if (reinicio != null)
        {
            HacerInteractivo(
                reinicio.gameObject,
                Reiniciar
            );
        }

        if (audio != null)
        {
            HacerInteractivo(
                audio.gameObject,
                CambiarSilencio
            );
        }
    }


    // =========================================
    // CREAR FICHA INFORMATIVA
    // =========================================

    void CrearFicha()
    {
        ficha = new GameObject("FichaInformativa");

        ficha.transform.SetParent(museo, false);

        ficha.transform.localPosition =
            new Vector3(0, 1.45f, 2.8f);

        GameObject fondo =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        fondo.name = "FondoFicha";

        fondo.transform.SetParent(ficha.transform, false);

        fondo.transform.localScale =
            new Vector3(2.9f, 1.15f, 0.06f);

        Collider collider = fondo.GetComponent<Collider>();

        if (collider != null)
            Destroy(collider);

        Shader shader = Shader.Find(
            "Universal Render Pipeline/Lit"
        );

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);

        material.color =
            new Color(0.045f, 0.15f, 0.13f);

        fondo.GetComponent<Renderer>().material = material;

        fichaTitulo = CrearTexto(
            "TituloFicha",
            "",
            new Vector3(0, 0.40f, -0.045f),
            0.025f,
            ficha.transform
        );

        fichaCientifico = CrearTexto(
            "CientificoFicha",
            "",
            new Vector3(0, 0.23f, -0.045f),
            0.018f,
            ficha.transform
        );

        fichaDescripcion = CrearTexto(
            "DescripcionFicha",
            "",
            new Vector3(0, -0.15f, -0.045f),
            0.014f,
            ficha.transform
        );

        fichaDescripcion.fontStyle = FontStyle.Normal;

        fichaCientifico.color =
            new Color(0.65f, 0.9f, 0.7f);

        ficha.SetActive(false);
    }

    TextMesh CrearTexto(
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

        TextMesh texto = objeto.AddComponent<TextMesh>();

        texto.text = contenido;
        texto.fontSize = 80;
        texto.characterSize = tamano;

        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;

        texto.color =
            new Color(0.96f, 0.93f, 0.84f);

        texto.fontStyle = FontStyle.Bold;

        return texto;
    }


    // =========================================
    // INICIAR EXPERIENCIA
    // =========================================

    public void IniciarExperiencia()
    {
        if (iniciado)
            return;

        iniciado = true;

        if (textoInicio != null)
            textoInicio.text = "INICIADO";

        if (!silenciado && ambiente != null)
            fuenteAmbiente.Play();

        ActualizarProgreso();
    }


    // =========================================
    // SELECCIONAR REPTIL
    // =========================================

    public void Seleccionar(int indice)
    {
        if (!iniciado)
            IniciarExperiencia();

        if (indice < 0 || indice >= nombres.Length)
            return;

        // Seleccionar el mismo reptil oculta la ficha.

        if (seleccionado == indice)
        {
            seleccionado = -1;

            ficha.SetActive(false);

            DetenerNarraciones();

            return;
        }

        seleccionado = indice;

        visitados.Add(indice);

        // Cambio visual de la exhibición.

        if (indicadores[indice] != null)
        {
            Material material =
                indicadores[indice].material;

            material.color = coloresVisitados[indice];

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");

                material.SetColor(
                    "_EmissionColor",
                    coloresVisitados[indice] * 0.4f
                );
            }
        }

        // Mostrar información.

        fichaTitulo.text = nombres[indice];

        fichaCientifico.text = cientificos[indice];

        fichaDescripcion.text = descripciones[indice];

        ficha.SetActive(true);

        ActualizarProgreso();

        ReproducirNarracion(indice);

        ReproducirEfectoEspacial(indice);
    }


    // =========================================
    // NARRACIONES
    // =========================================

    AudioClip ObtenerNarracion(int indice)
    {
        switch (indice)
        {
            case 0:
                return audioIguana;

            case 1:
                return audioTortuga;

            case 2:
                return audioCocodrilo;

            default:
                return null;
        }
    }

    void ReproducirNarracion(int indice)
    {
        DetenerNarraciones();

        if (silenciado)
            return;

        AudioClip clip = ObtenerNarracion(indice);

        if (clip == null)
        {
            Debug.LogWarning(
                "No hay narración asignada para " +
                nombres[indice]
            );

            return;
        }

        fuenteNarracion.clip = clip;

        fuenteAmbiente.volume =
            volumenAmbiente * 0.30f;

        fuenteNarracion.Play();

        rutinaNarracion = StartCoroutine(
            EsperarNarracion()
        );
    }

    IEnumerator EsperarNarracion()
    {
        yield return null;

        while (fuenteNarracion.isPlaying)
        {
            yield return null;
        }

        rutinaNarracion = null;

        fuenteAmbiente.volume = volumenAmbiente;

        // El mensaje final solo se reproduce
        // después de terminar la narración.

        if (
            visitados.Count == 3 &&
            !finalReproducido &&
            !silenciado
        )
        {
            ReproducirFinal();
        }
    }

    void DetenerNarraciones()
    {
        if (rutinaNarracion != null)
        {
            StopCoroutine(rutinaNarracion);

            rutinaNarracion = null;
        }

        fuenteNarracion.Stop();

        fuenteFinal.Stop();

        fuenteAmbiente.volume = volumenAmbiente;
    }


    // =========================================
    // SONIDO ESPACIAL
    // =========================================

    AudioClip efectoEspacial;

    void ReproducirEfectoEspacial(int indice)
    {
        if (silenciado)
            return;

        AudioSource fuente = fuentesEspaciales[indice];

        if (fuente == null)
            return;

        // Efecto breve generado por código.

        if (efectoEspacial == null)
        {
            int frecuenciaMuestreo = 44100;

            float duracion = 0.25f;

            int muestras =
                Mathf.RoundToInt(
                    frecuenciaMuestreo * duracion
                );

            float[] datos = new float[muestras];

            for (int i = 0; i < muestras; i++)
            {
                float tiempo =
                    (float)i / frecuenciaMuestreo;

                float envolvente =
                    Mathf.Sin(
                        Mathf.PI * tiempo / duracion
                    );

                datos[i] = Mathf.Sin(
                    2 * Mathf.PI * 600 * tiempo
                ) * envolvente * 0.35f;
            }

            efectoEspacial = AudioClip.Create(
                "EfectoSeleccion",
                muestras,
                1,
                frecuenciaMuestreo,
                false
            );

            efectoEspacial.SetData(datos, 0);
        }

        fuente.PlayOneShot(efectoEspacial);
    }


    // =========================================
    // MENSAJE FINAL
    // =========================================

    void ReproducirFinal()
    {
        if (audioFinal == null)
            return;

        if (finalReproducido || silenciado)
            return;

        finalReproducido = true;

        fuenteFinal.clip = audioFinal;

        fuenteFinal.Play();
    }


    // =========================================
    // CONTADOR
    // =========================================

    void ActualizarProgreso()
    {
        if (progreso == null)
            return;

        if (!iniciado)
        {
            progreso.text =
                "BIENVENIDO\n" +
                "Apunta y selecciona con el gatillo";

            return;
        }

        if (visitados.Count == 3)
        {
            progreso.text =
                "RECORRIDO COMPLETADO\n" +
                "Conocer es proteger";

            progreso.color =
                new Color(0.65f, 1f, 0.65f);
        }
        else
        {
            progreso.text =
                visitados.Count +
                " / 3 ESPECIES EXPLORADAS";

            progreso.color =
                new Color(0.96f, 0.93f, 0.84f);
        }
    }


    // =========================================
    // SILENCIAR
    // =========================================

    public void CambiarSilencio()
    {
        silenciado = !silenciado;

        if (silenciado)
        {
            DetenerNarraciones();

            fuenteAmbiente.Pause();

            foreach (AudioSource fuente in fuentesEspaciales)
            {
                if (fuente != null)
                    fuente.Stop();
            }
        }
        else
        {
            if (iniciado && ambiente != null)
            {
                fuenteAmbiente.UnPause();

                if (!fuenteAmbiente.isPlaying)
                    fuenteAmbiente.Play();
            }

            if (seleccionado >= 0)
                ReproducirNarracion(seleccionado);
        }

        if (textoAudio != null)
        {
            textoAudio.text =
                silenciado
                    ? "ACTIVAR AUDIO"
                    : "SILENCIAR";
        }
    }


    // =========================================
    // REINICIAR EXPERIENCIA
    // =========================================

    public void Reiniciar()
    {
        DetenerNarraciones();

        foreach (AudioSource fuente in fuentesEspaciales)
        {
            if (fuente != null)
                fuente.Stop();
        }

        visitados.Clear();

        seleccionado = -1;

        finalReproducido = false;

        ficha.SetActive(false);

        for (int i = 0; i < indicadores.Length; i++)
        {
            if (indicadores[i] == null)
                continue;

            Material material = indicadores[i].material;

            material.color = coloresOriginales[i];

            material.DisableKeyword("_EMISSION");
        }

        ActualizarProgreso();
    }
}

# Reptiles de Oaxaca: De la selva al mar

Micromuseo inmersivo educativo desarrollado para la materia de Realidad Virtual y Aumentada de la Universidad Anáhuac Oaxaca.

**Autor:** Carlos Adrian Salvador Jiménez  
**Plataforma:** Unity + OpenXR  
**Dispositivo objetivo:** Meta Quest 2

## Objetivo

Dar a conocer la biodiversidad de la costa de Oaxaca mediante una experiencia inmersiva que promueve el respeto y la conservación de los reptiles y sus hábitats.

## Exhibiciones

| Especie | Nombre científico | Región representada |
| --- | --- | --- |
| Iguana verde | *Iguana iguana* | Selvas de Huatulco |
| Tortuga golfina | *Lepidochelys olivacea* | Playa La Escobilla |
| Cocodrilo americano | *Crocodylus acutus* | Lagunas de Chacahua |

Cada exhibición contiene un modelo 3D, elementos representativos del hábitat, una ficha informativa, narración y retroalimentación visual y sonora.

## Controles y recorrido

- Apuntar con el controlador XR y presionar el gatillo para seleccionar.
- Utilizar el botón Iniciar o seleccionar una exhibición para comenzar.
- Seleccionar los reptiles para consultar información y escuchar sus narraciones.
- Seleccionar nuevamente la misma especie para ocultar la ficha.
- Explorar las tres especies para completar el contador y escuchar el mensaje final al terminar la narración.
- Utilizar los botones Reiniciar y Silenciar para controlar la experiencia.

Duración prevista: 2–3 minutos.

## Tecnologías

- Unity 6000.6.11f1.
- C#.
- OpenXR 1.18.0.
- Unity OpenXR: Meta 2.6.1.
- XR Interaction Toolkit 3.6.1.
- Universal Render Pipeline 17.6.0.
- Blender y Python para los modelos FBX.
- Android ARM64 (APK para Meta Quest).

## Estructura del proyecto

```text
Assets/
  Audio/          Audios ambientales y narraciones
  Materials/      Materiales del museo
  Models/         Tres modelos FBX
  Scenes/         MuseoSelvaAlMar.unity
  Scripts/
    MuseoGenerator.cs
    MuseoController.cs
Packages/         Dependencias de Unity
ProjectSettings/  Configuración del proyecto
```

## Abrir y compilar

1. Clonar este repositorio.
2. Instalar Unity 6000.6.11f1 con Android Build Support, Android SDK & NDK Tools y OpenJDK.
3. Agregar el directorio del repositorio como proyecto en Unity Hub.
4. Abrir `Assets/Scenes/MuseoSelvaAlMar.unity`.
5. En File > Build Profiles, seleccionar Meta Quest y comprobar que la escena del museo esté habilitada.
6. Compilar mediante Build.

El proyecto utiliza OpenXR con los controladores Oculus Touch. La configuración y dependencias se incluyen en el repositorio.

## Descarga e instalación del APK

[Consultar GitHub Releases](https://github.com/Adri-SJ/Reptiles-Oaxaca-Unity/releases)

Una vez publicado el APK en Releases, descargarlo e instalarlo en Meta Quest mediante Meta Quest Developer Hub o ADB, con el modo desarrollador habilitado y la depuración USB autorizada.

```bash
adb devices
adb install -r DeLaSelvaAlMar.apk
```

Abrir la aplicación desde la biblioteca del visor (fuentes desconocidas, si corresponde). Ajustar el nombre del archivo en el comando si es necesario.

## Implementación técnica

- **MuseoGenerator:** genera la geometría, materiales, iluminación, exhibiciones y controles del escenario.
- **MuseoController:** configura XRSimpleInteractable, fichas informativas, indicadores de visita y el contador de especies únicas mediante HashSet.
- **Audio:** ambiente y narraciones mediante AudioSource, efecto de selección tridimensional por exhibición y mensaje final después de la última narración mediante una corrutina.

## Problemas y soluciones

La primera instalación presentó errores de compilación de dependencias en macOS. Se reconstruyó el proyecto en Windows utilizando Unity 6000.6.11f1, conservando los modelos, audios y scripts. Se realizó una compilación de prueba antes de integrar el museo y posteriormente se generó el APK definitivo.

## Créditos y uso de IA

- ChatGPT: asistencia en programación C#, generación de scripts de modelado y redacción de narraciones.
- ElevenLabs: generación de recursos sonoros.
- Blender: modelado y exportación FBX.
- Unity y sus paquetes XR: motor y herramientas de interacción.

Ejemplo representativo de instrucción de IA: generar mediante Python en Blender un modelo low-poly de un reptil para una exhibición inmersiva. Los modelos y scripts fueron integrados y ajustados durante el desarrollo.

## Validación

APK definitivo generado correctamente. La instalación, interacción y reproducción de audio en el visor físico están pendientes de documentar.

## Versión complementaria WebXR

[Reptiles de Oaxaca: Entre montañas y valles](https://github.com/Adri-SJ/Reptiles-Oaxaca) — [Experiencia en línea](https://reptiles-oaxaca.vercel.app).

Proyecto académico con fines educativos.

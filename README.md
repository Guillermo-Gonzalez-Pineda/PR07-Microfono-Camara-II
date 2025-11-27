# 🖥️ Interfaces Multimodales Unity3D: Cámara y Micrófono

> Este proyecto implementa la captura y reproducción de datos multimodales (audio y video) utilizando la librería `UnityEngine` en dos escenas distintas, demostrando la integración de la cámara y el micrófono del dispositivo.

-----

## 🛡️ Escena 1 (Sonido al Colisionar con Escudos)

### Descripción breve

Esta escena ejemplifica el uso de la física de Unity para activar una respuesta sonora. El jugador (representado por un cubo) debe recoger objetos (`Escudos`). Al entrar en contacto con el objetivo, se reproduce un clip de audio (sonido de katana) que se encuentra asociado al propio jugador.

### Conceptos clave

  * Uso del componente **`AudioSource`** en el objeto que emite el sonido.
  * Detección de colisiones mediante **`OnTriggerEnter()`** y **Tags**.
  * Reproducción de un **`AudioClip`** previamente cargado.

---

**Enlace a Código (Script: `ShieldCollisionSound.cs`)**
[Script ShieldCollisionSound](./ShieldCollisionSound.cs)

**Video**
[Video ShieldCollisionSound](Videos/ShieldCollisionSound.mp4)

-----

## 🎥 Escena 2 (Televisión con todas las funcionalidades)

### Descripción Breve

Esta escena centraliza la funcionalidad del micrófono y la cámara, cumpliendo con los requisitos de la práctica para crear una grabadora de notas de voz y una pantalla interactiva con webcam.

### Funcionalidades de Audio (Micrófono: `Recorder.cs`)

Se implementa una **grabadora de notas de voz** que evita el efecto de acople (feedback), cambiando la lógica de "megáfono" a "walkie-talkie":

  * **Mantener Pulsado `R`:** Detiene la grabación y comienza la reproducción del audio capturado.
  * **Soltar `R`:** Detiene la reproducción y comienza una nueva grabación.

**Enlace a Código (`Recorder.cs`):**
[Script Recorder](./Recorder.cs)

### Funcionalidades de Vídeo (Cámara: `TV.cs`)

Se utiliza un objeto **Quad** ('Pantalla') superpuesto al modelo 3D de una TV para proyectar la imagen de la webcam del dispositivo mediante la clase **`WebCamTexture`**.

  * **Pulsar `S`:** Enciende la cámara (`WebCamTexture.Play()`) y asigna la textura al material de la pantalla. Muestra el nombre de la cámara en consola.
  * **Pulsar `P`:** Detiene la cámara (`WebCamTexture.Stop()`).
  * **Pulsar `X`:** Captura el fotograma actual, lo convierte a formato **PNG** y lo guarda en la carpeta de datos persistentes del juego (`Application.persistentDataPath`).

**Enlace a Código (`TV.cs`):**
[Script TV](./TV.cs)

**Video**
[Video TV Functionality](Videos/Video-OldTV.mp4)
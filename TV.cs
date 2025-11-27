using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO; // <--- IMPRESCINDIBLE PARA GUARDAR ARCHIVOS

public class TV : MonoBehaviour
{
    private Material tvMaterial;
    WebCamTexture webcamTexture; 
    int captureCounter = 1; 

    // Guardaremos las fotos en una carpeta persistente
    string savePath;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();
        tvMaterial = renderer.material;
        webcamTexture = new WebCamTexture();

        // Preparamos la ruta de guardado
        savePath = Application.persistentDataPath + "/captura_";
    }

    void Update()
    {
        // 'S': START
        if (Input.GetKeyDown("s")) 
        {
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
            Debug.Log("Cámara encendida: " + webcamTexture.deviceName);
        }

        // 'P': PAUSE/STOP
        if (Input.GetKeyDown("p"))
        {
            webcamTexture.Stop();
            Debug.Log("Cámara detenida.");
        }

        // 'X': FOTO (SNAPSHOT) - Nuevo Requisito
        if (Input.GetKeyDown("x"))
        {
            if (webcamTexture.isPlaying)
            {
                // 1. Crear una textura temporal del tamaño exacto de la cámara
                Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
                
                // 2. Copiar los píxeles que ve la cámara en ese instante
                snapshot.SetPixels(webcamTexture.GetPixels());
                snapshot.Apply();

                // 3. Convertir a formato PNG (bytes)
                byte[] bytes = snapshot.EncodeToPNG();

                // 4. Guardar en el disco duro
                string fullPath = savePath + captureCounter.ToString() + ".png";
                File.WriteAllBytes(fullPath, bytes);

                Debug.Log("¡Foto guardada en: " + fullPath);
                
                // Aumentar contador para que la siguiente no sobrescriba la anterior
                captureCounter++;
            }
            else
            {
                Debug.LogWarning("Enciende la cámara primero (S) para hacer la foto.");
            }
        }
    }
}
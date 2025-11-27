using UnityEngine;

public class Recorder : MonoBehaviour
{
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        // El micrófono empieza a grabar en el "búfer" (memoria) nada más empezar el juego.
        // Esto NO se escucha todavía, solo se guarda en memoria.
        audioSource.clip = Microphone.Start(null, true, 10, 44100);
        audioSource.loop = true;
    }

    void Update()
    {
        // 1. Al PRESIONAR la tecla R (GetKeyDown) -> Encendemos el altavoz
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            if (Microphone.IsRecording(null))
            {
                Microphone.End(null);
                audioSource.Play();
                Debug.Log("Escuchando micrófono...");
            }
            else
            {
                Debug.Log("El micro no está listo aún.");
            }
        }

        // 2. Al SOLTAR la tecla R (GetKeyUp) -> Apagamos el altavoz
        if (Input.GetKeyUp(KeyCode.R))
        {
            audioSource.clip = Microphone.Start(null, false, 10, 44100);
            audioSource.Stop();
            Debug.Log("Silenciado.");
        }
    }
}
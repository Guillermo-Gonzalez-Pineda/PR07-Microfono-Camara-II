using UnityEngine;

/// <summary>
/// Script para reproducir un sonido cuando el jugador colisiona con un escudo.
/// Debe estar en el objeto del jugador (cubo).
/// </summary>
public class ShieldCollisionSound : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    
    [Header("Configuración opcional")]
    [Tooltip("Si está marcado, busca el AudioSource automáticamente")]
    [SerializeField] private bool autoFindAudioSource = true;

    private void Awake()
    {
        // Si no asignaste el AudioSource en el Inspector, lo busca automáticamente
        if (audioSource == null && autoFindAudioSource)
        {
            audioSource = GetComponent<AudioSource>();
            
            if (audioSource == null)
            {
                Debug.LogWarning("ShieldCollisionSound: No se encontró AudioSource. Añade uno al objeto del jugador.");
            }
        }
    }

    /// <summary>
    /// Se ejecuta cuando el jugador colisiona con algo.
    /// Usa OnCollisionEnter porque los escudos usan Colliders normales (no Triggers).
    /// </summary>
    private void OnCollisionEnter(Collision collision)
    {
        // Comprueba si lo que tocamos tiene el tag "Shield"
        if (collision.gameObject.CompareTag("Shield"))
        {
            // Reproduce el sonido si tenemos un AudioSource
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }
    }
}

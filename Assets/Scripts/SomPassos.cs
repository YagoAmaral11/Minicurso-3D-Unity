using UnityEngine;

public class SomPassos : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] sonsPassos;
    [SerializeField] private float pitchMinimo = 0.9f;
    [SerializeField] private float pitchMaximo = 1.1f;

    // Método público que será chamado pela animação ou pelo timer
    public void TocarSomPasso()
    {
        if (sonsPassos == null || sonsPassos.Length == 0 || audioSource == null)
            return;

        int indice = Random.Range(0, sonsPassos.Length);
        audioSource.pitch = Random.Range(pitchMinimo, pitchMaximo);
        audioSource.PlayOneShot(sonsPassos[indice]);
    }
}
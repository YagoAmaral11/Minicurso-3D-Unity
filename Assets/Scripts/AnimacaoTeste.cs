using UnityEngine;

public class AnimacaoTeste : MonoBehaviour
{
    [SerializeField] private float velocidadeGiro;
    [SerializeField] private float velocidadeVertical;
    [SerializeField] private float alturaAnimacao;
    Vector3 rot;
    private Vector3 posInicial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        rot.Set(0, velocidadeGiro, 0);
        transform.Rotate(rot * Time.deltaTime);        
        transform.position = posInicial + Vector3.up * alturaAnimacao * Mathf.Sin(2 * Mathf.PI * velocidadeVertical * Time.realtimeSinceStartup);        
    }
}

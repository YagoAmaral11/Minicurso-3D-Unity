using UnityEngine;

public class ScriptTeste : MonoBehaviour
{

    private void Awake()
    {
        // Chamado assim que a Scene carrega
    }

    private void Start()
    {
        // Chamado após o Awake, se esse Componente e GameObject estiverem habilitados
    }
    
    private void Update()
    {
        // Chamado a cada frame
    }

    private void FixedUpdate()
    {
        // Chamado em uma taxa constante, por padrão 50 vezes por segundo.
    }

    private void LateUpdate()
    {
        // Chamado a cada frame, depois de Update
    }
}

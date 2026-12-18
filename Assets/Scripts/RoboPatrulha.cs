using System.Collections;
using UnityEngine;

public class RoboPatrulha : MonoBehaviour
{
    [Header("Percurso e Velocidade")]
    [SerializeField] Transform[] pontosPatrulha;
    [SerializeField] float velocidade = 3.5f;
    [SerializeField] float tempoPausaInicial = 2f;
    [SerializeField] float tempoPausaPorPonto = 1.5f;
    [SerializeField] AudioSource audioRobo;
    [SerializeField] AudioClip somColisao;

    private int indiceAtual = 0;

    void Start()
    {
        if (pontosPatrulha.Length > 0)
        {
            // Inicia a Coroutine que gere o movimento e as pauas do robô
            StartCoroutine(Patrulhar());
        }
    }

    IEnumerator Patrulhar()
    {
        // Começa parado durante alguns segundos
        yield return new WaitForSeconds(tempoPausaInicial);

        while (true)
        {
            Transform alvo = pontosPatrulha[indiceAtual];

            while (Vector3.Distance(transform.position, alvo.position) > 0.1f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    alvo.position,
                    velocidade * Time.deltaTime
                );

                Vector3 direcao = alvo.position - transform.position;
                if (direcao != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(direcao);
                }

                yield return null;
            }

            yield return new WaitForSeconds(tempoPausaPorPonto);

            indiceAtual = (indiceAtual + 1) % pontosPatrulha.Length;
        }
    }

    private float tempoUltimaColisao = -2f;

    private void OnTriggerEnter(Collider other)
    {
        // Só deixa perder 1 peça de cada vez (intervalos entre colisões)
        if (other.CompareTag("Player") && Time.time > tempoUltimaColisao + 1.5f)
        {
            tempoUltimaColisao = Time.time;

            if (audioRobo != null && somColisao != null)
            {
                audioRobo.PlayOneShot(somColisao);
            }

            GameManager manager = FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                manager.PerderObjeto(other.transform.position);
            }
        }
    }
}
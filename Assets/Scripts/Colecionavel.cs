using System.Collections;
using UnityEngine;

public class Colecionavel : MonoBehaviour
{
    public string tipoObjeto = "Componente";
    [SerializeField] int valorPontos = 10;
    [SerializeField] float velocidadeRotacao = 90f;

    private bool podeApanhar = true;

    void Update()
    {
        transform.Rotate(0f, velocidadeRotacao * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (podeApanhar && other.CompareTag("Player"))
        {
            GameManager manager = FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                manager.RecolherObjeto(valorPontos, gameObject);
            }

            gameObject.SetActive(false);
        }
    }

    public void LancarNoChao()
    {
        valorPontos = 0;
        StartCoroutine(RotinaQuedaComFisica());
    }

    IEnumerator RotinaQuedaComFisica()
    {
        podeApanhar = false;

        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = false;

        GameObject jogador = GameObject.FindGameObjectWithTag("Player");
        Collider colJogador = (jogador != null) ? jogador.GetComponent<Collider>() : null;
        if (col != null && colJogador != null)
        {
            Physics.IgnoreCollision(col, colJogador, true);
        }

        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.freezeRotation = true;
        Vector3 direcaoAleatoria = new Vector3(Random.Range(-1f, 1f), 1.2f, Random.Range(-1f, 1f)).normalized;
        rb.AddForce(direcaoAleatoria * 2.5f, ForceMode.Impulse);

        yield return new WaitForSeconds(0.7f);

        Destroy(rb);
        transform.rotation = Quaternion.identity;
        transform.position += Vector3.up * 0.15f;

        if (col != null && colJogador != null)
        {
            Physics.IgnoreCollision(col, colJogador, false);
        }

        if (col != null) col.isTrigger = true;
        podeApanhar = true;
    }
}
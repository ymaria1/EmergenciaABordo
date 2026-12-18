using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Interface (UI)")]
    [SerializeField] TextMeshProUGUI objetosText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] GameObject textoObjetivo;

    [Header("Áudio")]
    [SerializeField] AudioClip collectSound;
    [SerializeField] AudioSource audioPlayer;

    public int objetosRecolhidos = 0;
    public int totalObjetos = 5;
    public int score = 0;

    // Guarda os objetos que o jogador já apanhou
    private List<GameObject> inventario = new List<GameObject>();

    void Start()
    {
        AtualizarUI();
        StartCoroutine(MostrarObjetivoInicial());
    }

    public void RecolherObjeto(int pontos, GameObject objetoRecolhido)
    {
        objetosRecolhidos++;
        score += pontos;
        inventario.Add(objetoRecolhido);
        AtualizarUI();
        TocarSomColeta();
    }

    public void PerderObjeto(Vector3 posicaoQueda)
    {
        PortaController porta = FindFirstObjectByType<PortaController>();
        if (porta != null && porta.portaAberta) return;

        // Se não tiver objetos, não perde nada nem mexe na pontuação
        if (objetosRecolhidos <= 0 || inventario.Count == 0) return;

        // Retira o último objeto apanhado
        int ultimoIndice = inventario.Count - 1;
        GameObject pecaCaida = inventario[ultimoIndice];
        inventario.RemoveAt(ultimoIndice);

        objetosRecolhidos--;
        score = Mathf.Max(0, score - 5);
        AtualizarUI();

        if (pecaCaida != null)
        {
            pecaCaida.transform.position = posicaoQueda + Vector3.up * 1.2f;
            pecaCaida.transform.rotation = Quaternion.identity;
            pecaCaida.SetActive(true);

            Colecionavel scriptPeca = pecaCaida.GetComponent<Colecionavel>();
            if (scriptPeca != null)
            {
                scriptPeca.LancarNoChao();
            }
        }
    }

    public void TocarSomColeta()
    {
        if (audioPlayer != null && collectSound != null)
        {
            audioPlayer.PlayOneShot(collectSound);
        }
    }

    void AtualizarUI()
    {
        if (objetosText != null)
        {
            objetosText.text = "Objetos: " + objetosRecolhidos + "/" + totalObjetos;
        }

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    System.Collections.IEnumerator MostrarObjetivoInicial()
    {
        if (textoObjetivo != null)
        {
            textoObjetivo.SetActive(true);
            yield return new WaitForSeconds(5f);
            textoObjetivo.SetActive(false);
        }
    }
}
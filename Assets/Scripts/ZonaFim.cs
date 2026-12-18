using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ZonaFim : MonoBehaviour
{
    [SerializeField] GameObject menuFim;
    [SerializeField] TextMeshProUGUI scoreFinalText;
    [SerializeField] float tempoEspera = 1f;
    [SerializeField] AudioSource audioFim;
    [SerializeField] AudioClip somFinal;
    [SerializeField] AudioSource musicaFundo;

    private bool fimAtivado = false;

    private void OnTriggerEnter(Collider other)
    {
        // Ativa uma vez e só quando o jogador entrar na zona
        if (!fimAtivado && other.CompareTag("Player"))
        {
            fimAtivado = true;

            if (musicaFundo != null)
            {
                musicaFundo.Stop();
            }

            if (audioFim != null && somFinal != null)
            {
                audioFim.PlayOneShot(somFinal);
            }

            StartCoroutine(MostrarMenuFim());
        }
    }

    IEnumerator MostrarMenuFim()
    {
        yield return new WaitForSeconds(tempoEspera);

        // Vai buscar o score atual ao GameManager
        GameManager manager = FindFirstObjectByType<GameManager>();
        if (manager != null && scoreFinalText != null)
        {
            scoreFinalText.text = "Score Final: " + manager.score;
        }

        if (menuFim != null)
        {
            menuFim.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    // Método público que o botão "Voltar a Jogar" vai chamar
    public void VoltarAJogar()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SairDoJogo()
    {
        Debug.Log("A sair da aplicação...");
        Application.Quit();
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class RaycastingTerminal : MonoBehaviour
{
    [SerializeField] float distanciaInteracao = 3.5f;
    [SerializeField] TextMeshProUGUI mensagemText;
    [SerializeField] GameObject botaoReparar;

    private bool aMostrarAviso = false;
    private PortaController portaController;

    void Start()
    {
        portaController = FindFirstObjectByType<PortaController>();
    }

    void Update()
    {
        if (portaController != null && portaController.portaAberta)
        {
            if (mensagemText != null && mensagemText.text != "")
            {
                mensagemText.text = "";
            }
            return;
        }

        if ((botaoReparar != null && botaoReparar.activeSelf) || aMostrarAviso) return;

        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaInteracao))
        {
            if (hit.collider.CompareTag("Terminal"))
            {
                if (mensagemText != null)
                {
                    mensagemText.text = "Pressiona [E] para interagir com o Terminal";
                }

                if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    GameManager manager = FindFirstObjectByType<GameManager>();

                    if (manager != null && manager.objetosRecolhidos >= manager.totalObjetos)
                    {
                        botaoReparar.SetActive(true);
                        mensagemText.text = "";
                        Cursor.lockState = CursorLockMode.None;
                        Cursor.visible = true;
                    }
                    else
                    {
                        // Usa uma Coroutine para mostrar o aviso durante 2 segundos
                        StartCoroutine(MostrarAvisoFaltamObjetos());
                    }
                }
                return;
            }
        }

        if (mensagemText != null && mensagemText.text != "")
        {
            mensagemText.text = "";
        }
    }

    IEnumerator MostrarAvisoFaltamObjetos()
    {
        aMostrarAviso = true;
        if (mensagemText != null)
        {
            mensagemText.text = "Faltam objetos! Recolhe os 5 primeiro.";
        }

        yield return new WaitForSeconds(2f);

        if (mensagemText != null)
        {
            mensagemText.text = "";
        }
        aMostrarAviso = false;
    }
}
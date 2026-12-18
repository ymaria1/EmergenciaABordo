using UnityEngine;

public class PortaController : MonoBehaviour
{
    [SerializeField] Animator portaAnimator;
    [SerializeField] Animator fadeAnimator;
    [SerializeField] GameObject botaoReparar;
    [SerializeField] AudioSource audioPorta;
    [SerializeField] AudioClip somAbrirPorta;

    public bool portaAberta = false;

    public void AbrirPorta()
    {
        if (!portaAberta)
        {
            portaAnimator.Play("AbrirPorta");

            if (audioPorta != null && somAbrirPorta != null)
            {
                audioPorta.PlayOneShot(somAbrirPorta);
            }

            portaAberta = true;

            if (fadeAnimator != null)
            {
                fadeAnimator.SetTrigger("IniciarFade");
            }

            if (botaoReparar != null)
            {
                botaoReparar.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
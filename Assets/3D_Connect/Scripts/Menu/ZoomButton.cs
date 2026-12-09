using UnityEngine;
using UnityEngine.EventSystems;

public class ZoomButton : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private float escalaSelecionado = 1.15f;
    [SerializeField] private float velocidade = 10f;

    private Vector3 escalaOriginal;
    private Vector3 escalaAlvo;

    private void Awake()
    {
        escalaOriginal = transform.localScale;
        escalaAlvo = escalaOriginal;
    }

    private void Update()
    {
        // Usa unscaledDeltaTime para funcionar mesmo se o jogo estiver pausado (Time.timeScale = 0)
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaAlvo,
            Time.unscaledDeltaTime * velocidade
        );
    }

    public void OnSelect(BaseEventData eventData)
    {
        escalaAlvo = escalaOriginal * escalaSelecionado;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        escalaAlvo = escalaOriginal;
    }

    private void OnDisable()
    {
        // Garante que o botão volte ao tamanho normal se o menu for fechado
        transform.localScale = escalaOriginal;
        escalaAlvo = escalaOriginal;
    }
}
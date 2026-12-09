using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void IniciarJogo()
    {
        // Use LoadSceneAsync para mostrar uma barra de progresso se a fase for pesada
        SceneManager.LoadScene("GamePlay_01");
    }
}
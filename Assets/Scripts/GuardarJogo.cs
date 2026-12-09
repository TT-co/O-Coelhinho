using UnityEngine;
using UnityEngine.SceneManagement;

public static class GuardarJogo
{
    private const string KEY_TEM_SAVE = "TemSave";
    private const string KEY_CENA = "CenaAtual";
    private const string KEY_PELUCHE = "PelucheEscolhido";

    public static bool ExisteSave()
    {
        return PlayerPrefs.GetInt(KEY_TEM_SAVE, 0) == 1;
    }

    public static void Guardar(int pelucheEscolhido)
    {
        PlayerPrefs.SetInt(KEY_TEM_SAVE, 1);
        PlayerPrefs.SetString(KEY_CENA, SceneManager.GetActiveScene().name);
        PlayerPrefs.SetInt(KEY_PELUCHE, pelucheEscolhido);
        PlayerPrefs.Save();
    }

    public static string ObterCenaGuardada(string cenaPadrao)
    {
        return PlayerPrefs.GetString(KEY_CENA, cenaPadrao);
    }

    public static int ObterPelucheGuardado()
    {
        return PlayerPrefs.GetInt(KEY_PELUCHE, 0);
    }

    public static void ApagarSave()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        //SessaoJogo.temEquipa = false;
    }
}
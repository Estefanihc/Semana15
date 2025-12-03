using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Simula una tienda simple y la persistencia de datos de compras.
/// </summary>
public class PremiumStore : MonoBehaviour
{
    // Clave constante para evitar errores de tipografía ("Magic Strings").
    private const string PREMIUM_KEY = "HasPremiumContent";

    [Header("UI References")]
    public Button buyButton;
    public GameObject premiumContentButton; // El botón para ir a la escena AR o algún contenido exclusivo
    public TextMeshProUGUI statusText; // Para feedback visual

    private void Start()
    {
        // Al iniciar, verificamos si ya somos Premium.
        CheckPremiumStatus();

        // Asignamos la función al botón de compra.
        buyButton.onClick.AddListener(BuyPremium);
    }

    private void CheckPremiumStatus()
    {
        // PlayerPrefs.GetInt devuelve 0 si no existe, 1 si lo guardamos como true.
        bool hasPremium = PlayerPrefs.GetInt(PREMIUM_KEY, 0) == 1;

        if (hasPremium)
        {
            premiumContentButton.SetActive(true); // Desbloqueamos el contenido
            buyButton.interactable = false; // Desactivamos el botón de comprar
            statusText.text = "ESTADO: PREMIUM (Contenido Desbloqueado)";
            statusText.color = Color.green;
        }
        else
        {
            premiumContentButton.SetActive(false); // Bloqueamos el contenido
            statusText.text = "ESTADO: GRATUITO (Compra para desbloquear)";
            statusText.color = Color.red;
        }
    }

    public void BuyPremium()
    {
        Debug.Log("Simulando compra...");
        // AQUÍ iría la conexión con Steam/Google Play Billing.
        // Para la clase, simulamos el éxito inmediato.
        
        PlayerPrefs.SetInt(PREMIUM_KEY, 1); // Guardamos el estado
        PlayerPrefs.Save(); // Forzamos el guardado en disco
        
        Debug.Log("¡Compra Exitosa!");
        CheckPremiumStatus(); // Actualizamos la UI
    }
    
    [ContextMenu("ResetPurchase")]
    // Función de depuración para reiniciar el estado (útil para pruebas)
    public void ResetPurchase()
    {
        PlayerPrefs.DeleteKey(PREMIUM_KEY);
        CheckPremiumStatus();
    }
}
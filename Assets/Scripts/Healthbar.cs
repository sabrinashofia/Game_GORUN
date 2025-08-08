using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Health timmyHealth;
    [SerializeField] private Image totalhealthBar;
    [SerializeField] private Image currenthealthBar;

    private void Start()
    {
        totalhealthBar.fillAmount = timmyHealth.currentHealth / 10;
    }
    private void Update()
    {
        currenthealthBar.fillAmount = timmyHealth.currentHealth / 10;
    }
}

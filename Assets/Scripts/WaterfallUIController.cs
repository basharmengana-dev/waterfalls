using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaterfallUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ASCIIWaterfall waterfall;
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TextMeshProUGUI speedLabel;
    
    [Header("Speed Range")]
    [SerializeField] private float minSpeed = 0.1f;
    [SerializeField] private float maxSpeed = 5f;
    
    void Start()
    {
        // Find waterfall if not assigned
        if (waterfall == null)
        {
            waterfall = FindFirstObjectByType<ASCIIWaterfall>();
        }
        
        // Setup slider
        if (speedSlider != null)
        {
            speedSlider.minValue = minSpeed;
            speedSlider.maxValue = maxSpeed;
            speedSlider.value = 1.5f; // Default speed
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
            
            // Update initial label
            UpdateLabel(speedSlider.value);
        }
    }
    
    void OnSpeedChanged(float value)
    {
        if (waterfall != null)
        {
            waterfall.SetScrollSpeed(value);
        }
        
        UpdateLabel(value);
    }
    
    void UpdateLabel(float value)
    {
        if (speedLabel != null)
        {
            speedLabel.text = $"Speed: {value:F1}x";
        }
    }
}


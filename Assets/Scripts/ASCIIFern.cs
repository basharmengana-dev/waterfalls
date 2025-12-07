using UnityEngine;
using TMPro;

public class ASCIIFern : MonoBehaviour
{
    [Header("Fern Configuration")]
    [SerializeField] private float swaySpeed = 1f;
    [SerializeField] private float swayAmount = 0.3f;
    
    [Header("Colors")]
    [SerializeField] private Color fernColor = new Color(0.2f, 0.6f, 0.3f, 1f);
    
    private TextMeshPro textMesh;
    private string[] fernPattern;
    private float time;
    
    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh == null)
        {
            textMesh = gameObject.AddComponent<TextMeshPro>();
        }
        
        textMesh.fontSize = 2;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = fernColor;
        
        GenerateFernPattern();
        RenderFern();
    }
    
    void GenerateFernPattern()
    {
        // Simple fern pattern - can be customized
        fernPattern = new string[]
        {
            "      ^",
            "     /|\\",
            "    / | \\",
            "   /  |  \\",
            "  {   |   }",
            " {    |    }",
            "{     |     }",
            " {    |    }",
            "  {   |   }",
            "   {  |  }",
            "    { | }",
            "     {|}",
            "      |",
            "      |",
            "      |"
        };
    }
    
    void Update()
    {
        time += Time.deltaTime * swaySpeed;
        
        // Add subtle sway effect (can be enhanced later)
        float sway = Mathf.Sin(time) * swayAmount;
        transform.localRotation = Quaternion.Euler(0, 0, sway);
    }
    
    void RenderFern()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        
        foreach (string line in fernPattern)
        {
            sb.AppendLine(line);
        }
        
        textMesh.text = sb.ToString();
    }
}


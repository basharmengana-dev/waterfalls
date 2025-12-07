using UnityEngine;
using TMPro;

public class ASCIIWaterfall : MonoBehaviour
{
    [Header("Waterfall Configuration")]
    [SerializeField] private int width = 40;
    [SerializeField] private int height = 30;
    [SerializeField] private float scrollSpeed = 1.5f;
    
    [Header("ASCII Characters")]
    [SerializeField] private string flowChars = "|\\/";
    [SerializeField] private string denseChars = "#*+";
    [SerializeField] private string lightChars = ":.'\"";
    
    [Header("Colors")]
    [SerializeField] private Color flowColor = new Color(0.5f, 0.8f, 1f, 1f);
    [SerializeField] private Color denseColor = new Color(0.3f, 0.6f, 0.8f, 1f);
    [SerializeField] private Color lightColor = new Color(0.6f, 0.9f, 1f, 1f);
    
    private TextMeshPro textMesh;
    private char[,] buffer;
    private int[,] densityBuffer;
    private float scrollAccumulator = 0f;
    private int bufferHeight;
    private int scrollOffset = 0;
    
    void Start()
    {
        // Get or add TextMeshPro component
        textMesh = GetComponent<TextMeshPro>();
        if (textMesh == null)
        {
            textMesh = gameObject.AddComponent<TextMeshPro>();
        }
        
        // Configure TextMeshPro settings
        textMesh.fontSize = 3;
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.color = Color.white; // Base color (will be overridden by rich text)
        textMesh.fontStyle = FontStyles.Normal;
        textMesh.richText = true; // Enable rich text for per-character colors
        
        // Create buffer (taller than visible area for smooth scrolling)
        bufferHeight = height + 10;
        buffer = new char[bufferHeight, width];
        densityBuffer = new int[bufferHeight, width];
        
        // Fill initial buffer
        GenerateBuffer();
    }
    
    void GenerateBuffer()
    {
        for (int y = 0; y < bufferHeight; y++)
        {
            for (int x = 0; x < width; x++)
            {
                buffer[y, x] = GenerateCharAt(x, y);
                densityBuffer[y, x] = GetDensityType(x, y);
            }
        }
    }
    
    int GetDensityType(int x, int y)
    {
        // Use LOW frequency Perlin noise for LARGE patches
        float noise = Mathf.PerlinNoise(x * 0.05f, (y + scrollOffset) * 0.05f);
        
        // 0 = light, 1 = flow (medium), 2 = dense
        if (noise > 0.7f)
            return 2; // Dense patches
        else if (noise < 0.3f)
            return 0; // Light patches
        else
            return 1; // Flow (default)
    }
    
    char GenerateCharAt(int x, int y)
    {
        // Safety checks for character sets
        if (string.IsNullOrEmpty(flowChars)) flowChars = "|\\/";
        if (string.IsNullOrEmpty(denseChars)) denseChars = "#*+";
        if (string.IsNullOrEmpty(lightChars)) lightChars = ":.'\"";
        
        // Calculate distance from center
        float centerX = width / 2f;
        float distFromCenter = Mathf.Abs(x - centerX);
        
        // Simple waterfall shape - narrower at top, wider at bottom
        float normalizedY = (float)(y % height) / height;
        float waterfallHalfWidth = Mathf.Lerp(8f, 15f, normalizedY);
        
        // Outside waterfall
        if (distFromCenter > waterfallHalfWidth)
        {
            return ' ';
        }
        
        // Get density type for this position
        int densityType = GetDensityType(x, y);
        
        // Pick character based on density
        string charSet;
        if (densityType == 2)
            charSet = denseChars;
        else if (densityType == 0)
            charSet = lightChars;
        else
            charSet = flowChars;
        
        // Random character from the set
        int index = Mathf.FloorToInt(Random.value * charSet.Length);
        if (charSet.Length > 0)
            index = index % charSet.Length;
        else
            return '|';
            
        return charSet[index];
    }
    
    void Update()
    {
        scrollAccumulator += Time.deltaTime * scrollSpeed;
        
        // Scroll one line when accumulated enough
        if (scrollAccumulator >= 1f)
        {
            scrollAccumulator -= 1f;
            ScrollBufferDown();
        }
        
        RenderWaterfall();
    }
    
    void ScrollBufferDown()
    {
        scrollOffset++;
        
        // Shift all rows down by one
        for (int y = bufferHeight - 1; y > 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                buffer[y, x] = buffer[y - 1, x];
                densityBuffer[y, x] = densityBuffer[y - 1, x];
            }
        }
        
        // Generate new top row
        for (int x = 0; x < width; x++)
        {
            buffer[0, x] = GenerateCharAt(x, 0);
            densityBuffer[0, x] = GetDensityType(x, 0);
        }
    }
    
    void RenderWaterfall()
    {
        // Safety check
        if (buffer == null || densityBuffer == null || textMesh == null)
            return;
            
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        
        // Render with rich text color tags for each character
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char c = buffer[y, x];
                
                if (c != ' ')
                {
                    // Get color based on density type
                    int densityType = densityBuffer[y, x];
                    Color color;
                    
                    if (densityType == 2)
                        color = denseColor;
                    else if (densityType == 0)
                        color = lightColor;
                    else
                        color = flowColor;
                    
                    // Convert color to hex for rich text
                    string hexColor = ColorUtility.ToHtmlStringRGB(color);
                    sb.Append($"<color=#{hexColor}>{c}</color>");
                }
                else
                {
                    sb.Append(c);
                }
            }
            if (y < height - 1)
                sb.AppendLine();
        }
        
        textMesh.text = sb.ToString();
    }
    
    // Public method to change scroll speed at runtime
    public void SetScrollSpeed(float speed)
    {
        scrollSpeed = Mathf.Max(0.1f, speed); // Ensure positive speed
    }
}

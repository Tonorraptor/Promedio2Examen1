using UnityEngine;
using UnityEngine.InputSystem;

public class Lidar : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float brushRadius = 10f;
    [SerializeField] private Color brushColor = Color.red;

    [Header("Puntero")]
    [SerializeField] private GameObject pointer;

    private Texture2D texture;

    private void Update()
    {
        UpdatePointer();

        if (Mouse.current != null &&
            Mouse.current.leftButton.isPressed)
        {
            Paint();
        }
    }

    private void UpdatePointer()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            pointer.SetActive(true);

            pointer.transform.position = hit.point + hit.normal * 0.01f;

            pointer.transform.localScale =
                Vector3.one * brushRadius * 0.02f;
        }
        else
        {
            pointer.SetActive(false);
        }
    }

    private void Paint()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Renderer renderer = hit.collider.GetComponent<Renderer>();

            if (renderer == null)
                return;

            texture = renderer.material.mainTexture as Texture2D;

            if (texture == null)
                return;

            Vector2 uv = hit.textureCoord;

            int centerX = (int)(uv.x * texture.width);
            int centerY = (int)(uv.y * texture.height);

            for (int x = -Mathf.RoundToInt(brushRadius); x <= brushRadius; x++)
            {
                for (int y = -Mathf.RoundToInt(brushRadius); y <= brushRadius; y++)
                {
                    if (x * x + y * y <= brushRadius * brushRadius)
                    {
                        int px = centerX + x;
                        int py = centerY + y;

                        if (px >= 0 &&
                            px < texture.width &&
                            py >= 0 &&
                            py < texture.height)
                        {
                            texture.SetPixel(px, py, brushColor);
                        }
                    }
                }
            }

            texture.Apply();
        }
    }
}
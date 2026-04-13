using UnityEngine;

public class ScreenBounds : MonoBehaviour
{
    private float wallThickness = 1f;

    void Start()
    {
        Camera cam = Camera.main;

        float height = cam.orthographicSize;
        float width = cam.aspect * height;

        // Pared izquierda
        CreateWall("WallLeft",
            new Vector2(-width - wallThickness / 2f, 0f),
            new Vector2(wallThickness, height * 2f));

        // Pared derecha
        CreateWall("WallRight",
            new Vector2(width + wallThickness / 2f, 0f),
            new Vector2(wallThickness, height * 2f));

        // Pared superior
        CreateWall("WallTop",
            new Vector2(0f, height + wallThickness / 2f),
            new Vector2(width * 2f, wallThickness));
    }

    void CreateWall(string wallName, Vector2 position, Vector2 size)
    {
        GameObject wall = new GameObject(wallName);
        wall.transform.position = position;
        wall.transform.parent = this.transform;

        // Solo collider, sin Sprite Renderer, sin material
        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;
    }
}
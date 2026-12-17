using UnityEngine;

// Fill desktop windows without stretching the new landscape artwork.
[ExecuteAlways, RequireComponent(typeof(SpriteRenderer))]
public class ChibiBackdropFit : MonoBehaviour
{
    public Camera targetCamera;
    void LateUpdate()
    {
        if (targetCamera == null || !targetCamera.orthographic) return;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == null) return;
        Vector2 size = sr.sprite.bounds.size;
        float height = targetCamera.orthographicSize * 2f;
        float scale = Mathf.Max(height / size.y, height * targetCamera.aspect / size.x);
        transform.localScale = new Vector3(scale,scale,1);
    }
}

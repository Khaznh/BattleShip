using Unity.VisualScripting;
using UnityEngine;

public class ShipView : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Ship ship;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(Ship ship, Vector2 pos, int dir)
    {
        this.ship = ship;
        spriteRenderer.sprite = UIDatabase.Instance.GetSprite(ship);
        SetWidth(ship.length);
        SetPosition(pos);
        FollowDirection(dir);
    }

    private void FollowDirection(int direction)
    {
        if (direction == 1)
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
    }

    private void SetPosition(Vector2 pos)
    {
        transform.position = pos;
    }

    private void SetWidth(int shipLength)
    {
        float width = shipLength + ((shipLength - 1) * 0.3f) - 0.7f;

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

        float newScaleX = width / spriteSize.x;
        float newScaleY = 1 / spriteSize.y;

        transform.localScale = new Vector3(newScaleX, newScaleY, 1f);
    }
}

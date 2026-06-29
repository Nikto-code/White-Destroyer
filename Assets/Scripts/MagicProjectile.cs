using UnityEngine;
using System;

public class MagicProjectile : MonoBehaviour
{
    public float speed = 15f;
    public Transform target;
    public SpellEffect magicType;
    public Color color = Color.white;

    public event Action OnHit;

    private Vector3 startPos;
    private Vector3 targetPos;
    private float journeyLength;
    private float startTime;
    private Transform cam;

    private void Start()
    {
        cam = Camera.main?.transform;
        startPos = transform.position;
        targetPos = target != null ? target.position : transform.position + transform.forward * 10f;
        journeyLength = Vector3.Distance(startPos, targetPos);
        startTime = Time.time;
        CreateVisual();
    }

    private void CreateVisual()
    {
        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.transform.SetParent(transform, false);
        quad.transform.localPosition = Vector3.zero;
        quad.transform.localScale = Vector3.one * 0.6f;
        Destroy(quad.GetComponent<MeshCollider>());

        Renderer rend = quad.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.color = color;
        rend.material = mat;
    }

    private void Update()
    {
        float distCovered = (Time.time - startTime) * speed;
        float fraction = distCovered / journeyLength;

        if (fraction >= 1f)
        {
            transform.position = targetPos;
            OnHit?.Invoke();
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.Lerp(startPos, targetPos, fraction);

        if (cam != null)
            transform.LookAt(cam);
    }
}

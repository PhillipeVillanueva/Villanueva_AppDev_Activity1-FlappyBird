using UnityEngine;

public class Parallax : MonoBehaviour
{
	public float animationSpeed = 1f;
	private SpriteRenderer meshRenderer;

	private void Awake()
	{
		meshRenderer = GetComponent<SpriteRenderer>();
	}

	private void Update()
	{
		meshRenderer.material.mainTextureOffset += new Vector2(animationSpeed * Time.deltaTime, 0);
	}

}

using UnityEngine;

public class EntityHitbox : MonoBehaviour
{
	private enum EntityType { Player, Enemy }

	[SerializeField] private EntityBehaviour entityController;
	[SerializeField] private EntityType entityType;

	private TagHandle playerTag;
	private TagHandle enemyTag;

	private void Awake()
	{
		playerTag = TagHandle.GetExistingTag("Player");
		enemyTag = TagHandle.GetExistingTag("Enemy");
	}

	private void OnTriggerEnter(Collider other)
	{
		if (entityController == null) return;

		switch (entityType)
		{
			case EntityType.Player:
				if (!other.CompareTag(enemyTag)) return;
				break;
			case EntityType.Enemy:
				if (!other.CompareTag(playerTag)) return;
				break;
		}

		EntityBehaviour entity = other.gameObject.GetComponent<EntityBehaviour>();
		if (entity != null && entity.blastMode)
			entityController.OnEntityHit?.Invoke(other.gameObject);
	}
}

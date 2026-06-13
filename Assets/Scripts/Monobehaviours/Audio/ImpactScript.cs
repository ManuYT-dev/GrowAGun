using UnityEngine;
using System.Collections;

public class ImpactScript : MonoBehaviour {

	[Header("Impact Despawn Timer")]
	public float despawnTimer = 10.0f;

	private void Start () {
		StartCoroutine (DespawnTimer ());
	}
	
	private IEnumerator DespawnTimer() {
		yield return new WaitForSeconds (despawnTimer);
		Destroy (gameObject);
	}
}
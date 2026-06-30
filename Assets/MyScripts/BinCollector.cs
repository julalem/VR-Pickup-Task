using UnityEngine;
using TMPro;

public class BinCollector : MonoBehaviour
{
	public int totalItems = 5;
	private int collected = 0;
	public TextMeshProUGUI scoreText;
	public GameObject winPanel;

	public void CollectItem(GameObject item)
	{
		collected++;
		scoreText.text = $"Score: {collected}/{totalItems}";
		item.SetActive(false);

		if (collected >= totalItems)
		{
			winPanel.SetActive(true);
			scoreText.gameObject.SetActive(false); 
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Item"))
		{
			CollectItem(other.gameObject);
		}
	}
}
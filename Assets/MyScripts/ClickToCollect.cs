using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ClickToCollect : MonoBehaviour
{
	public BinCollector bin;
	private XRSimpleInteractable interactable;

	private void Awake()
	{
		interactable = GetComponent<XRSimpleInteractable>();
	}

	private void OnEnable()
	{
		interactable.selectEntered.AddListener(OnGrabbed);
	}

	private void OnDisable()
	{
		interactable.selectEntered.RemoveListener(OnGrabbed);
	}

	private void OnGrabbed(SelectEnterEventArgs args)
	{
		bin.CollectItem(gameObject);
	}
}
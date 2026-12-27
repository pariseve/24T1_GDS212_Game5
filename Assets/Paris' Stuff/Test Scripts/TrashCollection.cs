using UnityEngine;

public class TrashCollection : MonoBehaviour
{
    [Header("Item Collection")]
    public Transform itemHolder;

    private GameObject itemHeld;
    private bool isNearDeposit;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (itemHeld == null)
            {
                TryPickupItem();
            }
            else if (isNearDeposit)
            {
                DepositItem();
            }
        }
    }

    void TryPickupItem()
    {
        Collider[] nearbyColliders = Physics.OverlapSphere(
            transform.position,
            2f
        );

        foreach (Collider col in nearbyColliders)
        {
            if (col.CompareTag("Litter"))
            {
                itemHeld = col.gameObject;

                itemHeld.transform.SetParent(itemHolder);
                itemHeld.transform.localPosition = Vector3.zero;

                Rigidbody itemRb = itemHeld.GetComponent<Rigidbody>();

                if (itemRb != null)
                {
                    itemRb.isKinematic = true;
                    itemRb.velocity = Vector3.zero;
                    itemRb.angularVelocity = Vector3.zero;
                }

                Collider itemCollider = itemHeld.GetComponent<Collider>();

                if (itemCollider != null)
                {
                    itemCollider.isTrigger = true;
                }

                break;
            }
        }
    }

    void DepositItem()
    {
        if (itemHeld != null)
        {
            Destroy(itemHeld);
            itemHeld = null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("DepositZone"))
        {
            isNearDeposit = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("DepositZone"))
        {
            isNearDeposit = false;
        }
    }
}

using UnityEngine;

public class Reset : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(PerkManger.Instance.gameObject);
        Destroy(PlayerWallet.Instance.gameObject);
    }

    // Update is called once per frame
    void Update()
    {

    }
}

using UnityEngine;

public class ObjectBreaking : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;

    void OnTriggerEnter(Collider collider)
    {
        Quaternion temp = this.transform.rotation;
        temp.x = 0;
        
        SoundManager.sfx.PlayAtPoint(6, transform.position);

        Instantiate(objectToSpawn, this.transform.position, temp);
        Destroy(this.gameObject);
    }
}
